using System;

namespace Bot.Api.Database
{
    public interface IGameMetricRecord
    {
        ulong GuildId { get; }
        ulong ControlChannelId { get; }

        DateTime FirstActivity { get; }
        DateTime LastActivity { get; }

        bool Complete { get; }
        int Days { get; }
        int Nights { get; }
        int Votes { get; }
    }
}
