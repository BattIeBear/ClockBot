using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bot.Api
{
    public interface IBotLookupService
    {
        Task LookupAsync(IBotInteractionContext ctx, string lookupString);
        Task AddScriptAsync(IBotInteractionContext ctx, string name, string author, string url);
        Task RemoveScriptAsync(IBotInteractionContext ctx, string name);
        Task ListScriptsAsync(IBotInteractionContext ctx);
        Task ShowScriptAsync(IBotInteractionContext ctx, string name);
        Task<IReadOnlyCollection<string>> GetCharacterNamesAsync(ulong guildId, string searchString);
        Task<IReadOnlyCollection<string>> GetScriptNamesAsync(ulong guildId, string searchString);
        Task<string?> GetScriptUrlAsync(ulong guildId, string name);
    }
}