using Bot.Api.Database;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Bot.Database
{
    [BsonIgnoreExtraElements]
    internal class MongoGameMetricRecord : IGameMetricRecord
    {
        public ObjectId Id { get; set; }

        public ulong GuildId { get; set; }

        public ulong ControlChannelId { get; set; }

        public DateTime FirstActivity { get; set; }

        public DateTime LastActivity { get; set; }

        public bool Complete { get; set; } = false;

        public int Days { get; set; } = 0;

        public int Nights { get; set; } = 0;

        public int Votes { get; set; } = 0;
    }
}