using Bot.Core;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Bot.Base;
using Xunit;

namespace Test.Bot.Core
{
    public class TestMessaging : GameTestBase
    {
        [Fact]
        public void TestEvilMessage()
        {
            BotMessaging bm = new(GetServiceProvider());

            var t = bm.SendEvilMessage(Villager1Mock.Object, new[] { Villager2Mock.Object, Villager3Mock.Object });
            t.Wait(50);
            Assert.True(t.IsCompleted);

            // Villager 1 should hear they're the demon, and see their minion's names mentioned
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are the **demon**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager2Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager3Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            // Villager 2 should hear they're a minion, and see the demon and their fellow minion's names
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are a **minion**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager1Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager3Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            // Villager 3 should hear they're a minion, and see the demon and their fellow minion's names
            Villager3Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are a **minion**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager3Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager1Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager3Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager2Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
        }

        [Fact]
        public void TestLunaticMessage()
        {
            BotMessaging bm = new(GetServiceProvider());

            var t = bm.SendLunaticMessage(Villager1Mock.Object, new[] { Villager2Mock.Object, Villager3Mock.Object });
            t.Wait(50);
            Assert.True(t.IsCompleted);

            // Villager 1 should hear they're the demon, and see their minion's names mentioned
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are the **demon**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager2Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager3Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            // Villager 2 should NOT hear anything because this is all fake
            Villager2Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Never);
            // Villager 3 should NOT hear anything because this is all fake
            Villager3Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void TestLegionMessage()
        {
            BotMessaging bm = new(GetServiceProvider());

            var t = bm.SendLegionMessage(new[] { Villager1Mock.Object, Villager2Mock.Object, Villager3Mock.Object });
            t.Wait(50);
            Assert.True(t.IsCompleted);

            // Villager 1 should hear they're the demon and hear the other demons too
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are the **demon**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager2Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager3Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            // Villager 2 should hear they're the demon and hear the other demons too
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are the **demon**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager1Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager3Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            // Villager 3 should hear they're the demon and hear the other demons too
            Villager3Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are the **demon**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager3Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager1Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager3Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager2Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
        }

        [Fact]
        public void TestMagicianMessage()
        {
            BotMessaging bm = new(GetServiceProvider());

            var t = bm.SendMagicianMessage(Villager1Mock.Object, new[] { Villager2Mock.Object }, Villager3Mock.Object);
            t.Wait(50);
            Assert.True(t.IsCompleted);

            // Villager 1 should hear they're the demon and hear the minion and magician, but no fellow demons
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are the **demon**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("fellow demons", StringComparison.InvariantCultureIgnoreCase))), Times.Never);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager2Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager1Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager3Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            // Villager 2 should hear they're a minion and hear 2 demons but no fellow minions
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("you are a **minion**", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("your demons are", StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains("fellow minions", StringComparison.InvariantCultureIgnoreCase))), Times.Never);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager2Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.Is<string>(s => s.Contains(Villager3Mock.Object.DisplayName, StringComparison.InvariantCultureIgnoreCase))), Times.Once);
            // Villager 3 should hear nothing
            Villager3Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task TestEvilMessage_PartialDelivery()
        {
            Villager2Mock
                .Setup(x => x.SendMessageAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("DM unavailable"));

            BotMessaging bm = new(GetServiceProvider());

            string result = await bm.SendEvilMessage(
                Villager1Mock.Object,
                new[] { Villager2Mock.Object, Villager3Mock.Object });

            Assert.Contains("partially informed", result, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("2/3", result);

            Villager1Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
            Villager3Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task TestLunaticMessage_FailedDelivery()
        {
            Villager1Mock
                .Setup(x => x.SendMessageAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("DM unavailable"));

            BotMessaging bm = new(GetServiceProvider());

            string result = await bm.SendLunaticMessage(
                Villager1Mock.Object,
                new[] { Villager2Mock.Object, Villager3Mock.Object });

            Assert.Contains("Unable to inform", result);
            Assert.Contains("0/1", result);

            Villager1Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Never);
            Villager3Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task TestLegionMessage_PartialDelivery()
        {
            Villager1Mock
                .Setup(x => x.SendMessageAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("DM unavailable"));

            Villager3Mock
                .Setup(x => x.SendMessageAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("DM unavailable"));

            BotMessaging bm = new(GetServiceProvider());

            string result = await bm.SendLegionMessage(
                new[] { Villager1Mock.Object, Villager2Mock.Object, Villager3Mock.Object });

            Assert.Contains("partially informed", result, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("1/3", result);

            Villager1Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
            Villager3Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task TestMagicianMessage_PartialDelivery()
        {
            Villager2Mock
                .Setup(x => x.SendMessageAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("DM unavailable"));

            BotMessaging bm = new(GetServiceProvider());

            string result = await bm.SendMagicianMessage(
                Villager1Mock.Object,
                new[] { Villager2Mock.Object },
                Villager3Mock.Object);

            Assert.Contains("partially informed", result, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("1/2", result);

            Villager1Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
            Villager2Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Once);
            Villager3Mock.Verify(x => x.SendMessageAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task TestWhisperMessage_SuccessfulDelivery()
        {
            BotMessaging bm = new(GetServiceProvider());
            string message = "Hello, this is a whisper.";

            string result = await bm.SendWhisperMessage(
                Villager1Mock.Object,
                Villager2Mock.Object,
                message);

            Assert.Equal("Whisper successfully sent to Alice.", result);

            Villager2Mock.Verify(
                x => x.SendMessageAsync($"Bob says:\n{message}"),
                Times.Once);

            Villager1Mock.Verify(
                x => x.SendMessageAsync(It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task TestWhisperMessage_FailedDelivery()
        {
            Villager2Mock
                .Setup(x => x.SendMessageAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("DM unavailable"));

            BotMessaging bm = new(GetServiceProvider());
            string message = "Hello, this is a whisper.";

            string result = await bm.SendWhisperMessage(
                Villager1Mock.Object,
                Villager2Mock.Object,
                message);

            Assert.Equal(
                "Unable to send a whisper to Alice. Their DMs may be unavailable.",
                result);

            Villager2Mock.Verify(
                x => x.SendMessageAsync($"Bob says:\n{message}"),
                Times.Once);

            ProcessLoggerMock.Verify(
                x => x.LogException(It.IsAny<Exception>(), "sending a whisper"),
                Times.Once);
        }
    }
}
