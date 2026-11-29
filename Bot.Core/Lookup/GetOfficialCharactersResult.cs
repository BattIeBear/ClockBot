using System.Collections.Generic;
using System.Linq;

namespace Bot.Core.Lookup
{
    public class GetOfficialCharactersResult
    {
        public IReadOnlyCollection<GetOfficialCharactersItem> Items { get; }
        public IReadOnlyCollection<GetOfficialCharactersItem> SpecialItems { get; }
        public IReadOnlyCollection<ScriptData> Scripts { get; }

        public GetOfficialCharactersResult(IEnumerable<GetOfficialCharactersItem> items, IEnumerable<ScriptData> scripts, IEnumerable<GetOfficialCharactersItem>? specialItems = null)
        {
            Items = items.ToArray();
            SpecialItems = (specialItems ?? Enumerable.Empty<GetOfficialCharactersItem>()).ToArray();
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