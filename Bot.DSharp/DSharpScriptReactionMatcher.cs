using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Bot.DSharp
{
    public static class DSharpScriptReactionMatcher
    {
        private static readonly Regex m_troubleBrewingRegex = new(@"\b(?:trouble\s+brewing|tb)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex m_badMoonRisingRegex = new(@"\b(?:bad\s+moon\s+rising|bmr)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex m_sectsAndVioletsRegex = new(@"\b(?:sects\s+and\s+violets|sex\s+and\s+violence)\b|(?<!\w)s&v(?!\w)", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static IReadOnlyCollection<string> GetMatchingEmojiNames(string content)
        {
            List<string> emojiNames = new();

            if (m_troubleBrewingRegex.IsMatch(content))
            {
                emojiNames.Add("TroubleBrewing");
            }

            if (m_badMoonRisingRegex.IsMatch(content))
            {
                emojiNames.Add("BadMoonRising");
            }

            if (m_sectsAndVioletsRegex.IsMatch(content))
            {
                emojiNames.Add("SectsAndViolets");
            }

            return emojiNames;
        }
    }
}