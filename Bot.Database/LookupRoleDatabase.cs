using Bot.Api.Database;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bot.Database
{
    public class LookupRoleDatabase : ILookupRoleDatabase
    {
        public const string CollectionName = "ServerRoleUrls";

        private readonly IMongoCollection<MongoLookupRoleGuildRecord> m_collection;

        public LookupRoleDatabase(IMongoDatabase db)
        {
            m_collection = db.GetCollection<MongoLookupRoleGuildRecord>(CollectionName);
            if (m_collection == null) throw new MissingLookupRoleDatabaseException();
        }

        private async Task<MongoLookupRoleGuildRecord?> GetRecordInternal(ulong guildId)
        {
            var filter = Builders<MongoLookupRoleGuildRecord>.Filter.Eq(x => x.GuildId, guildId);
            return await m_collection.Find(filter).FirstOrDefaultAsync();
        }

        private async Task UpdateRecordInternal(MongoLookupRoleGuildRecord record)
        {
            var filter = Builders<MongoLookupRoleGuildRecord>.Filter.Eq(x => x.GuildId, record.GuildId);
            ReplaceOptions options = new()
            {
                IsUpsert = true
            };

            await m_collection.ReplaceOneAsync(filter, record, options);
        }

        public async Task<IReadOnlyCollection<ILookupRoleRecord>> GetScriptsAsync(ulong guildId)
        {
            var record = await GetRecordInternal(guildId);

            if (record == null)
                return Array.Empty<ILookupRoleRecord>();

            return record.Scripts.Cast<ILookupRoleRecord>().ToArray();
        }

        public async Task AddScriptAsync(ulong guildId, string name, string author, string url)
        {
            var record = await GetRecordInternal(guildId);

            if (record == null)
            {
                record = new MongoLookupRoleGuildRecord
                {
                    GuildId = guildId
                };
            }

            record.Scripts.Add(new MongoLookupRoleRecord
            {
                Name = name,
                Author = author,
                Url = url
            });

            await UpdateRecordInternal(record);
        }

        public async Task RemoveScriptAsync(ulong guildId, string name)
        {
            var record = await GetRecordInternal(guildId);

            if (record == null)
                return;

            var script = record.Scripts.FirstOrDefault(x =>
                string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));

            if (script == null)
                return;

            record.Scripts.Remove(script);
            await UpdateRecordInternal(record);
        }

        public class MissingLookupRoleDatabaseException : Exception { }
    }
}
