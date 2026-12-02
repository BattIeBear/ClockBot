using Bot.Api;
using Bot.Api.Database;
using Bot.Core.Interaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bot.Core.Lookup
{
    public class BotLookupService : IBotLookupService
    {
        private readonly IGuildInteractionWrapper m_interactionWrapper;
        private readonly ILookupRoleDatabase m_lookupDb;
        private readonly ICharacterLookup m_characterLookup;
        private readonly IOfficialUrlProvider m_urlProvider;
        private readonly ILookupEmbedBuilder m_lookupEmbedBuilder;

        public BotLookupService(IServiceProvider serviceProvider)
        {
            serviceProvider.Inject(out m_interactionWrapper);
            serviceProvider.Inject(out m_lookupDb);
            serviceProvider.Inject(out m_characterLookup);
            serviceProvider.Inject(out m_urlProvider);
            serviceProvider.Inject(out m_lookupEmbedBuilder);
        }

        public Task LookupAsync(IBotInteractionContext ctx, string lookupString) =>
            m_interactionWrapper.WrapInteractionAsync(
                $"Looking up \"{lookupString}\"...",
                ctx,
                l => PerformLookupAsync(l, ctx, lookupString));

        public Task AddScriptAsync(IBotInteractionContext ctx, string name, string author, string url) =>
            m_interactionWrapper.WrapInteractionAsync(
                $"Adding script \"{name}\"...",
                ctx,
                l => PerformAddScriptAsync(l, ctx, name, author, url));

        public Task RemoveScriptAsync(IBotInteractionContext ctx, string name) =>
            m_interactionWrapper.WrapInteractionAsync(
                $"Removing script \"{name}\"...",
                ctx,
                l => PerformRemoveScriptAsync(l, ctx, name));

        public Task ListScriptsAsync(IBotInteractionContext ctx) =>
            m_interactionWrapper.WrapInteractionAsync(
                "Finding registered scripts...",
                ctx,
                l => PerformListScriptsAsync(l, ctx));

        public Task ShowScriptAsync(IBotInteractionContext ctx, string name) =>
            m_interactionWrapper.WrapInteractionAsync(
                $"Finding script \"{name}\"...",
                ctx,
                l => PerformShowScriptAsync(l, ctx, name));

        public Task<IReadOnlyCollection<string>> GetCharacterNamesAsync(ulong guildId, string searchString) => m_characterLookup.GetCharacterNamesAsync(guildId, searchString);
        
        public async Task<IReadOnlyCollection<string>> GetScriptNamesAsync(ulong guildId, string searchString)
        {
            var customScripts = await m_lookupDb.GetScriptsAsync(guildId);

            return m_urlProvider.ScriptMakerUrls.Keys
                .Concat(customScripts.Select(x => x.Name))
                .Where(x => x.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
        private async Task<InteractionResult> PerformLookupAsync(IProcessLogger _, IBotInteractionContext ctx, string lookupString)
        {
            var lookupResult = await m_characterLookup.LookupCharacterAsync(ctx.Guild.Id, lookupString);

            if (lookupResult.Items.Count == 0)
            {
                return $"Found no results for \"{lookupString}\"";
            }

            string message = $"Found {lookupResult.Items.Count} result{(lookupResult.Items.Count > 1 ? "s" : "")} for \"{lookupString}\"";
            var embeds = lookupResult.Items.Select(m_lookupEmbedBuilder.BuildLookupEmbed).ToArray();
            return InteractionResult.FromMessageAndEmbeds(message, embeds);
        }

        private async Task<InteractionResult> PerformAddScriptAsync(IProcessLogger _, IBotInteractionContext ctx, string name, string author, string url)
        {
            name = name.Trim();
            author = author.Trim();
            url = url.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return "A script name is required.";
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                return "A script author is required.";
            }

            if (!IsValidScriptMakerUrl(url))
            {
                return "The link must be a valid Blood on the Clocktower Script Maker link.\n\nSee: https://script.bloodontheclocktower.com/ and then use the \"Copy Script Link\" option to get a valid link.";
            }

            if (m_urlProvider.ScriptMakerUrls.Keys.Any(x =>
                string.Equals(x, name, StringComparison.OrdinalIgnoreCase)))
            {
                return $"\"{name}\" is an official script and cannot be registered as a custom script.";
            }

            var scripts = await m_lookupDb.GetScriptsAsync(ctx.Guild.Id);

            if (scripts.Any(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                return $"A custom script named \"{name}\" is already registered on this server.";
            }

            await m_lookupDb.AddScriptAsync(ctx.Guild.Id, name, author, url);

            return $"Custom script \"{name}\" by {author} has been added to this server.";
        }

        private async Task<InteractionResult> PerformRemoveScriptAsync(IProcessLogger _, IBotInteractionContext ctx, string name)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return "A script name is required.";

            var scripts = await m_lookupDb.GetScriptsAsync(ctx.Guild.Id);
            var script = scripts.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));

            if (script == null)
            {
                return $"No custom script named \"{name}\" was found on this server.";
            }

            await m_lookupDb.RemoveScriptAsync(ctx.Guild.Id, name);

            return $"Custom script \"{script.Name}\" has been removed from this server.";
        }


        private async Task<InteractionResult> PerformListScriptsAsync(
            IProcessLogger _, IBotInteractionContext ctx)
        {
            var customScripts = await m_lookupDb.GetScriptsAsync(ctx.Guild.Id);

            if (m_urlProvider.ScriptMakerUrls.Count == 0 && customScripts.Count == 0)
            {
                return "No scripts are available.";
            }

            const string reset = "\x1b[0m";
            const string red = "\x1b[31m";
            const string yellow = "\x1b[93m";
            const string purple = "\x1b[95m";
            const string white = "\x1b[97m";

            var sb = new StringBuilder();

            sb.AppendLine("Official Scripts:");
            foreach (var entry in m_urlProvider.ScriptMakerUrls)
            {
                string author = m_urlProvider.ScriptAuthors.TryGetValue(entry.Key, out var officialAuthor)
                    ? officialAuthor
                    : "Author not available";

                string color = entry.Key switch
                {
                    "Trouble Brewing" => red,
                    "Bad Moon Rising" => yellow,
                    "Sects & Violets" => purple,
                    _ => white
                };

                sb.AppendLine($"{color}{entry.Key}\tby\t{author}{reset}");
            }
            if (customScripts.Count == 0)
            {
                sb.AppendLine($"{white}\nNo custom scripts are registered on this server.{reset}");
            }
            else
            {
                sb.AppendLine($"{white}\nCustom Scripts:{reset}");
            }
            foreach (var script in customScripts.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase))
            {
                sb.AppendLine($"{white}{script.Name}\tby\t{script.Author}{reset}");
            }

            if (sb.Length == 0)
            {
                return "No scripts are available.";
            }

            return InteractionResult.FromMessage($"```ansi\n{sb}```");
        }



        private async Task<InteractionResult> PerformShowScriptAsync(
            IProcessLogger _,
            IBotInteractionContext ctx,
            string name)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return "A script name is required.";
            }

            string? scriptUrl = await GetScriptUrlAsync(ctx.Guild.Id, name);

            if (scriptUrl == null)
            {
                return $"No script named \"{name}\" was found.";
            }

            var officialEntry = m_urlProvider.ScriptMakerUrls.FirstOrDefault(x =>
                string.Equals(x.Key, name, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(officialEntry.Key))
            {
                string author = m_urlProvider.ScriptAuthors.TryGetValue(officialEntry.Key, out var officialAuthor)
                    ? officialAuthor
                    : "Author not available";

                return InteractionResult.FromMessage($"**{officialEntry.Key}**\nAuthor: {author}\n[Open Script Maker]({scriptUrl})");
            }

            var customScripts = await m_lookupDb.GetScriptsAsync(ctx.Guild.Id);
            var customScript = customScripts.First(x =>
                string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));

            return InteractionResult.FromMessage($"**{customScript.Name}**\nAuthor: {customScript.Author}\n[Open Script Maker]({scriptUrl})");
        }


        private static bool IsValidScriptMakerUrl(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                return false;
            }

            if (uri.Scheme != Uri.UriSchemeHttps || !string.Equals(uri.Host, "script.bloodontheclocktower.com", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return uri.Query
                .Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Any(x =>
                {
                    var parameter = x.TrimStart('?').Split('=', 2);
                    return parameter.Length == 2 &&
                           string.Equals(parameter[0], "script", StringComparison.OrdinalIgnoreCase) &&
                           !string.IsNullOrWhiteSpace(parameter[1]);
                });
        }

        public async Task<string?> GetScriptUrlAsync(ulong guildId, string name)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            var officialEntry = m_urlProvider.ScriptMakerUrls.FirstOrDefault(x =>
                string.Equals(x.Key, name, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(officialEntry.Key))
            {
                return officialEntry.Value;
            }

            var customScripts = await m_lookupDb.GetScriptsAsync(guildId);
            var customScript = customScripts.FirstOrDefault(x =>
                string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));

            return customScript?.Url;
        }
    }
}
