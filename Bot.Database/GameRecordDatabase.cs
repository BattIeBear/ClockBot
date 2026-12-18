using Bot.Api.Database;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bot.Database
{
    public sealed class GameRecordDatabase : IGameRecordDatabase
    {
        public const string CollectionName = "GameRecords";

        private readonly IMongoCollection<MongoGameRecord> m_collection;

        public GameRecordDatabase(IMongoDatabase db)
        {
            m_collection = db.GetCollection<MongoGameRecord>(CollectionName);

            if (m_collection == null)
            {
                throw new MissingGameRecordDatabaseException();
            }
        }

        public async Task InitializeAsync()
        {
            var indexKeys = Builders<MongoGameRecord>.IndexKeys
                .Ascending(record => record.GuildId)
                .Ascending(record => record.Date)
                .Ascending(record => record.GameInt);

            var indexOptions = new CreateIndexOptions
            {
                Unique = true,
                Name = "UniqueGuildDateGameInt"
            };

            await m_collection.Indexes.CreateOneAsync(
                new CreateIndexModel<MongoGameRecord>(indexKeys, indexOptions));
        }

        public async Task<bool> AddRecordAsync(IGameRecord record)
        {
            try
            {
                await m_collection.InsertOneAsync(CreateRecord(record));
                return true;
            }
            catch (MongoWriteException exception)
                when (exception.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                return false;
            }
        }

        public async Task<bool> AdjustRecordAsync(IGameRecord record)
        {
            var filter = CreateRecordFilter(
                record.GuildId,
                record.Date,
                record.GameInt);

            var update = Builders<MongoGameRecord>.Update
                .Set(existing => existing.GoodWin, record.GoodWin)
                .Set(existing => existing.GoodPlayers, record.GoodPlayers.ToList())
                .Set(existing => existing.EvilPlayers, record.EvilPlayers.ToList())
                .Set(existing => existing.SpecialWinConditions, NormalizeConditions(record.SpecialWinConditions))
                .Set(existing => existing.StorytellerMistake, record.StorytellerMistake);

            var result = await m_collection.UpdateOneAsync(filter, update);

            return result.MatchedCount > 0;
        }

        public async Task<bool> RemoveRecordAsync(
            ulong guildId,
            DateTime date,
            int gameInt)
        {
            var filter = CreateRecordFilter(guildId, date, gameInt);
            var result = await m_collection.DeleteOneAsync(filter);

            return result.DeletedCount > 0;
        }

        public async Task<IReadOnlyList<IGameRecord>> GetRecordsAsync(ulong guildId)
        {
            var filter = Builders<MongoGameRecord>.Filter.Eq(
                record => record.GuildId,
                guildId);

            var records = await m_collection
                .Find(filter)
                .SortBy(record => record.Date)
                .ThenBy(record => record.GameInt)
                .ToListAsync();

            return records.Cast<IGameRecord>().ToList();
        }

        private static MongoGameRecord CreateRecord(IGameRecord record)
        {
            return new MongoGameRecord
            {
                GuildId = record.GuildId,
                Date = record.Date.Date,
                GameInt = record.GameInt,
                GoodWin = record.GoodWin,
                GoodPlayers = record.GoodPlayers.ToList(),
                EvilPlayers = record.EvilPlayers.ToList(),
                SpecialWinConditions = NormalizeConditions(record.SpecialWinConditions),
                StorytellerMistake = record.StorytellerMistake
            };
        }

        private static FilterDefinition<MongoGameRecord> CreateRecordFilter(
            ulong guildId,
            DateTime date,
            int gameInt)
        {
            return Builders<MongoGameRecord>.Filter.And(
                Builders<MongoGameRecord>.Filter.Eq(record => record.GuildId, guildId),
                Builders<MongoGameRecord>.Filter.Eq(record => record.Date, date.Date),
                Builders<MongoGameRecord>.Filter.Eq(record => record.GameInt, gameInt));
        }

        private static string? NormalizeConditions(string? conditions)
        {
            if (string.IsNullOrWhiteSpace(conditions) ||
                string.Equals(conditions.Trim(), "None", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var normalized = string.Join(
                ", ",
                conditions.Split(',')
                    .Select(condition => condition.Trim())
                    .Where(condition => !string.IsNullOrWhiteSpace(condition))
                    .Distinct(StringComparer.OrdinalIgnoreCase));

            return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
        }

        public class MissingGameRecordDatabaseException : Exception
        {
        }
    }
}
