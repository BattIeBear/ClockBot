using System.Threading.Tasks;

namespace Bot.Api
{
    public interface IBotNextSessionService
    {
        Task ShowNextAsync(IBotInteractionContext ctx);

        Task UpdateScheduleAsync(IBotInteractionContext ctx, string? date, string? time);

        Task AddStorytellerAsync(IBotInteractionContext ctx, ulong userId, string displayName, string? scriptName);
        Task RemoveStorytellerAsync(IBotInteractionContext ctx, ulong userId, string displayName);

        Task AddPlayerAsync(IBotInteractionContext ctx, ulong userId, string displayName);
        Task RemovePlayerAsync(IBotInteractionContext ctx, ulong userId, string displayName);
        Task ClearAsync(IBotInteractionContext ctx);
    }
}