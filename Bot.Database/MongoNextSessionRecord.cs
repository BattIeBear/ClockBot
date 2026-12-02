
using Bot.Api.Database;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace Bot.Database
{
    [BsonIgnoreExtraElements]
    public class MongoNextSessionRecord : INextSessionRecord
    {
        [BsonElement("guild")]
        public ulong GuildId { get; set; }

        [BsonElement("date")]
        public string? Date { get; set; }

        [BsonElement("time")]
        public string? Time { get; set; }

        [BsonElement("storytellers")]
        public List<MongoNextSessionStorytellerRecord> Storytellers { get; set; } = new();

        [BsonElement("confirmedPlayers")]
        public List<MongoNextSessionPlayerRecord> ConfirmedPlayers { get; set; } = new();

        IReadOnlyCollection<INextSessionStorytellerRecord> INextSessionRecord.Storytellers => Storytellers;
        IReadOnlyCollection<INextSessionPlayerRecord> INextSessionRecord.ConfirmedPlayers => ConfirmedPlayers;
    }

    [BsonIgnoreExtraElements]
    public class MongoNextSessionStorytellerRecord : INextSessionStorytellerRecord
    {
        [BsonElement("user")]
        public ulong UserId { get; set; }

        [BsonElement("displayName")]
        public string DisplayName { get; set; } = string.Empty;

        [BsonElement("script")]
        public string? ScriptName { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class MongoNextSessionPlayerRecord : INextSessionPlayerRecord
    {
        [BsonElement("user")]
        public ulong UserId { get; set; }

        [BsonElement("displayName")]
        public string DisplayName { get; set; } = string.Empty;
    }
}
