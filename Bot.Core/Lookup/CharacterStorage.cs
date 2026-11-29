using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bot.Core.Lookup
{
    public class CharacterStorage : ICharacterStorage
    {
        private readonly IOfficialCharacterCache m_officialCache;

        private readonly ConcurrentDictionary<ulong, Lazy<Task<IReadOnlyCollection<string>>>> m_characterNamesCache = new();

        public CharacterStorage(IServiceProvider serviceProvider)
        {
            serviceProvider.Inject(out m_officialCache);
        }

        public async Task<GetCharactersResult> GetCharactersAsync(ulong guildId)
        {
            var officialResult = await m_officialCache.GetOfficialCharactersAsync();

            var items = officialResult.Items
                .Select(i => new GetCharactersItem(i.Character, i.Scripts))
                .ToArray();

            return new GetCharactersResult(items);
        }

        public async Task<IReadOnlyCollection<string>> GetCharacterNamesAsync(ulong guildId)
        {
            var cachedNames = m_characterNamesCache.GetOrAdd(
                guildId,
                id => new Lazy<Task<IReadOnlyCollection<string>>>(
                    () => LoadCharacterNamesAsync(),
                    LazyThreadSafetyMode.ExecutionAndPublication));

            try
            {
                return await cachedNames.Value;
            }
            catch
            {
                var cache = (ICollection<KeyValuePair<ulong, Lazy<Task<IReadOnlyCollection<string>>>>>)m_characterNamesCache;
                cache.Remove(new KeyValuePair<ulong, Lazy<Task<IReadOnlyCollection<string>>>>(guildId, cachedNames));
                throw;
            }
        }

        private async Task<IReadOnlyCollection<string>> LoadCharacterNamesAsync()
        {
            var officialResult = await m_officialCache.GetOfficialCharactersAsync();

            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in officialResult.Items)
                names.Add(item.Character.Name);

            return names.ToArray();
        }

        public void InvalidateCharacterNamesCache(ulong guildId)
        {
            m_characterNamesCache.TryRemove(guildId, out _);
        }

        public Task RefreshCharactersAsync(ulong guildId)
        {
            m_officialCache.InvalidateCache();
            InvalidateCharacterNamesCache(guildId);
            return Task.CompletedTask;
        }
    }
}