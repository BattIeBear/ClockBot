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

        private readonly object m_cacheLock = new object();

        private GetOfficialCharactersResult? m_lastResult;
        private DateTime m_lastResultTime = System.DateTime.MinValue;
        private Task<GetOfficialCharactersResult>? m_refreshTask;
        private long m_cacheVersion;

        public OfficialCharacterCache(IServiceProvider serviceProvider)
        {
            serviceProvider.Inject(out DateTime);

            serviceProvider.Inject(out m_urlProvider);
            serviceProvider.Inject(out m_scriptParser);
            serviceProvider.Inject(out m_downloader);
        }

        public Task<GetOfficialCharactersResult> GetOfficialCharactersAsync()
        {
            var now = DateTime.Now;
            TaskCompletionSource<GetOfficialCharactersResult>? refreshCompletion;
            long refreshVersion;

            lock (m_cacheLock)
            {
                if (m_lastResult != null && m_lastResultTime > now - TimeSpan.FromDays(1))
                {
                    return Task.FromResult(m_lastResult);
                }

                if (m_refreshTask != null)
                {
                    return m_refreshTask;
                }

                refreshCompletion = new TaskCompletionSource<GetOfficialCharactersResult>(
                    TaskCreationOptions.RunContinuationsAsynchronously);

                m_refreshTask = refreshCompletion.Task;
                refreshVersion = m_cacheVersion;
            }

            _ = RefreshCacheAsync(now, refreshVersion, refreshCompletion);

            return refreshCompletion.Task;
        }

        private async Task RefreshCacheAsync(
            DateTime refreshTime,
            long refreshVersion,
            TaskCompletionSource<GetOfficialCharactersResult> completion)
        {
            try
            {
                var scriptUrls = m_urlProvider.ScriptUrls.ToArray();
                var characterUrls = m_urlProvider.CharacterUrls.ToArray();
                var specialCharacterUrls = m_urlProvider.SpecialCharacterUrls.ToArray();

                var scriptTasks = scriptUrls
                    .Select(url => m_downloader.DownloadStringAsync(url))
                    .ToArray();

                var allCharacterUrls = characterUrls
                    .Concat(specialCharacterUrls)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                var characterTasks = allCharacterUrls.ToDictionary(
                    url => url,
                    url => m_downloader.DownloadStringAsync(url),
                    StringComparer.OrdinalIgnoreCase);

                await Task.WhenAll(scriptTasks.Concat(characterTasks.Values).ToArray());

                var failedUrls = scriptUrls
                    .Where((url, index) => scriptTasks[index].Result.Data == null)
                    .Concat(allCharacterUrls
                        .Where(url => characterTasks[url].Result.Data == null))
                    .ToArray();

                if (failedUrls.Length > 0)
                {
                    throw new InvalidOperationException(
                        $"Failed to download official character data from: {string.Join(", ", failedUrls)}");
                }

                var validScripts = scriptTasks
                    .Select(task => task.Result.Data!)
                    .ToArray();

                var downloadedCharacters = characterTasks.ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value.Result.Data!,
                    StringComparer.OrdinalIgnoreCase);

                var validCharacters = characterUrls
                    .Select(url => downloadedCharacters[url])
                    .ToArray();

                var validSpecialCharacters = specialCharacterUrls
                    .Select(url => downloadedCharacters[url])
                    .ToArray();

                var result = m_scriptParser.ParseOfficialData(
                    validScripts,
                    validCharacters,
                    validSpecialCharacters);

                lock (m_cacheLock)
                {
                    if (m_cacheVersion == refreshVersion)
                    {
                        m_lastResult = result;
                        m_lastResultTime = refreshTime;
                    }

                    if (m_refreshTask == completion.Task)
                    {
                        m_refreshTask = null;
                    }
                }

                completion.TrySetResult(result);
            }
            catch (Exception ex)
            {
                lock (m_cacheLock)
                {
                    if (m_refreshTask == completion.Task)
                    {
                        m_refreshTask = null;
                    }
                }

                completion.TrySetException(ex);
            }
        }

        public void InvalidateCache()
        {
            lock (m_cacheLock)
            {
                m_lastResult = null;
                m_cacheVersion++;
                m_refreshTask = null;
            }
        }
    }
}