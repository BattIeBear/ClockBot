using System.Threading.Tasks;

namespace Bot.Api.Database
{
    public interface INextSessionDatabase
    {
        Task<INextSessionRecord?> GetNextSessionAsync(ulong guildId);

        Task UpdateScheduleAsync(ulong guildId, string? date, string? time);

        Task AddStorytellerAsync(ulong guildId, ulong userId, string displayName, string? scriptName);
        Task RemoveStorytellerAsync(ulong guildId, ulong userId);

        Task AddPlayerAsync(ulong guildId, ulong userId, string displayName);
        Task RemovePlayerAsync(ulong guildId, ulong userId);
        Task ClearAsync(ulong guildId);
    }
}