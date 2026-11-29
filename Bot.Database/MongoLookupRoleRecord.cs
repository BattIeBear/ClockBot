using Bot.Api.Database;
using MongoDB.Bson.Serialization.Attributes;

namespace Bot.Database
{
    [BsonIgnoreExtraElements]
    public class MongoLookupRoleRecord : ILookupRoleRecord
    {
        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("author")]
        public string Author { get; set; } = string.Empty;

        [BsonElement("url")]
        public string Url { get; set; } = string.Empty;
    }
}