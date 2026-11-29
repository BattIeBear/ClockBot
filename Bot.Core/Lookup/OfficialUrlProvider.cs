using System;
using System.Collections.Generic;

namespace Bot.Core.Lookup
{
    public class OfficialUrlProvider : IOfficialUrlProvider
    {
        public IReadOnlyCollection<string> ScriptUrls => s_editionUrls;
        public IReadOnlyCollection<string> CharacterUrls => s_characterUrls;
        public IReadOnlyCollection<string> SpecialCharacterUrls => s_specialCharacterUrls;
        public string RawSourceRoot => s_rawSourceRoot;
        public IReadOnlyDictionary<string, string> ScriptMakerUrls => s_scriptMakerUrls;
        public IReadOnlyDictionary<string, string> ScriptAuthors => s_scriptAuthors;

        private const string s_rawSourceRoot = "https://raw.githubusercontent.com/bra1n/townsquare/develop/src/";

        private static readonly string[] s_editionUrls = new[]
        {
            $"{s_rawSourceRoot}editions.json",
        };

        private static readonly string[] s_characterUrls = new[]
        {
            $"{s_rawSourceRoot}roles.json",
        };

        private static readonly string[] s_specialCharacterUrls = new[]
        {
            $"{s_rawSourceRoot}roles.json",
            $"{s_rawSourceRoot}fabled.json",
        };

        private static readonly IReadOnlyDictionary<string, string> s_scriptMakerUrls =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Trouble Brewing"] = "https://script.bloodontheclocktower.com/?script=H4sIAAAAAAAACjWOQWrFMAxErxJm7RP8ZXfdddFdKUVJ9BMRWw6ynBA%252BvXuxQzfSDJLe6OsFmfHAT2InBCglxgOflusYeXgzPkUXBFD1NVsbrTx8kM6cskpNw7sWF6%252FO%252BA2YVn4iQPTg4rKQZ0PASWVlO3MiRUCU0cika047%252BYqAZzavys4xcjupOrM5bd2krBsCSqSr%252B5LjLF0ZHawb837v0dXzDrFFGn6sfuNmqx1hPMVauDFI1BGwZylZb%252Bx%252BtTqRRfb%252Fb0ey3LqkHd9%252FmZIW4S4BAAA%253D",
                ["Bad Moon Rising"] = "https://script.bloodontheclocktower.com/?script=H4sIAAAAAAAACjWQu27FMAiGXyVi9hOcsVu3Dt2qqiIxiVEMRAaf3tR3r2y1G%252Fovn4CXb%252BAMN3gTCoQEikJwg%252Bdmfa20PDR6Zz0gAfYo1oZVaHlCzSSm3GV5VA%252BOHgQ%252FCY6GmsWiUIMEjlxtDFtBWakJcoYErHoSXTNyoKx1TvRhbWOPIZo7X6NnvQVP%252B2q2k%252FvECatHowoJgrBi%252FoQEu9kQLtx4%252F8eYQoLaFYO3EWY9J0zMdCtc80zlHf8WznTn6pjvtmHQuNod3XlgBD2oCesoXf08x7u84IrVogzNIMGXydp7hddfzUrrdlkBAAA%253D",
                ["Sects & Violets"] = "https://script.bloodontheclocktower.com/?script=H4sIAAAAAAAACiVPO04FMQy8ytPUOcEr6ego6BBC3qxJzCbxk%252BPsIhB3R9ntPJrxfN5%252BISvu%252BKjshIBGlXHHq%252BlYCt%252BejA9pCQE0PKtNKvPthdrKVZuMentu3cWHM%252F4CYtG4VdrYENAbbRwzWT1hJc9cySUKNQSsxnQxn0UPtiRWEOB6tGhyEmoUC08r2qn5PJhqd%252BPeEfDIUrTrI59iMpc%252BNV8jpXI1oHR%252BH8yemWyyWxn%252Bg4CFbLl6Db%252B8D%252FGYERDZuOk%252BzgjxTHM%252F71L8kFm86Uo9iyBgl6RWdSZPpOb6PQdRS2ng%252FR8QBymlXgEAAA%253D%253D"
            };
        private static readonly IReadOnlyDictionary<string, string> s_scriptAuthors =
    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Trouble Brewing"] = "The Pandemonium Institute",
        ["Bad Moon Rising"] = "The Pandemonium Institute",
        ["Sects & Violets"] = "The Pandemonium Institute"
    };
    }
}
