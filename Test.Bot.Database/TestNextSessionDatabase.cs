
using Bot.Database;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Test.Bot.Base;
using Xunit;

namespace Test.Bot.Database
{
    public class TestNextSessionDatabase : TestBase
    {
        private readonly Mock<IMongoDatabase> m_mockDatabase = new(MockBehavior.Strict);
        private readonly Mock<IMongoCollection<MongoNextSessionRecord>> m_mockCollection = new(MockBehavior.Strict);
        private readonly List<MongoNextSessionRecord> m_records = new();
        private readonly NextSessionDatabase m_database;

        public TestNextSessionDatabase()
        {
            m_mockDatabase
                .Setup(x => x.GetCollection<MongoNextSessionRecord>(
                    NextSessionDatabase.CollectionName,
                    It.IsAny<MongoCollectionSettings>()))
                .Returns(m_mockCollection.Object);

            m_mockCollection
                .Setup(x => x.FindAsync(
                    It.IsAny<FilterDefinition<MongoNextSessionRecord>>(),
                    It.IsAny<FindOptions<MongoNextSessionRecord, MongoNextSessionRecord>>(),
                    It.IsAny<CancellationToken>()))
                .Returns((FilterDefinition<MongoNextSessionRecord> filter,
                    FindOptions<MongoNextSessionRecord, MongoNextSessionRecord> options,
                    CancellationToken cancellationToken) =>
                {
                    return Task.FromResult(CreateCursor(FindMatchingRecords(filter)));
                });

            m_mockCollection
                .Setup(x => x.ReplaceOneAsync(
                    It.IsAny<FilterDefinition<MongoNextSessionRecord>>(),
                    It.IsAny<MongoNextSessionRecord>(),
                    It.IsAny<ReplaceOptions>(),
                    It.IsAny<CancellationToken>()))
                .Callback((FilterDefinition<MongoNextSessionRecord> filter,
                    MongoNextSessionRecord record,
                    ReplaceOptions options,
                    CancellationToken cancellationToken) =>
                {
                    m_records.RemoveAll(x => x.GuildId == record.GuildId);
                    m_records.Add(record);
                })
                .ReturnsAsync(Moq.Mock.Of<ReplaceOneResult>());

            m_database = new NextSessionDatabase(m_mockDatabase.Object);
        }

        private IEnumerable<MongoNextSessionRecord> FindMatchingRecords(
            FilterDefinition<MongoNextSessionRecord> filter)
        {
            var serializer = BsonSerializer.LookupSerializer<MongoNextSessionRecord>();
            var registry = BsonSerializer.SerializerRegistry;
            var rendered = filter.Render(new RenderArgs<MongoNextSessionRecord>(serializer, registry));
            ulong guildId = (ulong)rendered["guild"].ToInt64();

            return m_records.Where(x => x.GuildId == guildId).ToList();
        }

        private static IAsyncCursor<T> CreateCursor<T>(IEnumerable<T> records)
        {
            var mockCursor = new Mock<IAsyncCursor<T>>();
            mockCursor.Setup(x => x.Current).Returns(records);
            mockCursor.SetupSequence(x => x.MoveNext(It.IsAny<CancellationToken>()))
                .Returns(true)
                .Returns(false);
            mockCursor.SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true)
                .ReturnsAsync(false);
            mockCursor.Setup(x => x.Dispose());

            return mockCursor.Object;
        }

        [Fact]
        public async Task GetNextSession_ReturnsNullWhenNoRecordExists()
        {
            var result = await m_database.GetNextSessionAsync(123);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateSchedule_CreatesRecordWhenNoneExists()
        {
            await m_database.UpdateScheduleAsync(123, "12-25-2026", "7:00 PM");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            Assert.Equal("12-25-2026", result.Date);
            Assert.Equal("7:00 PM", result.Time);
        }

        [Fact]
        public async Task UpdateSchedule_UpdatesExistingRecord()
        {
            await m_database.UpdateScheduleAsync(123, "12-25-2026", "7:00 PM");
            await m_database.UpdateScheduleAsync(123, "12-26-2026", "8:00 PM");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            Assert.Equal("12-26-2026", result.Date);
            Assert.Equal("8:00 PM", result.Time);
            Assert.Single(m_records);
        }

        [Fact]
        public async Task GetNextSession_ReturnsOnlyRecordForRequestedGuild()
        {
            await m_database.UpdateScheduleAsync(123, "12-25-2026", "7:00 PM");
            await m_database.UpdateScheduleAsync(456, "12-26-2026", "8:00 PM");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            Assert.Equal("12-25-2026", result.Date);
            Assert.Equal(2, m_records.Count);
        }

        [Fact]
        public async Task AddStoryteller_AddsStoryteller()
        {
            await m_database.AddStorytellerAsync(123, 1001, "Alice", "Trouble Brewing");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            var storyteller = Assert.Single(result.Storytellers);
            Assert.Equal(1001ul, storyteller.UserId);
            Assert.Equal("Alice", storyteller.DisplayName);
            Assert.Equal("Trouble Brewing", storyteller.ScriptName);
        }

        [Fact]
        public async Task AddStoryteller_UpdatesExistingStoryteller()
        {
            await m_database.AddStorytellerAsync(123, 1001, "Alice", "Trouble Brewing");
            await m_database.AddStorytellerAsync(123, 1001, "Alice Updated", "Bad Moon Rising");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            var storyteller = Assert.Single(result.Storytellers);
            Assert.Equal("Alice Updated", storyteller.DisplayName);
            Assert.Equal("Bad Moon Rising", storyteller.ScriptName);
        }

        [Fact]
        public async Task AddStoryteller_RemovesUserFromConfirmedPlayers()
        {
            await m_database.AddPlayerAsync(123, 1001, "Alice");
            await m_database.AddStorytellerAsync(123, 1001, "Alice", "Trouble Brewing");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            Assert.Single(result.Storytellers);
            Assert.Empty(result.ConfirmedPlayers);
        }

        [Fact]
        public async Task RemoveStoryteller_RemovesExistingStoryteller()
        {
            await m_database.AddStorytellerAsync(123, 1001, "Alice", "Trouble Brewing");
            await m_database.RemoveStorytellerAsync(123, 1001);

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            Assert.Empty(result.Storytellers);
        }

        [Fact]
        public async Task RemoveStoryteller_DoesNothingWhenRecordDoesNotExist()
        {
            await m_database.RemoveStorytellerAsync(123, 1001);

            Assert.Empty(m_records);
        }

        [Fact]
        public async Task AddPlayer_AddsConfirmedPlayer()
        {
            await m_database.AddPlayerAsync(123, 1001, "Alice");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            var player = Assert.Single(result.ConfirmedPlayers);
            Assert.Equal(1001ul, player.UserId);
            Assert.Equal("Alice", player.DisplayName);
        }

        [Fact]
        public async Task AddPlayer_UpdatesExistingPlayer()
        {
            await m_database.AddPlayerAsync(123, 1001, "Alice");
            await m_database.AddPlayerAsync(123, 1001, "Alice Updated");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            var player = Assert.Single(result.ConfirmedPlayers);
            Assert.Equal("Alice Updated", player.DisplayName);
        }

        [Fact]
        public async Task AddPlayer_RemovesUserFromStorytellers()
        {
            await m_database.AddStorytellerAsync(123, 1001, "Alice", "Trouble Brewing");
            await m_database.AddPlayerAsync(123, 1001, "Alice");

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            Assert.Empty(result.Storytellers);
            Assert.Single(result.ConfirmedPlayers);
        }

        [Fact]
        public async Task RemovePlayer_RemovesExistingPlayer()
        {
            await m_database.AddPlayerAsync(123, 1001, "Alice");
            await m_database.RemovePlayerAsync(123, 1001);

            var result = Assert.IsType<MongoNextSessionRecord>(
                await m_database.GetNextSessionAsync(123));

            Assert.Empty(result.ConfirmedPlayers);
        }

        [Fact]
        public async Task RemovePlayer_DoesNothingWhenRecordDoesNotExist()
        {
            await m_database.RemovePlayerAsync(123, 1001);

            Assert.Empty(m_records);
        }
    }
}
