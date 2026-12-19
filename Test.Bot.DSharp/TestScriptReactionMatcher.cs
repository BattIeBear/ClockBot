using Bot.DSharp;
using Xunit;

namespace Test.Bot.DSharp
{
    public class TestScriptReactionMatcher
    {
        [Theory]
        [InlineData("Trouble Brewing", "TroubleBrewing")]
        [InlineData("tb", "TroubleBrewing")]
        [InlineData("TB", "TroubleBrewing")]
        [InlineData("Bad Moon Rising", "BadMoonRising")]
        [InlineData("bmr", "BadMoonRising")]
        [InlineData("Sects and Violets", "SectsAndViolets")]
        [InlineData("Sex and Violence", "SectsAndViolets")]
        [InlineData("s&v", "SectsAndViolets")]
        public void GetMatchingEmojiNames_MatchesScriptNames(string content, string expectedEmoji)
        {
            var result = DSharpScriptReactionMatcher.GetMatchingEmojiNames(content);

            Assert.Equal(new[] { expectedEmoji }, result);
        }

        [Fact]
        public void GetMatchingEmojiNames_MatchesMultipleScripts()
        {
            var result = DSharpScriptReactionMatcher.GetMatchingEmojiNames("TB and BMR, followed by S&V.");

            Assert.Equal(new[] { "TroubleBrewing", "BadMoonRising", "SectsAndViolets" }, result);
        }

        [Fact]
        public void GetMatchingEmojiNames_DoesNotMatchAbbreviationsInsideOtherWords()
        {
            var result = DSharpScriptReactionMatcher.GetMatchingEmojiNames("tbh, bmrish, and stb.");

            Assert.Empty(result);
        }

        [Fact]
        public void GetMatchingEmojiNames_DoesNotRequireContextWords()
        {
            var result = DSharpScriptReactionMatcher.GetMatchingEmojiNames("tb");

            Assert.Equal(new[] { "TroubleBrewing" }, result);
        }
    }
}