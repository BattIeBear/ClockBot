
using Bot.Api.Database;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Bot.Database
{
    public class NextSessionDatabase : INextSessionDatabase
    {
        public const string CollectionName = "NextSession";

        private readonly IMongoCollection<MongoNextSessionRecord> m_collection;

        public NextSessionDatabase(IMongoDatabase db)
        {
            m_collection = db.GetCollection<MongoNextSessionRecord>(CollectionName);
            if (m_collection == null)
            {
                throw new MissingNextSessionDatabaseException();
            }
        }

        private async Task<MongoNextSessionRecord?> GetRecordInternal(ulong guildId)
        {
            var filter = Builders<MongoNextSessionRecord>.Filter.Eq(x => x.GuildId, guildId);
            return await m_collection.Find(filter).FirstOrDefaultAsync();
        }

        private async Task UpdateRecordInternal(MongoNextSessionRecord record)
        {
            var filter = Builders<MongoNextSessionRecord>.Filter.Eq(x => x.GuildId, record.GuildId);
            ReplaceOptions options = new()
            {
                IsUpsert = true
            };

            await m_collection.ReplaceOneAsync(filter, record, options);
        }

        public async Task<INextSessionRecord?> GetNextSessionAsync(ulong guildId)
        {
            return await GetRecordInternal(guildId);
        }

        public async Task UpdateScheduleAsync(ulong guildId, string? date, string? time)
        {
            var record = await GetRecordInternal(guildId);

            if (record == null)
            {
                record = new MongoNextSessionRecord
                {
                    GuildId = guildId
                };
            }

            record.Date = date;
            record.Time = time;

            await UpdateRecordInternal(record);
        }

        public async Task AddStorytellerAsync(ulong guildId, ulong userId, string displayName, string? scriptName)
        {
            var record = await GetRecordInternal(guildId);

            if (record == null)
            {
                record = new MongoNextSessionRecord
                {
                    GuildId = guildId
                };
            }

            record.ConfirmedPlayers.RemoveAll(x => x.UserId == userId);

            var storyteller = record.Storytellers.FirstOrDefault(x => x.UserId == userId);

            if (storyteller == null)
            {
                storyteller = new MongoNextSessionStorytellerRecord
                {
                    UserId = userId
                };

                record.Storytellers.Add(storyteller);
            }

            storyteller.DisplayName = displayName;
            storyteller.ScriptName = string.IsNullOrWhiteSpace(scriptName) ? null : scriptName.Trim();

            await UpdateRecordInternal(record);
        }

        public async Task RemoveStorytellerAsync(ulong guildId, ulong userId)
        {
            var record = await GetRecordInternal(guildId);

            if (record == null)
            {
                return;
            }

            record.Storytellers.RemoveAll(x => x.UserId == userId);

            await UpdateRecordInternal(record);
        }

        public async Task AddPlayerAsync(ulong guildId, ulong userId, string displayName)
        {
            var record = await GetRecordInternal(guildId);

            if (record == null)
            {
                record = new MongoNextSessionRecord
                {
                    GuildId = guildId
                };
            }

            record.Storytellers.RemoveAll(x => x.UserId == userId);

            var player = record.ConfirmedPlayers.FirstOrDefault(x => x.UserId == userId);

            if (player == null)
            {
                player = new MongoNextSessionPlayerRecord
                {
                    UserId = userId
                };

                record.ConfirmedPlayers.Add(player);
            }

            player.DisplayName = displayName;

            await UpdateRecordInternal(record);
        }

        public async Task RemovePlayerAsync(ulong guildId, ulong userId)
        {
            var record = await GetRecordInternal(guildId);

            if (record == null)
            {
                return;
            }

            record.ConfirmedPlayers.RemoveAll(x => x.UserId == userId);

            await UpdateRecordInternal(record);
        }
        public async Task ClearAsync(ulong guildId)
        {
            await m_collection.DeleteOneAsync(x => x.GuildId == guildId);
        }
        public class MissingNextSessionDatabaseException : Exception { }
    }
}
