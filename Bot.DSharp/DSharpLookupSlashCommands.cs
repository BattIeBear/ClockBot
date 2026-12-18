using Bot.Api;
using DSharpPlus.Commands;
using DSharpPlus.Commands.ContextChecks;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Entities;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Bot.DSharp
{
    public class DSharpLookupSlashCommands
    {
        private readonly IBotLookupService m_botLookup;

        public DSharpLookupSlashCommands(IBotLookupService botLookup)
        {
            m_botLookup = botLookup;
        }

        [Command("role")]
        [Description("Look up a role")]
        public Task LookupCommand(
            SlashCommandContext ctx,
            [Description("Role you want to look up")]
            [SlashAutoCompleteProvider<DSharpRoleAutoCompleteProvider>] string lookupString)
        {
            return m_botLookup.LookupAsync(new DSharpInteractionContext(ctx), lookupString);
        }

        [Command("_admin_addscript")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Register a custom Blood on the Clocktower script")]
        public async Task AddScriptCommand(
            SlashCommandContext ctx,
            [Description("Name of the script")] string name,
            [Description("Author of the script")] string author,
            [Description("Blood on the Clocktower Script Maker link")] string link)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
                return;

            await m_botLookup.AddScriptAsync(
                new DSharpInteractionContext(ctx),
                name,
                author,
                link);
        }

        [Command("_admin_removescript")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Remove a custom script from this server")]
        public async Task RemoveScriptCommand(
            SlashCommandContext ctx,
            [Description("Name of the custom script")] string name)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
                return;

            await m_botLookup.RemoveScriptAsync(
                new DSharpInteractionContext(ctx),
                name);
        }

        [Command("showallscripts")]
        [Description("List official and custom scripts available to this server")]
        public Task ListScriptsCommand(SlashCommandContext ctx)
        {
            return m_botLookup.ListScriptsAsync(new DSharpInteractionContext(ctx));
        }

        [Command("showscript")]
        [Description("Show a script's details and Script Maker link")]
        public Task ShowScriptCommand(
            SlashCommandContext ctx,
            [Description("Name of the script")] string name)
        {
            return m_botLookup.ShowScriptAsync(
                new DSharpInteractionContext(ctx),
                name);
        }
    }
}