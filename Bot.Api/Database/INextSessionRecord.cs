using System.Collections.Generic;

namespace Bot.Api.Database
{
    public interface INextSessionRecord
    {
        ulong GuildId { get; }
        string? Date { get; }
        string? Time { get; }
        IReadOnlyCollection<INextSessionStorytellerRecord> Storytellers { get; }
        IReadOnlyCollection<INextSessionPlayerRecord> ConfirmedPlayers { get; }
    }

    public interface INextSessionStorytellerRecord
    {
        ulong UserId { get; }
        string DisplayName { get; }
        string? ScriptName { get; }
    }

    public interface INextSessionPlayerRecord
    {
        ulong UserId { get; }
        string DisplayName { get; }
    }
}