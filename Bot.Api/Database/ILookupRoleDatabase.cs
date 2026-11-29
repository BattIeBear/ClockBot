using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bot.Api.Database
{
    public interface ILookupRoleDatabase
    {
        Task<IReadOnlyCollection<ILookupRoleRecord>> GetScriptsAsync(ulong guildId);

        Task AddScriptAsync(ulong guildId, string name, string author, string url);

        Task RemoveScriptAsync(ulong guildId, string name);
    }
}
