using System;
using System.Threading.Tasks;
using Bot.Api;
using Bot.Api.Database;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Bot.Database
{
    internal class GameMetricDatabase : IGameMetricDatabase
    {
        public const string CollectionName = "GameMetrics";

        private readonly IMongoCollection<MongoGameMetricRecord> m_collection;

        public GameMetricDatabase(IMongoDatabase db)
        {
            m_collection = db.GetCollection<MongoGameMetricRecord>(CollectionName);

            if (m_collection == null)
            {
                throw new MissingGameMetricDatabaseException();
            }
        }

        private FilterDefinition<MongoGameMetricRecord> FilterFromKey(TownKey townKey)
        {
            var builder = Builders<MongoGameMetricRecord>.Filter;

            return builder.Eq(x => x.GuildId, townKey.GuildId)
                & builder.Eq(x => x.ControlChannelId, townKey.ControlChannelId);
        }

        private async Task<MongoGameMetricRecord?> GetExisting(TownKey townKey)
        {
            var builder = Builders<MongoGameMetricRecord>.Filter;

            var filter = FilterFromKey(townKey)
                & builder.Eq(x => x.Complete, false);

            return await m_collection.Find(filter).FirstOrDefaultAsync();
        }

        private async Task<MongoGameMetricRecord> GetExistingOrNew(TownKey townKey, DateTime timestamp)
        {
            var record = await GetExisting(townKey);

            if (record != null)
            {
                record.LastActivity = timestamp;
                return record;
            }

            return new MongoGameMetricRecord()
            {
                GuildId = townKey.GuildId,
                ControlChannelId = townKey.ControlChannelId,
                FirstActivity = timestamp,
                LastActivity = timestamp
            };
        }

        private async Task SaveRecordAsync(TownKey townKey, MongoGameMetricRecord record)
        {
            bool isNewRecord = record.Id == ObjectId.Empty;

            var filter = isNewRecord
                ? FilterFromKey(townKey) & Builders<MongoGameMetricRecord>.Filter.Eq(x => x.Complete, false)
                : Builders<MongoGameMetricRecord>.Filter.Eq(x => x.Id, record.Id);

            await m_collection.ReplaceOneAsync(
                filter,
                record,
                new ReplaceOptions()
                {
                    IsUpsert = isNewRecord
                });
        }

        public async Task RecordGameAsync(TownKey townKey, DateTime timestamp)
        {
            var existing = await GetExisting(townKey);

            if (existing != null)
            {
                existing.Complete = true;

                await m_collection.ReplaceOneAsync(
                    Builders<MongoGameMetricRecord>.Filter.Eq(x => x.Id, existing.Id),
                    existing);
            }

            var newRecord = new MongoGameMetricRecord()
            {
                GuildId = townKey.GuildId,
                ControlChannelId = townKey.ControlChannelId,
                FirstActivity = timestamp,
                LastActivity = timestamp
            };

            await m_collection.InsertOneAsync(newRecord);
        }

        public async Task RecordDayAsync(TownKey townKey, DateTime timestamp)
        {
            var record = await GetExistingOrNew(townKey, timestamp);
            record.Days++;

            await SaveRecordAsync(townKey, record);
        }

        public async Task RecordNightAsync(TownKey townKey, DateTime timestamp)
        {
            var record = await GetExistingOrNew(townKey, timestamp);
            record.Nights++;

            await SaveRecordAsync(townKey, record);
        }

        public async Task RecordVoteAsync(TownKey townKey, DateTime timestamp)
        {
            var record = await GetExistingOrNew(townKey, timestamp);
            record.Votes++;

            await SaveRecordAsync(townKey, record);
        }

        public async Task RecordEndGameAsync(TownKey townKey, DateTime timestamp)
        {
            var record = await GetExistingOrNew(townKey, timestamp);
            record.Complete = true;

            await SaveRecordAsync(townKey, record);
        }

        public async Task<DateTime?> GetMostRecentGameAsync(TownKey townKey)
        {
            var sort = Builders<MongoGameMetricRecord>.Sort
                .Descending(x => x.LastActivity);

            var mostRecent = await m_collection
                .Find(FilterFromKey(townKey))
                .Sort(sort)
                .FirstOrDefaultAsync();

            return mostRecent?.LastActivity;
        }

        public async Task InitializeAsync()
        {
            var indexes = new[]
            {
        new CreateIndexModel<MongoGameMetricRecord>(
            Builders<MongoGameMetricRecord>.IndexKeys
                .Ascending(x => x.GuildId)
                .Ascending(x => x.ControlChannelId)
                .Ascending(x => x.Complete)),

        new CreateIndexModel<MongoGameMetricRecord>(
            Builders<MongoGameMetricRecord>.IndexKeys
                .Ascending(x => x.GuildId)
                .Ascending(x => x.ControlChannelId)
                .Descending(x => x.LastActivity))
    };

            await m_collection.Indexes.CreateManyAsync(indexes);
        }
    }

    class MissingGameMetricDatabaseException : Exception { }
}
