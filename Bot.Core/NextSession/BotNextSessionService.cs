using Bot.Api;
using Bot.Api.Database;
using Bot.Core.Interaction;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bot.Core.NextSession
{
    public class BotNextSessionService : IBotNextSessionService
    {
        private readonly IGuildInteractionWrapper m_interactionWrapper;
        private readonly INextSessionDatabase m_nextSessionDatabase;
        private readonly IBotLookupService m_botLookup;

        public BotNextSessionService(IServiceProvider serviceProvider)
        {
            serviceProvider.Inject(out m_interactionWrapper);
            serviceProvider.Inject(out m_nextSessionDatabase);
            serviceProvider.Inject(out m_botLookup);
        }

        public Task ShowNextAsync(IBotInteractionContext ctx)
        {
            return m_interactionWrapper.WrapInteractionAsync(
                "Showing the next scheduled session...",
                ctx,
                l => PerformShowNextAsync(l, ctx));
        }

        private async Task<InteractionResult> PerformShowNextAsync(
            IProcessLogger _,
            IBotInteractionContext ctx)
        {
            var session = await m_nextSessionDatabase.GetNextSessionAsync(ctx.Guild.Id);

            var message = new StringBuilder();

            string date = string.IsNullOrWhiteSpace(session?.Date) ? "*TBD*" : session.Date;
            string time = string.IsNullOrWhiteSpace(session?.Time) ? "*TBD*" : session.Time;

            message.AppendLine("**Next Session:**");
            message.AppendLine($"{date} *at* {time}");
            message.AppendLine();
            message.AppendLine("**Storyteller(s):**");

            if (session == null || session.Storytellers.Count == 0)
            {
                message.AppendLine("*No Storytellers Announced*");
            }
            else
            {
                foreach (var storyteller in session.Storytellers)
                {
                    string script = "*TBD*";

                    if (!string.IsNullOrWhiteSpace(storyteller.ScriptName))
                    {
                        string? scriptUrl = await m_botLookup.GetScriptUrlAsync(
                            ctx.Guild.Id,
                            storyteller.ScriptName);

                        if (!string.IsNullOrWhiteSpace(scriptUrl))
                        {
                            // the brackets remove the preview
                            script = $"[{storyteller.ScriptName}](<{scriptUrl}>)";
                        }
                    }

                    message.AppendLine($"{storyteller.DisplayName} running {script}");
                }
            }

            message.AppendLine();
            message.AppendLine("**Confirmed:**");

            if (session == null || session.ConfirmedPlayers.Count == 0)
            {
                message.AppendLine("*No players confirmed yet*");
            }
            else
            {
                foreach (var player in session.ConfirmedPlayers)
                {
                    message.AppendLine(player.DisplayName);
                }
            }

            return message.ToString();
        }

        public Task UpdateScheduleAsync(
            IBotInteractionContext ctx,
            string? date,
            string? time)
        {
            return m_interactionWrapper.WrapInteractionAsync(
                "Updating the next session schedule...",
                ctx,
                l => PerformUpdateScheduleAsync(l, ctx, date, time));
        }

        private async Task<InteractionResult> PerformUpdateScheduleAsync(
            IProcessLogger _,
            IBotInteractionContext ctx,
            string? date,
            string? time)
        {
            date = string.IsNullOrWhiteSpace(date) ? null : date.Trim();
            time = string.IsNullOrWhiteSpace(time) ? null : time.Trim();

            if (date != null)
            {
                if (!DateTime.TryParseExact(
                    date,
                    new[] { "MM-dd-yyyy", "MM/dd/yyyy","MM-dd-yy", "MM/dd/yy" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedDate))
                {
                    return "Invalid date. Please use MM/DD/YYYY.";
                }

                date = parsedDate.ToString("MM/dd/yyyy");
            }

            if (time != null)
            {
                if (!DateTime.TryParseExact(
                    time,
                    new[] { "h:mm tt", "hh:mm tt" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedTime))
                {
                    return "Invalid time. Please use h:mm AM/PM, such as 7:30 PM.";
                }

                time = parsedTime.ToString("h:mm tt");
            }

            await m_nextSessionDatabase.UpdateScheduleAsync(ctx.Guild.Id, date, time);

            return $"Next session schedule updated.\nDate: {date ?? "TBD"}\nTime: {time ?? "TBD"}";
        }

        public Task AddStorytellerAsync(
            IBotInteractionContext ctx,
            ulong userId,
            string displayName,
            string? scriptName)
        {
            return m_interactionWrapper.WrapInteractionAsync(
                $"Adding {displayName} as a storyteller...",
                ctx,
                l => PerformAddStorytellerAsync(l, ctx, userId, displayName, scriptName));
        }

        private async Task<InteractionResult> PerformAddStorytellerAsync(
            IProcessLogger _,
            IBotInteractionContext ctx,
            ulong userId,
            string displayName,
            string? scriptName)
        {
            var availableScripts = await m_botLookup.GetScriptNamesAsync(
                ctx.Guild.Id,
                string.Empty);

            if (string.IsNullOrWhiteSpace(scriptName) ||
                !availableScripts.Any(x => string.Equals(
                    x,
                    scriptName.Trim(),
                    StringComparison.OrdinalIgnoreCase)))
            {
                scriptName = null;
            }
            else
            {
                scriptName = availableScripts.First(x => string.Equals(
                    x,
                    scriptName.Trim(),
                    StringComparison.OrdinalIgnoreCase));
            }

            await m_nextSessionDatabase.AddStorytellerAsync(
                ctx.Guild.Id,
                userId,
                displayName,
                scriptName);

            return $"{displayName} has been added as a storyteller.\nScript: {scriptName ?? "TBD"}";
        }

        public Task RemoveStorytellerAsync(
            IBotInteractionContext ctx,
            ulong userId,
            string displayName)
        {
            return m_interactionWrapper.WrapInteractionAsync(
                $"Removing {displayName} from the storyteller list...",
                ctx,
                l => PerformRemoveStorytellerAsync(l, ctx, userId, displayName));
        }

        private async Task<InteractionResult> PerformRemoveStorytellerAsync(
            IProcessLogger _,
            IBotInteractionContext ctx,
            ulong userId,
            string displayName)
        {
            await m_nextSessionDatabase.RemoveStorytellerAsync(ctx.Guild.Id, userId);

            return $"{displayName} has been removed from the storyteller list.";
        }

        public Task AddPlayerAsync(
            IBotInteractionContext ctx,
            ulong userId,
            string displayName)
        {
            return m_interactionWrapper.WrapInteractionAsync(
                $"Confirming {displayName} as a player...",
                ctx,
                l => PerformAddPlayerAsync(l, ctx, userId, displayName));
        }

        private async Task<InteractionResult> PerformAddPlayerAsync(
            IProcessLogger _,
            IBotInteractionContext ctx,
            ulong userId,
            string displayName)
        {
            await m_nextSessionDatabase.AddPlayerAsync(
                ctx.Guild.Id,
                userId,
                displayName);

            return $"{displayName} has been confirmed for the next session.";
        }

        public Task RemovePlayerAsync(
            IBotInteractionContext ctx,
            ulong userId,
            string displayName)
        {
            return m_interactionWrapper.WrapInteractionAsync(
                $"Removing {displayName} from the confirmed player list...",
                ctx,
                l => PerformRemovePlayerAsync(l, ctx, userId, displayName));
        }

        private async Task<InteractionResult> PerformRemovePlayerAsync(
            IProcessLogger _,
            IBotInteractionContext ctx,
            ulong userId,
            string displayName)
        {
            await m_nextSessionDatabase.RemovePlayerAsync(ctx.Guild.Id, userId);

            return $"{displayName} has been removed from the confirmed player list.";
        }

        public Task ClearAsync(IBotInteractionContext ctx)
        {
            return m_interactionWrapper.WrapInteractionAsync(
                "Clearing the next scheduled session...",
                ctx,
                l => PerformClearAsync(l, ctx));
        }

        private async Task<InteractionResult> PerformClearAsync(
            IProcessLogger _,
            IBotInteractionContext ctx)
        {
            await m_nextSessionDatabase.ClearAsync(ctx.Guild.Id);

            return "The next session schedule has been cleared.";
        }
    }
}