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
    public class DSharpNextSessionSlashCommands
    {
        private readonly IBotNextSessionService m_nextSession;

        public DSharpNextSessionSlashCommands(IBotNextSessionService nextSession)
        {
            m_nextSession = nextSession;
        }

        [Command("next")]
        [Description("Show the next scheduled session")]
        public Task NextCommand(SlashCommandContext ctx)
        {
            return m_nextSession.ShowNextAsync(new DSharpInteractionContext(ctx));
        }

        [Command("_admin_updateschedule")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Update the date and time of the next session")]
        public Task UpdateScheduleCommand(
            SlashCommandContext ctx,
            [Description("Date in MM/DD/YYYY format (leave blank for TBD)")] string? date = null,
            [Description("Time in h:mm AM/PM format (leave blank for TBD)")] string? time = null)
        {
            return m_nextSession.UpdateScheduleAsync(
                new DSharpInteractionContext(ctx),
                date,
                time);
        }

        [Command("_admin_addstoryteller")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Add or update a storyteller for the next session")]
        public async Task AddStorytellerCommand(
            SlashCommandContext ctx,
            [Description("The storyteller")] DiscordUser user,
            [Description("The script they will run (leave blank for TBD)")]
            [SlashAutoCompleteProvider<DSharpScriptAutoCompleteProvider>] string? scriptName = null)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
            {
                return;
            }

            if (ctx.Guild is null)
            {
                return;
            }

            var member = await ctx.Guild.GetMemberAsync(user.Id);

            await m_nextSession.AddStorytellerAsync(
                new DSharpInteractionContext(ctx),
                user.Id,
                member.DisplayName,
                scriptName);
        }

        [Command("_admin_removestoryteller")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Remove a storyteller from the next session")]
        public async Task RemoveStorytellerCommand(
            SlashCommandContext ctx,
            [Description("The storyteller to remove")] DiscordUser user)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
            {
                return;
            }

            await m_nextSession.RemoveStorytellerAsync(
                new DSharpInteractionContext(ctx),
                user.Id,
                user.Username);
        }

        [Command("_admin_addplayer")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Add a player for the next session")]
        public async Task AddPlayerCommand(
            SlashCommandContext ctx,
            [Description("The player to add")] DiscordUser user)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
            {
                return;
            }

            if (ctx.Guild is null)
            {
                return;
            }

            var member = await ctx.Guild.GetMemberAsync(user.Id);

            await m_nextSession.AddPlayerAsync(
                new DSharpInteractionContext(ctx),
                user.Id,
                member.DisplayName);
        }

        [Command("_admin_removeplayer")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Remove a player from the next session")]
        public async Task RemovePlayerCommand(
            SlashCommandContext ctx,
            [Description("The player to remove")] DiscordUser user)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
            {
                return;
            }

            await m_nextSession.RemovePlayerAsync(
                new DSharpInteractionContext(ctx),
                user.Id,
                user.Username);
        }

        [Command("_admin_clearschedule")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Clear the next session schedule, storytellers, and confirmed players")]
        public async Task ClearCommand(SlashCommandContext ctx)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
            {
                return;
            }

            await m_nextSession.ClearAsync(new DSharpInteractionContext(ctx));
        }
    }
}