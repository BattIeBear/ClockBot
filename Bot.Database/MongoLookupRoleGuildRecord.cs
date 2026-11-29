using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace Bot.Database
{
    [BsonIgnoreExtraElements]
    public class MongoLookupRoleGuildRecord
    {
        [BsonElement("server")]
        public ulong GuildId { get; set; }

        [BsonElement("scripts")]
        public List<MongoLookupRoleRecord> Scripts { get; set; } = new();
    }
}