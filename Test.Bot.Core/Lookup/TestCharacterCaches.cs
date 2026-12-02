using Bot.Api;
using Bot.Core.Lookup;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using Test.Bot.Base;
using Xunit;

namespace Test.Bot.Core.Lookup
{
    public class TestCharacterCaches : TestBase
    {
        private readonly Mock<IStringDownloader> m_mockDownloader = new(MockBehavior.Strict);
        private readonly Mock<IOfficialUrlProvider> m_mockOfficialUrlProvider = new(MockBehavior.Strict);
        private readonly Mock<IOfficialScriptParser> m_mockOfficialParser = new(MockBehavior.Strict);
        private readonly Mock<IDateTime> m_mockDateTime = new(MockBehavior.Strict);

        private DateTime m_currentTime = new DateTime(2022, 3, 28, 4, 5, 6);

        public TestCharacterCaches()
        {
            RegisterMock(m_mockDownloader);
            RegisterMock(m_mockOfficialUrlProvider);
            RegisterMock(m_mockOfficialParser);
            RegisterMock(m_mockDateTime);

            m_mockDownloader
                .Setup(d => d.DownloadStringAsync(It.IsAny<string>()))
                .ReturnsAsync(() => new DownloadResult(null));

            m_mockOfficialParser
            .Setup(p => p.ParseOfficialData(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<IEnumerable<string>>()))
                .Returns(new GetOfficialCharactersResult(
                    Enumerable.Empty<GetOfficialCharactersItem>(),
                    Enumerable.Empty<ScriptData>()));

            m_mockOfficialUrlProvider.SetupGet(p => p.ScriptUrls).Returns(Array.Empty<string>());
            m_mockOfficialUrlProvider.SetupGet(p => p.CharacterUrls).Returns(Array.Empty<string>());
            m_mockOfficialUrlProvider.SetupGet(p => p.SpecialCharacterUrls).Returns(Array.Empty<string>());

            m_mockDateTime.SetupGet(dt => dt.Now).Returns(() => m_currentTime);
        }

        [Fact]
        public void OfficialCache_ProvidedMultipleEditionsAndScripts_DownloadsAll()
        {
            string s1 = "script1";
            string s2 = "script2";
            string c1 = "char1";
            string c2 = "char2";

            m_mockOfficialUrlProvider.SetupGet(p => p.ScriptUrls).Returns(new[] { s1, s2 });
            m_mockOfficialUrlProvider.SetupGet(p => p.CharacterUrls).Returns(new[] { c1, c2 });

            var oc = new OfficialCharacterCache(GetServiceProvider());

            AssertCompletedTask(() => oc.GetOfficialCharactersAsync());

            m_mockDownloader.Verify(d => d.DownloadStringAsync(It.Is<string>(s => s == s1)), Times.Once);
            m_mockDownloader.Verify(d => d.DownloadStringAsync(It.Is<string>(s => s == s2)), Times.Once);
            m_mockDownloader.Verify(d => d.DownloadStringAsync(It.Is<string>(s => s == c1)), Times.Once);
            m_mockDownloader.Verify(d => d.DownloadStringAsync(It.Is<string>(s => s == c2)), Times.Once);
        }

        [Fact]
        public void OfficialCache_PassesEverythingToParser_ReturnsResult()
        {
            string s1 = "script1";
            string s2 = "script2";
            string c1 = "char1";
            string c2 = "char2";

            m_mockOfficialUrlProvider.SetupGet(p => p.ScriptUrls).Returns(new[] { s1, s2 });
            m_mockOfficialUrlProvider.SetupGet(p => p.CharacterUrls).Returns(new[] { c1, c2 });

            string sj1 = "scriptJson1";
            string sj2 = "scriptJson2";
            string cj1 = "charJson1";
            string cj2 = "charJson2";

            SetupDownload(s1, sj1);
            SetupDownload(s2, sj2);
            SetupDownload(c1, cj1);
            SetupDownload(c2, cj2);

            var expectedResult = new GetOfficialCharactersResult(
                Enumerable.Empty<GetOfficialCharactersItem>(),
                Enumerable.Empty<ScriptData>());

            m_mockOfficialParser
                .Setup(p => p.ParseOfficialData(
                    It.Is<IEnumerable<string>>(s => s.SequenceEqual(new[] { sj1, sj2 })),
                    It.Is<IEnumerable<string>>(c => c.SequenceEqual(new[] { cj1, cj2 })),
                    It.Is<IEnumerable<string>>(s => !s.Any())))
                .Returns(expectedResult);

            var oc = new OfficialCharacterCache(GetServiceProvider());
            var result = AssertCompletedTask(() => oc.GetOfficialCharactersAsync());

            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void OfficialCache_CallTwice_CachesResult()
        {
            var expectedResult = new GetOfficialCharactersResult(
                Enumerable.Empty<GetOfficialCharactersItem>(),
                Enumerable.Empty<ScriptData>());

            m_mockOfficialParser
                .Setup(p => p.ParseOfficialData(
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<IEnumerable<string>>()))
                .Returns(expectedResult);

            m_mockOfficialUrlProvider.SetupGet(p => p.ScriptUrls).Returns(new[] { "script" });
            m_mockOfficialUrlProvider.SetupGet(p => p.CharacterUrls).Returns(new[] { "char" });

            var oc = new OfficialCharacterCache(GetServiceProvider());

            var result1 = AssertCompletedTask(() => oc.GetOfficialCharactersAsync());
            var result2 = AssertCompletedTask(() => oc.GetOfficialCharactersAsync());

            Assert.Equal(expectedResult, result1);
            Assert.Equal(expectedResult, result2);

            m_mockOfficialParser.Verify(p => p.ParseOfficialData(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>()), Times.Once);

            m_mockDownloader.Verify(d => d.DownloadStringAsync(It.IsAny<string>()), Times.Exactly(2));
        }

        [Fact]
        public void OfficialCache_CallOverTime_Refetches()
        {
            var expectedResult1 = new GetOfficialCharactersResult(
                Enumerable.Empty<GetOfficialCharactersItem>(),
                Enumerable.Empty<ScriptData>());

            var expectedResult2 = new GetOfficialCharactersResult(
                Enumerable.Empty<GetOfficialCharactersItem>(),
                Enumerable.Empty<ScriptData>());

            m_mockOfficialParser
                .SetupSequence(p => p.ParseOfficialData(
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<IEnumerable<string>>()))
                .Returns(expectedResult1)
                .Returns(expectedResult2);

            m_mockOfficialUrlProvider.SetupGet(p => p.ScriptUrls).Returns(new[] { "script" });
            m_mockOfficialUrlProvider.SetupGet(p => p.CharacterUrls).Returns(new[] { "char" });

            var oc = new OfficialCharacterCache(GetServiceProvider());

            var result1 = AssertCompletedTask(() => oc.GetOfficialCharactersAsync());

            AdvanceTime(TimeSpan.FromHours(25));

            var result2 = AssertCompletedTask(() => oc.GetOfficialCharactersAsync());

            m_mockOfficialParser.Verify(p => p.ParseOfficialData(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>()),
                Times.Exactly(2));

            m_mockDownloader.Verify(d => d.DownloadStringAsync(It.IsAny<string>()), Times.Exactly(4));

            Assert.Equal(expectedResult1, result1);
            Assert.Equal(expectedResult2, result2);
        }

        [Fact]
        public void OfficialCache_CallTwiceWithInvalidate_FetchesTwice()
        {
            var expectedResult1 = new GetOfficialCharactersResult(
                Enumerable.Empty<GetOfficialCharactersItem>(),
                Enumerable.Empty<ScriptData>());

            var expectedResult2 = new GetOfficialCharactersResult(
                Enumerable.Empty<GetOfficialCharactersItem>(),
                Enumerable.Empty<ScriptData>());

            m_mockOfficialParser
                .SetupSequence(p => p.ParseOfficialData(
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<IEnumerable<string>>()))
                .Returns(expectedResult1)
                .Returns(expectedResult2);

            m_mockOfficialUrlProvider.SetupGet(p => p.ScriptUrls).Returns(new[] { "script" });
            m_mockOfficialUrlProvider.SetupGet(p => p.CharacterUrls).Returns(new[] { "char" });

            var oc = new OfficialCharacterCache(GetServiceProvider());

            var result1 = AssertCompletedTask(() => oc.GetOfficialCharactersAsync());

            oc.InvalidateCache();

            var result2 = AssertCompletedTask(() => oc.GetOfficialCharactersAsync());

            m_mockOfficialParser.Verify(
                p => p.ParseOfficialData(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>()),
            Times.Exactly(2));

            m_mockDownloader.Verify(d => d.DownloadStringAsync(It.IsAny<string>()), Times.Exactly(4));

            Assert.Equal(expectedResult1, result1);
            Assert.Equal(expectedResult2, result2);
        }

        private void SetupDownload(string url, string data)
        {
            m_mockDownloader
                .Setup(d => d.DownloadStringAsync(It.Is<string>(s => s == url)))
                .ReturnsAsync(new DownloadResult(data));
        }

        private void AdvanceTime(TimeSpan timeSpan)
        {
            m_currentTime += timeSpan;
        }
    }
}
