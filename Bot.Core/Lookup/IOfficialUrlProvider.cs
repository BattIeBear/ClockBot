using System.Collections.Generic;

namespace Bot.Core.Lookup
{
    public interface IOfficialUrlProvider
    {
        string RawSourceRoot { get; }
        IReadOnlyCollection<string> ScriptUrls { get; }
        IReadOnlyCollection<string> CharacterUrls { get; }
        IReadOnlyCollection<string> SpecialCharacterUrls { get; }
        IReadOnlyDictionary<string, string> ScriptMakerUrls { get; }
        IReadOnlyDictionary<string, string> ScriptAuthors { get; }
    }
}