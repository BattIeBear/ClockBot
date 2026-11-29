
using Bot.Database;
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
    public class TestRoleDatabase : TestBase
    {
        private readonly Mock<IMongoDatabase> m_mockDatabase = new(MockBehavior.Strict);
        private readonly Mock<IMongoCollection<MongoLookupRoleGuildRecord>> m_mockCollection = new(MockBehavior.Strict);

        private readonly List<MongoLookupRoleGuildRecord> m_records = new();

        public TestRoleDatabase()
        {
            m_mockDatabase
                .Setup(db => db.GetCollection<MongoLookupRoleGuildRecord>(
                    It.Is<string>(s => s == LookupRoleDatabase.CollectionName),
                    It.IsAny<MongoCollectionSettings>()))
                .Returns(m_mockCollection.Object);

            m_mockCollection
                .Setup(c => c.FindAsync<MongoLookupRoleGuildRecord>(
                    It.IsAny<FilterDefinition<MongoLookupRoleGuildRecord>>(),
                    It.IsAny<FindOptions<MongoLookupRoleGuildRecord, MongoLookupRoleGuildRecord>>(),
                    It.IsAny<CancellationToken>()))
                .Returns((
                    FilterDefinition<MongoLookupRoleGuildRecord> filter,
                    FindOptions<MongoLookupRoleGuildRecord, MongoLookupRoleGuildRecord> options,
                    CancellationToken cancellationToken) =>
                    Task.FromResult(CreateCursor(FindMatchingRecord(filter))));

            m_mockCollection
                .Setup(c => c.ReplaceOneAsync(
                    It.IsAny<FilterDefinition<MongoLookupRoleGuildRecord>>(),
                    It.IsAny<MongoLookupRoleGuildRecord>(),
                    It.IsAny<ReplaceOptions>(),
                    It.IsAny<CancellationToken>()))
                .Callback<FilterDefinition<MongoLookupRoleGuildRecord>, MongoLookupRoleGuildRecord, ReplaceOptions, CancellationToken>(
                    (_, record, _, _) =>
                    {
                        var existing = m_records.FirstOrDefault(x => x.GuildId == record.GuildId);
                        if (existing != null)
                            m_records.Remove(existing);

                        m_records.Add(record);
                    })
                .ReturnsAsync(Moq.Mock.Of<ReplaceOneResult>());
        }

        [Fact]
        public async Task GetScripts_NoGuildRecord_ReturnsEmpty()
        {
            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            var result = await database.GetScriptsAsync(123ul);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetScripts_ExistingGuildRecord_ReturnsScripts()
        {
            var record = new MongoLookupRoleGuildRecord
            {
                GuildId = 123ul,
                Scripts =
                {
                    new MongoLookupRoleRecord
                    {
                        Name = "Script One",
                        Author = "Author One",
                        Url = "https://script.bloodontheclocktower.com/?script=one"
                    },
                    new MongoLookupRoleRecord
                    {
                        Name = "Script Two",
                        Author = "Author Two",
                        Url = "https://script.bloodontheclocktower.com/?script=two"
                    }
                }
            };

            m_records.Add(record);

            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            var result = await database.GetScriptsAsync(123ul);

            Assert.Equal(2, result.Count);
            Assert.Contains(result, x => x.Name == "Script One" && x.Author == "Author One");
            Assert.Contains(result, x => x.Name == "Script Two" && x.Author == "Author Two");
        }

        [Fact]
        public async Task GetScripts_OnlyReturnsScriptsForRequestedGuild()
        {
            m_records.Add(new MongoLookupRoleGuildRecord
            {
                GuildId = 123ul,
                Scripts = { new MongoLookupRoleRecord { Name = "Guild One Script" } }
            });

            m_records.Add(new MongoLookupRoleGuildRecord
            {
                GuildId = 456ul,
                Scripts = { new MongoLookupRoleRecord { Name = "Guild Two Script" } }
            });

            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            var result = await database.GetScriptsAsync(123ul);

            Assert.Single(result);
            Assert.Equal("Guild One Script", result.Single().Name);
        }

        [Fact]
        public async Task AddScript_NoGuildRecord_CreatesGuildRecord()
        {
            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            await database.AddScriptAsync(
                123ul,
                "Test Script",
                "Test Author",
                "https://script.bloodontheclocktower.com/?script=test");

            var record = Assert.Single(m_records);

            Assert.Equal(123ul, record.GuildId);
            var script = Assert.Single(record.Scripts);
            Assert.Equal("Test Script", script.Name);
            Assert.Equal("Test Author", script.Author);
            Assert.Equal("https://script.bloodontheclocktower.com/?script=test", script.Url);
        }

        [Fact]
        public async Task AddScript_ExistingGuildRecord_AppendsScript()
        {
            var record = new MongoLookupRoleGuildRecord
            {
                GuildId = 123ul,
                Scripts =
                {
                    new MongoLookupRoleRecord
                    {
                        Name = "Existing Script",
                        Author = "Existing Author",
                        Url = "https://script.bloodontheclocktower.com/?script=existing"
                    }
                }
            };

            m_records.Add(record);

            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            await database.AddScriptAsync(
                123ul,
                "New Script",
                "New Author",
                "https://script.bloodontheclocktower.com/?script=new");

            var updatedRecord = Assert.Single(m_records);

            Assert.Equal(2, updatedRecord.Scripts.Count);
            Assert.Contains(updatedRecord.Scripts, x => x.Name == "Existing Script");
            Assert.Contains(updatedRecord.Scripts, x => x.Name == "New Script");
        }

        [Fact]
        public async Task RemoveScript_NoGuildRecord_DoesNothing()
        {
            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            await database.RemoveScriptAsync(123ul, "Test Script");

            Assert.Empty(m_records);

            m_mockCollection.Verify(
                c => c.ReplaceOneAsync(
                    It.IsAny<FilterDefinition<MongoLookupRoleGuildRecord>>(),
                    It.IsAny<MongoLookupRoleGuildRecord>(),
                    It.IsAny<ReplaceOptions>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task RemoveScript_ExistingScript_RemovesScript()
        {
            m_records.Add(new MongoLookupRoleGuildRecord
            {
                GuildId = 123ul,
                Scripts =
                {
                    new MongoLookupRoleRecord { Name = "Script One" },
                    new MongoLookupRoleRecord { Name = "Script Two" }
                }
            });

            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            await database.RemoveScriptAsync(123ul, "Script One");

            var record = Assert.Single(m_records);
            var script = Assert.Single(record.Scripts);
            Assert.Equal("Script Two", script.Name);
        }

        [Fact]
        public async Task RemoveScript_MatchesNameIgnoringCase()
        {
            m_records.Add(new MongoLookupRoleGuildRecord
            {
                GuildId = 123ul,
                Scripts =
                {
                    new MongoLookupRoleRecord { Name = "Test Script" }
                }
            });

            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            await database.RemoveScriptAsync(123ul, "test script");

            Assert.Empty(Assert.Single(m_records).Scripts);
        }

        [Fact]
        public async Task RemoveScript_MissingScript_DoesNothing()
        {
            m_records.Add(new MongoLookupRoleGuildRecord
            {
                GuildId = 123ul,
                Scripts =
                {
                    new MongoLookupRoleRecord { Name = "Existing Script" }
                }
            });

            var database = new LookupRoleDatabase(m_mockDatabase.Object);

            await database.RemoveScriptAsync(123ul, "Missing Script");

            Assert.Single(Assert.Single(m_records).Scripts);

            m_mockCollection.Verify(
                c => c.ReplaceOneAsync(
                    It.IsAny<FilterDefinition<MongoLookupRoleGuildRecord>>(),
                    It.IsAny<MongoLookupRoleGuildRecord>(),
                    It.IsAny<ReplaceOptions>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        private MongoLookupRoleGuildRecord? FindMatchingRecord(FilterDefinition<MongoLookupRoleGuildRecord> filter)
        {
            var serializer = MongoDB.Bson.Serialization.BsonSerializer.SerializerRegistry.GetSerializer<MongoLookupRoleGuildRecord>();

            var registry = MongoDB.Bson.Serialization.BsonSerializer.SerializerRegistry;

            var rendered = filter.Render(new MongoDB.Driver.RenderArgs<MongoLookupRoleGuildRecord>(serializer, registry));

            var guildId = rendered["server"].ToInt64();

            return m_records.FirstOrDefault(x => x.GuildId == (ulong)guildId);
        }

        private static IAsyncCursor<MongoLookupRoleGuildRecord> CreateCursor(MongoLookupRoleGuildRecord? record)
        {
            var mock = new Mock<IAsyncCursor<MongoLookupRoleGuildRecord>>(MockBehavior.Strict);

            IEnumerable<MongoLookupRoleGuildRecord> current = record == null
                ? Array.Empty<MongoLookupRoleGuildRecord>()
                : new[] { record };

            mock.SetupGet(c => c.Current).Returns(current);
            mock.Setup(c => c.MoveNext(It.IsAny<CancellationToken>())).Returns(record != null);
            mock.Setup(c => c.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(record != null);
            mock.Setup(c => c.Dispose());

            return mock.Object;
        }
    }
}
