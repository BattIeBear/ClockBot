using Bot.Api;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bot.DSharp
{
    public class DSharpScriptAutoCompleteProvider : IAutoCompleteProvider
    {
        private readonly IBotLookupService m_botLookup;

        public DSharpScriptAutoCompleteProvider(IBotLookupService botLookup)
        {
            m_botLookup = botLookup;
        }

        public async ValueTask<IEnumerable<DiscordAutoCompleteChoice>> AutoCompleteAsync(AutoCompleteContext context)
        {
            if (context.Guild is null)
            {
                return Enumerable.Empty<DiscordAutoCompleteChoice>();
            }

            var names = await m_botLookup.GetScriptNamesAsync(
                context.Guild.Id,
                context.UserInput ?? string.Empty);

            return names.Take(25).Select(name => new DiscordAutoCompleteChoice(name, name));
        }
    }
}