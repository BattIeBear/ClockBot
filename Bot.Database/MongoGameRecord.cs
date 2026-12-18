using Bot.Api.Database;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Bot.Database
{
    [BsonIgnoreExtraElements]
    internal class MongoGameRecord : IGameRecord
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("guild")]
        public ulong GuildId { get; set; }

        [BsonElement("date")]
        public DateTime Date { get; set; }

        [BsonElement("gameInt")]
        public int GameInt { get; set; }

        [BsonElement("goodWin")]
        public bool GoodWin { get; set; }

        [BsonElement("goodPlayers")]
        public List<string> GoodPlayers { get; set; } = new();

        [BsonElement("evilPlayers")]
        public List<string> EvilPlayers { get; set; } = new();

        [BsonElement("specialWinConditions")]
        public string? SpecialWinConditions { get; set; }

        [BsonElement("storytellerMistake")]
        public bool StorytellerMistake { get; set; }

        IReadOnlyList<string> IGameRecord.GoodPlayers => GoodPlayers;
        IReadOnlyList<string> IGameRecord.EvilPlayers => EvilPlayers;
    }
}