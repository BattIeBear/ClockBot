using Bot.Core.Lookup;
using Moq;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Bot.Base;
using Xunit;

namespace Test.Bot.Core.Lookup
{
    public class TestCharacterStorage : TestBase
    {
        private readonly Mock<IOfficialCharacterCache> m_mockOfficialCache = new(MockBehavior.Strict);

        public TestCharacterStorage()
        {
            RegisterMock(m_mockOfficialCache);

            m_mockOfficialCache
                .Setup(oc => oc.GetOfficialCharactersAsync())
                .ReturnsAsync(new GetOfficialCharactersResult(
                    Enumerable.Empty<GetOfficialCharactersItem>(),
                    Enumerable.Empty<ScriptData>()));

            m_mockOfficialCache.Setup(oc => oc.InvalidateCache());
        }

        [Fact]
        public void CharacterStorage_GetOfficialCharacters_ReturnsCharacterWithScript()
        {
            var expectedScript = new ScriptData("test script", isOfficial: true);
            var expectedChar = new CharacterData("testid", "test char", "test ability", CharacterTeam.Minion, isOfficial: true);

            m_mockOfficialCache
                .Setup(oc => oc.GetOfficialCharactersAsync())
                .ReturnsAsync(new GetOfficialCharactersResult(
                    new[] { new GetOfficialCharactersItem(expectedChar, new[] { expectedScript }) },
                    new[] { expectedScript }));

            var cs = new CharacterStorage(GetServiceProvider());

            var actualResult = AssertCompletedTask(() => cs.GetCharactersAsync(0ul));

            Assert.Collection(actualResult.Items,
                i =>
                {
                    Assert.Equal(expectedChar, i.Character);
                    Assert.Collection(i.Scripts,
                        s => Assert.Equal(expectedScript, s));
                });
        }

        [Fact]
        public void CharacterStorage_RefreshCharacters_InvalidatesOfficialCache()
        {
            ulong testGuildId = 123ul;

            var cs = new CharacterStorage(GetServiceProvider());

            m_mockOfficialCache.Verify(oc => oc.InvalidateCache(), Times.Never);

            AssertCompletedTask(() => cs.RefreshCharactersAsync(testGuildId));

            m_mockOfficialCache.Verify(oc => oc.InvalidateCache(), Times.Once);
            m_mockOfficialCache.VerifyNoOtherCalls();
        }

        [Fact]
        public void CharacterStorage_GetCharacterNames_CachesAndInvalidatesNames()
        {
            ulong testGuildId = 123ul;

            var firstCharacter = new CharacterData("id1", "First Character", "ability", CharacterTeam.Townsfolk, isOfficial: true);
            var secondCharacter = new CharacterData("id2", "Second Character", "ability", CharacterTeam.Townsfolk, isOfficial: true);

            m_mockOfficialCache
                .SetupSequence(oc => oc.GetOfficialCharactersAsync())
                .ReturnsAsync(new GetOfficialCharactersResult(
                    new[] { new GetOfficialCharactersItem(firstCharacter, Enumerable.Empty<ScriptData>()) },
                    Enumerable.Empty<ScriptData>()))
                .ReturnsAsync(new GetOfficialCharactersResult(
                    new[] { new GetOfficialCharactersItem(secondCharacter, Enumerable.Empty<ScriptData>()) },
                    Enumerable.Empty<ScriptData>()));

            var cs = new CharacterStorage(GetServiceProvider());

            var firstResult = AssertCompletedTask(() => cs.GetCharacterNamesAsync(testGuildId));
            var cachedResult = AssertCompletedTask(() => cs.GetCharacterNamesAsync(testGuildId));

            Assert.Equal(new[] { "First Character" }, firstResult);
            Assert.Equal(firstResult, cachedResult);

            m_mockOfficialCache.Verify(oc => oc.GetOfficialCharactersAsync(), Times.Once);

            cs.InvalidateCharacterNamesCache(testGuildId);

            var refreshedResult = AssertCompletedTask(() => cs.GetCharacterNamesAsync(testGuildId));

            Assert.Equal(new[] { "Second Character" }, refreshedResult);
            m_mockOfficialCache.Verify(oc => oc.GetOfficialCharactersAsync(), Times.Exactly(2));
        }

        [Fact]
        public void CharacterStorage_GetCharacterNames_DeduplicatesNamesIgnoringCase()
        {
            ulong testGuildId = 123ul;

            var firstCharacter = new CharacterData("id1", "The Raven", "ability 1", CharacterTeam.Townsfolk, isOfficial: true);
            var secondCharacter = new CharacterData("id2", "the raven", "ability 2", CharacterTeam.Demon, isOfficial: true);

            m_mockOfficialCache
                .Setup(oc => oc.GetOfficialCharactersAsync())
                .ReturnsAsync(new GetOfficialCharactersResult(
                    new[]
                    {
                        new GetOfficialCharactersItem(firstCharacter, Enumerable.Empty<ScriptData>()),
                        new GetOfficialCharactersItem(secondCharacter, Enumerable.Empty<ScriptData>())
                    },
                    Enumerable.Empty<ScriptData>()));

            var cs = new CharacterStorage(GetServiceProvider());

            var result = AssertCompletedTask(() => cs.GetCharacterNamesAsync(testGuildId));

            Assert.Equal(new[] { "The Raven" }, result);
        }

        [Fact]
        public async Task CharacterStorage_GetCharacterNames_FailedOldRequestDoesNotRemoveNewCacheEntry()
        {
            ulong testGuildId = 123ul;

            var oldRequest = new TaskCompletionSource<GetOfficialCharactersResult>(TaskCreationOptions.RunContinuationsAsynchronously);
            var newCharacter = new CharacterData("id2", "New Character", "ability", CharacterTeam.Townsfolk, isOfficial: true);

            var newResult = new GetOfficialCharactersResult(
                new[] { new GetOfficialCharactersItem(newCharacter, Enumerable.Empty<ScriptData>()) },
                Enumerable.Empty<ScriptData>());

            m_mockOfficialCache
                .SetupSequence(oc => oc.GetOfficialCharactersAsync())
                .Returns(oldRequest.Task)
                .ReturnsAsync(newResult);

            var cs = new CharacterStorage(GetServiceProvider());

            var oldRequestTask = cs.GetCharacterNamesAsync(testGuildId);

            cs.InvalidateCharacterNamesCache(testGuildId);

            var newRequestResult = await cs.GetCharacterNamesAsync(testGuildId);

            Assert.Equal(new[] { "New Character" }, newRequestResult);

            oldRequest.SetException(new InvalidOperationException("Simulated failure"));

            await Assert.ThrowsAsync<InvalidOperationException>(() => oldRequestTask);

            var cachedResult = await cs.GetCharacterNamesAsync(testGuildId);

            Assert.Equal(new[] { "New Character" }, cachedResult);
            m_mockOfficialCache.Verify(oc => oc.GetOfficialCharactersAsync(), Times.Exactly(2));
        }
    }
}