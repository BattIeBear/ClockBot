using Bot.Api;
using Bot.Api.Database;
using DSharpPlus.Commands;
using DSharpPlus.Commands.ContextChecks;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bot.DSharp
{
    public class DSharpGameRecordSlashCommands
    {
        private readonly IGameRecordDatabase m_database;

        public DSharpGameRecordSlashCommands(IGameRecordDatabase database)
        {
            m_database = database;
        }

        [Command("_admin_addnewrecord")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Add a completed game to the game record")]
        public async Task AddNewRecordCommand(
    SlashCommandContext ctx,
    [Description("Game date in MM/DD/YY format")] string gameDate,
    [Description("Game number for that date (1, 2, 3, etc.)")] int gameInt,
    [Description("Whether Good won")] bool goodWin,
    [Description("Comma-separated names of Good players")] string goodPlayers,
    [Description("Comma-separated names of Evil players")] string evilPlayers,
    [Description("Special win conditions, separated by commas, or None")] string? specialWinConditions = null,
    [Description("Whether a Storyteller mistake affected the result")] bool storytellerMistake = false)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx) || ctx.Guild is null)
            {
                return;
            }

            var interaction = new DSharpInteractionContext(ctx);
            await interaction.DeferInteractionResponse();

            var parsed = await TryParseRecordInput(interaction, gameDate, gameInt, goodPlayers, evilPlayers);

            if (parsed is null)
            {
                return;
            }

            var record = new GameRecordInput(
                ctx.Guild.Id,
                parsed.Date,
                gameInt,
                goodWin,
                parsed.GoodNames,
                parsed.EvilNames,
                NormalizeSpecialConditions(specialWinConditions),
                storytellerMistake);

            var added = await m_database.AddRecordAsync(record);

            if (!added)
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("A game record already exists for that date and game number. Use `/_admin_adjustrecord` to change it."));
                return;
            }

            await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Game record added."));
        }

        [Command("_admin_adjustrecord")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Adjust an existing game record")]
        public async Task AdjustRecordCommand(
            SlashCommandContext ctx,
            [Description("Game date in MM/DD/YY format")] string gameDate,
            [Description("Game number for that date")] int gameInt,
            [Description("Whether Good won")] bool goodWin,
            [Description("Comma-separated names of Good players")] string goodPlayers,
            [Description("Comma-separated names of Evil players")] string evilPlayers,
            [Description("Special win conditions, separated by commas, or None")] string? specialWinConditions = null,
            [Description("Whether a Storyteller mistake affected the result")] bool storytellerMistake = false)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx) || ctx.Guild is null)
            {
                return;
            }

            var interaction = new DSharpInteractionContext(ctx);
            await interaction.DeferInteractionResponse();

            var parsed = await TryParseRecordInput(interaction, gameDate, gameInt, goodPlayers, evilPlayers);

            if (parsed is null)
            {
                return;
            }

            var record = new GameRecordInput(
                ctx.Guild.Id,
                parsed.Date,
                gameInt,
                goodWin,
                parsed.GoodNames,
                parsed.EvilNames,
                NormalizeSpecialConditions(specialWinConditions),
                storytellerMistake);

            var adjusted = await m_database.AdjustRecordAsync(record);

            if (!adjusted)
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("No game record exists for that date and game number."));
                return;
            }

            await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Game record updated."));
        }

        [Command("_admin_removerecord")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        [Description("Remove a game record")]
        public async Task RemoveRecordCommand(
            SlashCommandContext ctx,
            [Description("Game date in MM/DD/YY format")] string gameDate,
            [Description("Game number for that date")] int gameInt)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx) || ctx.Guild is null)
            {
                return;
            }

            var interaction = new DSharpInteractionContext(ctx);
            await interaction.DeferInteractionResponse();

            if (!TryParseDate(gameDate, out var parsedDate))
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Invalid date. Use **MM/DD/YYYY** or **MM/DD/YY**."));
                return;
            }

            if (gameInt < 1)
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Game number must be at least **1**."));
                return;
            }

            var removed = await m_database.RemoveRecordAsync(ctx.Guild.Id, parsedDate, gameInt);

            if (!removed)
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("No game record exists for that date and game number."));
                return;
            }

            await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Game record removed."));
        }

        [Command("record")]
        [Description("Show the recorded game results")]
        public async Task RecordCommand(SlashCommandContext ctx)
        {
            if (ctx.Guild is null)
            {
                return;
            }

            var interaction = new DSharpInteractionContext(ctx);
            await interaction.DeferInteractionResponse();

            var records = await m_database.GetRecordsAsync(ctx.Guild.Id);

            if (records.Count == 0)
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("No games have been recorded yet."));
                return;
            }

            var orderedRecords = records
                .OrderBy(record => record.Date)
                .ThenBy(record => record.GameInt)
                .ToList();

            var goodWins = orderedRecords.Count(record => record.GoodWin);
            var evilWins = orderedRecords.Count - goodWins;
            var storytellerMistakeWins = orderedRecords.Count(record => record.StorytellerMistake);

            var streaks = CalculateCurrentStreaks(orderedRecords);
            var highestStreak = streaks.Count == 0 ? 0 : streaks.Max(streak => streak.Value);
            var streakLeaders = streaks
                .Where(streak => streak.Value == highestStreak)
                .OrderBy(streak => streak.Key, StringComparer.OrdinalIgnoreCase)
                .Select(streak => streak.Key)
                .ToList();

            var specialConditionCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var record in orderedRecords)
            {
                foreach (var condition in SplitNames(record.SpecialWinConditions))
                {
                    if (specialConditionCounts.ContainsKey(condition))
                    {
                        specialConditionCounts[condition]++;
                    }
                    else
                    {
                        specialConditionCounts.Add(condition, 1);
                    }
                }
            }

            var output = new StringBuilder();

            //output.AppendLine($"Games Played: **{orderedRecords.Count}**");
            output.AppendLine($"Good Wins: **{goodWins}**");
            output.AppendLine($"Evil Wins: **{evilWins}**");

            if (highestStreak == 0)
            {

            }
            else
            {
                output.AppendLine($"Highest Current Winstreak: **{highestStreak}** ({string.Join(", ", streakLeaders)})");
            }

            if (specialConditionCounts.Count > 0)
            {
                output.AppendLine();
                //output.AppendLine("**Special Win Conditions**");

                foreach (var condition in specialConditionCounts.OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase))
                {
                    output.AppendLine($"{condition.Key} Wins: **{condition.Value}**");
                }
            }

            output.AppendLine();
            output.AppendLine($"Wins by Storyteller Mistake: **{storytellerMistakeWins}**");

            await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent(output.ToString()));
        }

        private static async Task<RecordInput?> TryParseRecordInput(
            IBotInteractionContext interaction,
            string gameDate,
            int gameInt,
            string goodPlayers,
            string evilPlayers)
        {
            if (!TryParseDate(gameDate, out var parsedDate))
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Invalid date. Use **MM/DD/YYYY** or **MM/DD/YY**."));
                return null;
            }

            if (gameInt < 1)
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Game number must be at least **1**."));
                return null;
            }

            var goodNames = SplitNames(goodPlayers).ToList();
            var evilNames = SplitNames(evilPlayers).ToList();

            if (goodNames.Count == 0 || evilNames.Count == 0)
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Both teams must have at least one player."));
                return null;
            }

            var allNames = goodNames.Concat(evilNames).ToList();

            if (allNames.Distinct(StringComparer.OrdinalIgnoreCase).Count() != allNames.Count)
            {
                await interaction.EditResponseAsync(new DSharpWebhookBuilder(new DiscordWebhookBuilder()).WithContent("Player names must be unique. A player cannot appear twice or on both teams."));
                return null;
            }

            return new RecordInput(parsedDate, goodNames, evilNames);
        }

        private static bool TryParseDate(string gameDate, out DateTime parsedDate)
        {
            gameDate = gameDate.Trim();

            if (gameDate.Length == 8 && gameDate[2] == '/' && gameDate[5] == '/')
            {
                gameDate = gameDate.Insert(6, "20");
            }

            return DateTime.TryParseExact(
                gameDate,
                "MM/dd/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out parsedDate);
        }

        private static IEnumerable<string> SplitNames(string? names)
        {
            if (string.IsNullOrWhiteSpace(names))
            {
                return Enumerable.Empty<string>();
            }

            return names.Split(',')
                .Select(name => name.Trim())
                .Where(name => !string.IsNullOrWhiteSpace(name));
        }

        private static string? NormalizeSpecialConditions(string? conditions)
        {
            if (string.IsNullOrWhiteSpace(conditions) ||
                string.Equals(conditions.Trim(), "None", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var normalized = string.Join(", ", SplitNames(conditions).Distinct(StringComparer.OrdinalIgnoreCase));

            return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
        }

        private static Dictionary<string, int> CalculateCurrentStreaks(
            IReadOnlyList<IGameRecord> records)
        {
            var streaks = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var record in records)
            {
                foreach (var player in record.GoodPlayers)
                {
                    if (!streaks.ContainsKey(player))
                    {
                        streaks[player] = 0;
                    }

                    streaks[player] = record.GoodWin ? streaks[player] + 1 : 0;
                }

                foreach (var player in record.EvilPlayers)
                {
                    if (!streaks.ContainsKey(player))
                    {
                        streaks[player] = 0;
                    }

                    streaks[player] = !record.GoodWin ? streaks[player] + 1 : 0;
                }
            }

            return streaks;
        }

        private sealed class RecordInput
        {
            public DateTime Date { get; }
            public List<string> GoodNames { get; }
            public List<string> EvilNames { get; }

            public RecordInput(DateTime date, List<string> goodNames, List<string> evilNames)
            {
                Date = date;
                GoodNames = goodNames;
                EvilNames = evilNames;
            }
        }

        private sealed class GameRecordInput : IGameRecord
        {
            public ulong GuildId { get; }
            public DateTime Date { get; }
            public int GameInt { get; }
            public bool GoodWin { get; }
            public IReadOnlyList<string> GoodPlayers { get; }
            public IReadOnlyList<string> EvilPlayers { get; }
            public string? SpecialWinConditions { get; }
            public bool StorytellerMistake { get; }

            public GameRecordInput(
                ulong guildId,
                DateTime date,
                int gameInt,
                bool goodWin,
                IReadOnlyList<string> goodPlayers,
                IReadOnlyList<string> evilPlayers,
                string? specialWinConditions,
                bool storytellerMistake)
            {
                GuildId = guildId;
                Date = date.Date;
                GameInt = gameInt;
                GoodWin = goodWin;
                GoodPlayers = goodPlayers;
                EvilPlayers = evilPlayers;
                SpecialWinConditions = specialWinConditions;
                StorytellerMistake = storytellerMistake;
            }
        }
    }
}
