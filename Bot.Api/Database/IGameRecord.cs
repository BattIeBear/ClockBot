using System;
using System.Collections.Generic;

namespace Bot.Api.Database
{
    public interface IGameRecord
    {
        ulong GuildId { get; }
        DateTime Date { get; }
        int GameInt { get; }
        bool GoodWin { get; }
        IReadOnlyList<string> GoodPlayers { get; }
        IReadOnlyList<string> EvilPlayers { get; }
        string? SpecialWinConditions { get; }
        bool StorytellerMistake { get; }
    }
}