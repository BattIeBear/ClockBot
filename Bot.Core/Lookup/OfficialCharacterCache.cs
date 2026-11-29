using Bot.Api;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bot.Core.Lookup
{
    public class OfficialCharacterCache : IOfficialCharacterCache
    {
        private readonly IDateTime DateTime;

        private readonly IOfficialUrlProvider m_urlProvider;
        private readonly IOfficialScriptParser m_scriptParser;
        private readonly IStringDownloader m_downloader;

        private GetOfficialCharactersResult? m_lastResult;
        private DateTime m_lastResultTime = System.DateTime.MinValue;

        public OfficialCharacterCache(IServiceProvider serviceProvider)
        {
            serviceProvider.Inject(out DateTime);

            serviceProvider.Inject(out m_urlProvider);
            serviceProvider.Inject(out m_scriptParser);
            serviceProvider.Inject(out m_downloader);
        }

        public async Task<GetOfficialCharactersResult> GetOfficialCharactersAsync()
        {
            var now = DateTime.Now;

            if (m_lastResult != null && m_lastResultTime > now - TimeSpan.FromDays(1))
            {
                return m_lastResult;
            }

            var scriptTasks = m_urlProvider.ScriptUrls
                .Select(url => m_downloader.DownloadStringAsync(url))
                .ToArray();

            var characterUrls = m_urlProvider.CharacterUrls.ToArray();
            var specialCharacterUrls = m_urlProvider.SpecialCharacterUrls.ToArray();

            var allCharacterUrls = characterUrls
                .Concat(specialCharacterUrls)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var characterTasks = allCharacterUrls.ToDictionary(
                url => url,
                url => m_downloader.DownloadStringAsync(url),
                StringComparer.OrdinalIgnoreCase);

            await Task.WhenAll(scriptTasks.Concat(characterTasks.Values).ToArray());

            var validScripts = scriptTasks
                .Select(task => task.Result.Data)
                .Where(data => data != null)
                .Select(data => data!);

            var downloadedCharacters = characterTasks.ToDictionary(
                entry => entry.Key,
                entry => entry.Value.Result.Data,
                StringComparer.OrdinalIgnoreCase);

            var validCharacters = characterUrls
                .Select(url => downloadedCharacters[url])
                .Where(data => data != null)
                .Select(data => data!);

            var validSpecialCharacters = specialCharacterUrls
                .Select(url => downloadedCharacters[url])
                .Where(data => data != null)
                .Select(data => data!);

            m_lastResult = m_scriptParser.ParseOfficialData(validScripts, validCharacters, validSpecialCharacters);
            m_lastResultTime = now;

            return m_lastResult;
        }

        public void InvalidateCache()
        {
            m_lastResult = null;
        }
    }
}
