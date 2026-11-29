using System.Collections.Generic;
using System.Linq;

namespace Bot.Core.Lookup
{
    public class GetOfficialCharactersResult
    {
        public IReadOnlyCollection<GetOfficialCharactersItem> Items { get; }
        public IReadOnlyCollection<ScriptData> Scripts { get; }

        public GetOfficialCharactersResult(IEnumerable<GetOfficialCharactersItem> items, IEnumerable<ScriptData> scripts)
        {
            Items = items.ToArray();
            Scripts = scripts.ToArray();
        }
    }

    public class GetOfficialCharactersItem
    {
        public CharacterData Character { get; }
        public IReadOnlyCollection<ScriptData> Scripts { get; }

        public GetOfficialCharactersItem(CharacterData character, IEnumerable<ScriptData> scripts)
        {
            Character = character;
            Scripts = scripts.ToArray();
        }
    }
}
