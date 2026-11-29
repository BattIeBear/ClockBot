using Bot.Api;
using Bot.Api.Database;
using Bot.Core.Interaction;
using Bot.Core.Lookup;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Bot.Base;
using Test.Bot.Core.Interaction;
using Xunit;

namespace Test.Bot.Core.Lookup
{
    public class TestLookupService : TestBase
    {
        private readonly Mock<IBotInteractionContext> m_mockInteractionContext = new(MockBehavior.Strict);
        private readonly Mock<IGuildInteractionErrorHandler> m_mockGuildErrorHandler = new(MockBehavior.Strict);
        private readonly Mock<ICharacterLookup> m_mockCharacterLookup = new(MockBehavior.Strict);
        private readonly Mock<ICharacterStorage> m_mockCharacterStorage = new(MockBehavior.Strict);
        private readonly Mock<IGuild> m_mockInteractionGuild = new(MockBehavior.Strict);
        private readonly Mock<IMember> m_mockInteractionAuthor = new(MockBehavior.Strict);
        private readonly Mock<IChannel> m_mockInteractionChannel = new(MockBehavior.Strict);
        private readonly Mock<ILookupRoleDatabase> m_mockLookupDb = new(MockBehavior.Strict);
        private readonly Mock<IProcessLogger> m_mockProcessLogger = new(MockBehavior.Strict);
        private readonly Mock<ILookupEmbedBuilder> m_mockLookupEmbedBuilder = new(MockBehavior.Strict);
        private readonly Mock<IOfficialCharacterCache> m_mockOfficialCache = new(MockBehavior.Strict);
        private readonly Mock<IOfficialUrlProvider> m_mockUrlProvider = new(MockBehavior.Strict);

        private readonly List<ILookupRoleRecord> m_mockDbScripts = new();
        private readonly Dictionary<string, string> m_mockOfficialScriptUrls = new();
        private readonly Dictionary<string, string> m_mockOfficialScriptAuthors = new();

        private ulong m_mockGuildId = 123ul;
        private string m_mockInteractionChannelName = "channel name";

        private const string ValidScriptUrl = "https://script.bloodontheclocktower.com/?script=abc123";

        public TestLookupService()
        {
            RegisterMock(m_mockLookupDb);
            RegisterMock(m_mockGuildErrorHandler);
            RegisterMock(m_mockCharacterLookup);
            RegisterMock(m_mockCharacterStorage);
            RegisterMock(m_mockLookupEmbedBuilder);
            RegisterMock(m_mockOfficialCache);
            RegisterMock(m_mockUrlProvider);

            m_mockLookupDb
                .Setup(ld => ld.AddScriptAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            m_mockLookupDb
                .Setup(ld => ld.RemoveScriptAsync(It.IsAny<ulong>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            m_mockLookupDb
                .Setup(ld => ld.GetScriptsAsync(It.IsAny<ulong>()))
                .ReturnsAsync(m_mockDbScripts);

            m_mockCharacterLookup
                .Setup(cl => cl.LookupCharacterAsync(It.IsAny<ulong>(), It.IsAny<string>()))
                .ReturnsAsync(new LookupCharacterResult(Enumerable.Empty<LookupCharacterItem>()));

            m_mockUrlProvider
                .SetupGet(up => up.ScriptMakerUrls)
                .Returns(m_mockOfficialScriptUrls);

            m_mockUrlProvider
                .SetupGet(up => up.ScriptAuthors)
                .Returns(m_mockOfficialScriptAuthors);

            m_mockOfficialCache
                .Setup(oc => oc.GetOfficialCharactersAsync())
                .ReturnsAsync(new GetOfficialCharactersResult(
                    Enumerable.Empty<GetOfficialCharactersItem>(),
                    Enumerable.Empty<ScriptData>()));

            m_mockCharacterStorage
                .Setup(cs => cs.InvalidateCharacterNamesCache(It.IsAny<ulong>()));

            m_mockProcessLogger
                .Setup(pl => pl.LogException(It.IsAny<Exception>(), It.IsAny<string>()));

            m_mockInteractionGuild.SetupGet(g => g.Id).Returns(m_mockGuildId);

            m_mockInteractionContext.SetupGet(ic => ic.Guild).Returns(m_mockInteractionGuild.Object);
            m_mockInteractionContext.SetupGet(ic => ic.Member).Returns(m_mockInteractionAuthor.Object);
            m_mockInteractionContext.SetupGet(ic => ic.Channel).Returns(m_mockInteractionChannel.Object);

            m_mockInteractionChannel.SetupGet(c => c.Name).Returns(m_mockInteractionChannelName);
        }

        private static ILookupRoleRecord CreateScript(string name, string author, string url)
        {
            var mock = new Mock<ILookupRoleRecord>(MockBehavior.Strict);

            mock.SetupGet(x => x.Name).Returns(name);
            mock.SetupGet(x => x.Author).Returns(author);
            mock.SetupGet(x => x.Url).Returns(url);

            return mock.Object;
        }

        #region Interaction testing

        [Fact]
        public void LookupRequested_WrapsInteraction()
        {
            string lookupStr = "test lookup";

            TestInteractionWrapperHelper.TestGuildInteractionRequested(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.LookupAsync(m_mockInteractionContext.Object, lookupStr);
                },
                (s, ic) =>
                {
                    Assert.Contains(lookupStr, s);
                    Assert.Equal(m_mockInteractionContext.Object, ic);
                });
        }

        [Fact]
        public void AddScriptRequested_WrapsInteraction()
        {
            string name = "Test Script";

            TestInteractionWrapperHelper.TestGuildInteractionRequested(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.AddScriptAsync(m_mockInteractionContext.Object, name, "Test Author", ValidScriptUrl);
                },
                (s, ic) =>
                {
                    Assert.Contains("adding", s, StringComparison.InvariantCultureIgnoreCase);
                    Assert.Contains(name, s);
                    Assert.Equal(m_mockInteractionContext.Object, ic);
                });
        }

        [Fact]
        public void RemoveScriptRequested_WrapsInteraction()
        {
            string name = "Test Script";

            TestInteractionWrapperHelper.TestGuildInteractionRequested(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.RemoveScriptAsync(m_mockInteractionContext.Object, name);
                },
                (s, ic) =>
                {
                    Assert.Contains("removing", s, StringComparison.InvariantCultureIgnoreCase);
                    Assert.Contains(name, s);
                    Assert.Equal(m_mockInteractionContext.Object, ic);
                });
        }

        [Fact]
        public void ListScriptsRequested_WrapsInteraction()
        {
            TestInteractionWrapperHelper.TestGuildInteractionRequested(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ListScriptsAsync(m_mockInteractionContext.Object);
                },
                (s, ic) =>
                {
                    Assert.Contains("scripts", s, StringComparison.InvariantCultureIgnoreCase);
                    Assert.Equal(m_mockInteractionContext.Object, ic);
                });
        }

        [Fact]
        public void ShowScriptRequested_WrapsInteraction()
        {
            string name = "Test Script";

            TestInteractionWrapperHelper.TestGuildInteractionRequested(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ShowScriptAsync(m_mockInteractionContext.Object, name);
                },
                (s, ic) =>
                {
                    Assert.Contains(name, s);
                    Assert.Equal(m_mockInteractionContext.Object, ic);
                });
        }

        #endregion

        #region Script registration

        [Fact]
        public void AddScript_AddsScriptToDatabase()
        {
            const string name = "Test Script";
            const string author = "Test Author";

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.AddScriptAsync(m_mockInteractionContext.Object, name, author, ValidScriptUrl);
                },
                (_, ir) =>
                {
                    Assert.Contains(name, ir.Message);
                    Assert.Contains(author, ir.Message);
                    Assert.Contains("added", ir.Message);
                    Assert.False(ir.IncludeComponents);

                    m_mockLookupDb.Verify(ld =>
                        ld.AddScriptAsync(
                            It.Is<ulong>(id => id == m_mockGuildId),
                            It.Is<string>(n => n == name),
                            It.Is<string>(a => a == author),
                            It.Is<string>(url => url == ValidScriptUrl)),
                        Times.Once);
                });
        }

        [Fact]
        public void AddScript_TrimsRegistrationValues()
        {
            const string name = " Test Script ";
            const string author = " Test Author ";
            const string expectedName = "Test Script";
            const string expectedAuthor = "Test Author";
            const string url = " " + ValidScriptUrl + " ";

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.AddScriptAsync(m_mockInteractionContext.Object, name, author, url);
                },
                (_, ir) =>
                {
                    Assert.Contains(expectedName, ir.Message);
                    Assert.Contains(expectedAuthor, ir.Message);

                    m_mockLookupDb.Verify(ld =>
                        ld.AddScriptAsync(
                            m_mockGuildId,
                            expectedName,
                            expectedAuthor,
                            ValidScriptUrl),
                        Times.Once);
                });
        }

        [Fact]
        public void AddScript_RejectsInvalidUrl()
        {
            const string name = "Test Script";
            const string author = "Test Author";
            const string invalidUrl = "https://example.com/script.json";

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.AddScriptAsync(m_mockInteractionContext.Object, name, author, invalidUrl);
                },
                (_, ir) =>
                {
                    Assert.Contains("valid Blood on the Clocktower Script Maker link", ir.Message);
                    m_mockLookupDb.Verify(
                        ld => ld.AddScriptAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
                        Times.Never);
                });
        }

        [Fact]
        public void AddScript_RejectsOfficialScriptName()
        {
            m_mockOfficialScriptUrls.Add("Trouble Brewing", ValidScriptUrl);

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.AddScriptAsync(m_mockInteractionContext.Object, "trouble brewing", "Test Author", ValidScriptUrl);
                },
                (_, ir) =>
                {
                    Assert.Contains("official script", ir.Message, StringComparison.InvariantCultureIgnoreCase);
                    m_mockLookupDb.Verify(
                        ld => ld.AddScriptAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
                        Times.Never);
                });
        }

        [Fact]
        public void AddScript_RejectsDuplicateName()
        {
            const string name = "Test Script";
            m_mockDbScripts.Add(CreateScript(name, "Existing Author", ValidScriptUrl));

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.AddScriptAsync(m_mockInteractionContext.Object, name, "New Author", ValidScriptUrl);
                },
                (_, ir) =>
                {
                    Assert.Contains("already registered", ir.Message);
                    m_mockLookupDb.Verify(
                        ld => ld.AddScriptAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
                        Times.Never);
                });
        }

        [Fact]
        public void RemoveScript_RemovesScriptFromDatabase()
        {
            const string name = "Test Script";
            m_mockDbScripts.Add(CreateScript(name, "Test Author", ValidScriptUrl));

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.RemoveScriptAsync(m_mockInteractionContext.Object, name);
                },
                (_, ir) =>
                {
                    Assert.Contains(name, ir.Message);
                    Assert.Contains("removed", ir.Message);
                    Assert.False(ir.IncludeComponents);

                    m_mockLookupDb.Verify(ld =>
                        ld.RemoveScriptAsync(
                            It.Is<ulong>(id => id == m_mockGuildId),
                            It.Is<string>(n => n == name)),
                        Times.Once);
                });
        }

        [Fact]
        public void RemoveScript_FindsNameIgnoringCase()
        {
            const string registeredName = "Test Script";
            m_mockDbScripts.Add(CreateScript(registeredName, "Test Author", ValidScriptUrl));

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.RemoveScriptAsync(m_mockInteractionContext.Object, "test script");
                },
                (_, ir) =>
                {
                    Assert.Contains(registeredName, ir.Message);
                    Assert.Contains("removed", ir.Message);

                    m_mockLookupDb.Verify(ld =>
                        ld.RemoveScriptAsync(m_mockGuildId, "test script"),
                        Times.Once);
                });
        }

        [Fact]
        public void RemoveScript_ReturnsMessageWhenScriptDoesNotExist()
        {
            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.RemoveScriptAsync(m_mockInteractionContext.Object, "Missing Script");
                },
                (_, ir) =>
                {
                    Assert.Contains("No custom script", ir.Message);
                    Assert.Contains("Missing Script", ir.Message);

                    m_mockLookupDb.Verify(
                        ld => ld.RemoveScriptAsync(It.IsAny<ulong>(), It.IsAny<string>()),
                        Times.Never);
                });
        }

        [Fact]
        public void ListScripts_ReturnsNoScriptsWhenNoneAreAvailable()
        {
            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ListScriptsAsync(m_mockInteractionContext.Object);
                },
                (_, ir) =>
                {
                    Assert.Contains("No scripts are available", ir.Message);
                    Assert.False(ir.IncludeComponents);
                });
        }

        [Fact]
        public void ListScripts_ReturnsCustomScripts()
        {
            const string script1 = "Script One";
            const string script2 = "Script Two";

            m_mockDbScripts.Add(CreateScript(script1, "Author One", ValidScriptUrl));
            m_mockDbScripts.Add(CreateScript(script2, "Author Two", ValidScriptUrl));

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ListScriptsAsync(m_mockInteractionContext.Object);
                },
                (_, ir) =>
                {
                    Assert.Contains(script1, ir.Message);
                    Assert.Contains("Author One", ir.Message);
                    Assert.Contains(script2, ir.Message);
                    Assert.Contains("Author Two", ir.Message);
                    Assert.Contains("ansi", ir.Message);
                    Assert.False(ir.IncludeComponents);
                });
        }

        [Fact]
        public void ListScripts_ReturnsOfficialScriptsWithAuthors()
        {
            m_mockOfficialScriptUrls.Add("Trouble Brewing", "https://script.bloodontheclocktower.com/?script=trouble");
            m_mockOfficialScriptUrls.Add("Bad Moon Rising", "https://script.bloodontheclocktower.com/?script=badmoon");
            m_mockOfficialScriptUrls.Add("Sects & Violets", "https://script.bloodontheclocktower.com/?script=sects");

            m_mockOfficialScriptAuthors.Add("Trouble Brewing", "The Pandemonium Institute");
            m_mockOfficialScriptAuthors.Add("Bad Moon Rising", "The Pandemonium Institute");
            m_mockOfficialScriptAuthors.Add("Sects & Violets", "The Pandemonium Institute");

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ListScriptsAsync(m_mockInteractionContext.Object);
                },
                (_, ir) =>
                {
                    Assert.Contains("Trouble Brewing", ir.Message);
                    Assert.Contains("Bad Moon Rising", ir.Message);
                    Assert.Contains("Sects & Violets", ir.Message);

                    Assert.Equal(3, ir.Message.Split("The Pandemonium Institute").Length - 1);
                    Assert.False(ir.IncludeComponents);
                });
        }

        [Fact]
        public void ShowScript_ReturnsCustomScriptDetails()
        {
            const string name = "Test Script";
            const string author = "Test Author";

            m_mockDbScripts.Add(CreateScript(name, author, ValidScriptUrl));

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ShowScriptAsync(m_mockInteractionContext.Object, name);
                },
                (_, ir) =>
                {
                    Assert.Contains(name, ir.Message);
                    Assert.Contains(author, ir.Message);
                    Assert.Contains(ValidScriptUrl, ir.Message);
                    Assert.Contains("Open Script Maker", ir.Message);
                    Assert.False(ir.IncludeComponents);
                });
        }

        [Fact]
        public void ShowScript_FindsCustomScriptIgnoringCase()
        {
            const string name = "Test Script";
            m_mockDbScripts.Add(CreateScript(name, "Test Author", ValidScriptUrl));

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ShowScriptAsync(m_mockInteractionContext.Object, "test script");
                },
                (_, ir) =>
                {
                    Assert.Contains(name, ir.Message);
                    Assert.Contains("Test Author", ir.Message);
                    Assert.Contains(ValidScriptUrl, ir.Message);
                });
        }

        [Fact]
        public void ShowScript_ReturnsMessageWhenScriptDoesNotExist()
        {
            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ShowScriptAsync(m_mockInteractionContext.Object, "Missing Script");
                },
                (_, ir) =>
                {
                    Assert.Contains("No script named", ir.Message);
                    Assert.Contains("Missing Script", ir.Message);
                });
        }

        [Fact]
        public void ShowScript_ReturnsOfficialScriptDetails()
        {
            const string name = "Trouble Brewing";
            const string author = "The Pandemonium Institute";
            const string url = "https://script.bloodontheclocktower.com/?script=trouble";

            m_mockOfficialScriptUrls.Add(name, url);
            m_mockOfficialScriptAuthors.Add(name, author);

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.ShowScriptAsync(m_mockInteractionContext.Object, name);
                },
                (_, ir) =>
                {
                    Assert.Contains(name, ir.Message);
                    Assert.Contains(author, ir.Message);
                    Assert.Contains(url, ir.Message);
                    Assert.Contains("Open Script Maker", ir.Message);
                    Assert.False(ir.IncludeComponents);
                });
        }

        [Fact]
        public void OfficialUrlProvider_ContainsAllOfficialScriptsAndAuthors()
        {
            var provider = new OfficialUrlProvider();

            Assert.Equal(3, provider.ScriptMakerUrls.Count);
            Assert.Equal(3, provider.ScriptAuthors.Count);

            Assert.Equal(
                provider.ScriptMakerUrls.Keys.OrderBy(x => x),
                provider.ScriptAuthors.Keys.OrderBy(x => x));

            Assert.All(provider.ScriptAuthors.Values, author =>
            {
                Assert.Equal("The Pandemonium Institute", author);
            });

            Assert.All(provider.ScriptMakerUrls.Values, url =>
            {
                Assert.True(Uri.TryCreate(url, UriKind.Absolute, out var uri));
                Assert.Equal("https", uri!.Scheme);
                Assert.Equal("script.bloodontheclocktower.com", uri.Host);
                Assert.StartsWith("?script=", uri.Query);
            });
        }

        #endregion

        #region Character lookup

        [Fact]
        public void LookupNoCharacters_MessageAboutNoneFound()
        {
            string lookupStr = "lookup str";

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.LookupAsync(m_mockInteractionContext.Object, lookupStr);
                },
                (_, ir) =>
                {
                    Assert.Contains("no ", ir.Message, StringComparison.InvariantCultureIgnoreCase);
                    Assert.Contains("found", ir.Message, StringComparison.InvariantCultureIgnoreCase);
                    Assert.Contains(lookupStr, ir.Message);
                    Assert.Empty(ir.Embeds);
                });
        }

        [Fact]
        public void LookupMultipleCharacters_AddsEmbedsToResult()
        {
            string lookupStr = "lookup str";

            var testItem1 = new LookupCharacterItem(
                new CharacterData("char1id", "char1", "abil1", CharacterTeam.Fabled, isOfficial: true),
                Enumerable.Empty<ScriptData>());

            var testItem2 = new LookupCharacterItem(
                new CharacterData("char2id", "char2", "abil2", CharacterTeam.Townsfolk, isOfficial: false),
                Enumerable.Empty<ScriptData>());

            var expectedMessageCharacters = new[] { testItem1, testItem2 };

            m_mockCharacterLookup
                .Setup(cl => cl.LookupCharacterAsync(
                    It.Is<ulong>(id => id == m_mockGuildId),
                    It.Is<string>(s => s == lookupStr)))
                .ReturnsAsync(new LookupCharacterResult(expectedMessageCharacters));

            List<LookupCharacterItem> actualMessageCharacters = new();

            IEmbed[] expectedEmbedObjects =
            {
                new Mock<IEmbed>(MockBehavior.Strict).Object,
                new Mock<IEmbed>(MockBehavior.Strict).Object
            };

            m_mockLookupEmbedBuilder
                .Setup(leb => leb.BuildLookupEmbed(It.Is<LookupCharacterItem>(item => item == testItem1)))
                .Callback<LookupCharacterItem>(actualMessageCharacters.Add)
                .Returns(expectedEmbedObjects[0]);

            m_mockLookupEmbedBuilder
                .Setup(leb => leb.BuildLookupEmbed(It.Is<LookupCharacterItem>(item => item == testItem2)))
                .Callback<LookupCharacterItem>(actualMessageCharacters.Add)
                .Returns(expectedEmbedObjects[1]);

            TestInteractionWrapperHelper.TestGuildInteractionMethod(GetServiceProvider(),
                sp =>
                {
                    BotLookupService bls = new(sp);
                    return bls.LookupAsync(m_mockInteractionContext.Object, lookupStr);
                },
                (_, ir) =>
                {
                    Assert.Contains("found", ir.Message, StringComparison.InvariantCultureIgnoreCase);
                    Assert.Contains(expectedMessageCharacters.Length.ToString(), ir.Message);
                    Assert.Contains(lookupStr, ir.Message);
                    Assert.Equal(expectedEmbedObjects, ir.Embeds);
                    Assert.Equal(expectedMessageCharacters, actualMessageCharacters);
                });
        }

        #endregion
    }
}
