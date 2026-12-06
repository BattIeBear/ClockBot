using Bot.Api;
using Bot.Api.Database;
using Bot.Core.Interaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bot.Core
{
    public class BotMessaging : IBotMessaging
    {
        private readonly ITownInteractionQueue m_townCommandQueue;
        private readonly ICommandMetricDatabase m_commandMetricsDatabase;
        private readonly IDateTime m_dateTime;
        private readonly IProcessLoggerFactory m_processLoggerFactory;

        public BotMessaging(IServiceProvider services)
        {
            services.Inject(out m_townCommandQueue);
            services.Inject(out m_commandMetricsDatabase);
            services.Inject(out m_dateTime);
            services.Inject(out m_processLoggerFactory);
        }

        private const string DemonGreeting = "{0}: You are the **demon**. ";
        private const string OtherDemons = "Your fellow demons are: {0}. ";
        private const string MinionsList = "Your minions are: {0}.";

        private static string BuildDemonMessage(IReadOnlyCollection<IMember> demons, IMember demon, IReadOnlyCollection<IMember> minions)
        {
            var greetMsg = string.Format(DemonGreeting, demon.DisplayName);
            var otherDemons = demons.Where(x => !x.Equals(demon)).Select(x => x.DisplayName);
            var otherDemonsMsg = otherDemons.Any()
                ? string.Format(OtherDemons, string.Join(", ", otherDemons))
                : "";
            var minionsMsg = string.Format(MinionsList, string.Join(", ", minions.Select(x => x.DisplayName)));

            return $"{greetMsg}{otherDemonsMsg}{minionsMsg}";
        }

        private const string MinionGreeting = "{0}: You are a **minion**. ";
        private const string SingleDemonList = "Your demon is: {0}. ";
        private const string MultiDemonList = "Your demons are: {0}. ";
        private const string FellowMinionsList = "Your fellow minions are: {0}";

        private static string BuildMinionMessage(IReadOnlyCollection<IMember> demons, IMember minion, IReadOnlyCollection<IMember> otherMinions)
        {
            var greetMsg = string.Format(MinionGreeting, minion.DisplayName);
            var demonMsg = demons.Count > 1
                ? string.Format(MultiDemonList, string.Join(", ", demons.Select(x => x.DisplayName)))
                : (demons.Count == 0 ? "" : string.Format(SingleDemonList, demons.Select(x => x.DisplayName).First()));
            var fellowMinionMsg = otherMinions.Count > 0
                ? string.Format(FellowMinionsList, string.Join(", ", otherMinions.Select(x => x.DisplayName)))
                : "";

            return $"{greetMsg}{demonMsg}{fellowMinionMsg}";
        }

        private async Task<(int Delivered, int Failed)> SendMessagesAsync(IEnumerable<(IMember Recipient, string Message)> deliveries, string context)
        {
            int delivered = 0;
            int failed = 0;
            IProcessLogger logger = m_processLoggerFactory.Create();

            foreach (var delivery in deliveries)
            {
                try
                {
                    await delivery.Recipient.SendMessageAsync(delivery.Message);
                    delivered++;
                }
                catch (Exception ex)
                {
                    failed++;
                    logger.LogException(ex, $"Failed to send {context} message to {delivery.Recipient.DisplayName}");
                }
            }

            return (delivered, failed);
        }

        private static string GetDeliveryStatus(
            string successMessage,
            string teamName,
            int delivered,
            int total)
        {
            if (delivered == total)
            {
                return successMessage;
            }

            if (delivered == 0)
            {
                return $"Unable to inform {teamName}. No messages were delivered (0/{total}).";
            }

            return $"{teamName} was only partially informed ({delivered}/{total} messages delivered).";
        }

        public async Task<string> SendEvilMessage(IMember demon, IReadOnlyCollection<IMember> minions)
        {
            var deliveries = new List<(IMember Recipient, string Message)>
            {
                (demon, BuildDemonMessage(new[] { demon }, demon, minions))
            };

            foreach (var minion in minions)
            {
                deliveries.Add((
                    minion,
                    BuildMinionMessage(
                        new[] { demon },
                        minion,
                        minions.Where(x => !x.Equals(minion)).ToList())));
            }

            var result = await SendMessagesAsync(deliveries, "Evil team");

            return GetDeliveryStatus(
                "The Evil team has been informed.",
                "the Evil team",
                result.Delivered,
                result.Delivered + result.Failed);
        }

        public async Task<string> SendLegionMessage(IReadOnlyCollection<IMember> legions)
        {
            var deliveries = legions
                .Select(demon => (
                    Recipient: demon,
                    Message: BuildDemonMessage(legions, demon, Array.Empty<IMember>())))
                .ToList();

            var result = await SendMessagesAsync(deliveries, "Legion");

            return GetDeliveryStatus(
                "Legion has been informed.",
                "Legion",
                result.Delivered,
                result.Delivered + result.Failed);
        }

        public async Task<string> SendLunaticMessage(IMember lunatic, IReadOnlyCollection<IMember> fakeMinions)
        {
            var deliveries = new[]
            {
                (
                    Recipient: lunatic,
                    Message: BuildDemonMessage(new[] { lunatic }, lunatic, fakeMinions)
                )
            };

            var result = await SendMessagesAsync(deliveries, "Lunatic");

            return GetDeliveryStatus(
                "The Lunatic has been informed.",
                "the Lunatic",
                result.Delivered,
                result.Delivered + result.Failed);
        }

        public async Task<string> SendMagicianMessage(IMember demon, IReadOnlyCollection<IMember> minions, IMember magician)
        {
            var fakeMinions = minions.ToList();
            fakeMinions.Add(magician);

            var demons = new[] { demon, magician };

            var deliveries = new List<(IMember Recipient, string Message)>
            {
                (
                    demon,
                    BuildDemonMessage(new[] { demon }, demon, fakeMinions)
                )
            };

            foreach (var minion in minions)
            {
                deliveries.Add((
                    minion,
                    BuildMinionMessage(
                        demons,
                        minion,
                        minions.Where(x => !x.Equals(minion)).ToList())));
            }

            var result = await SendMessagesAsync(deliveries, "Magician");

            return GetDeliveryStatus(
                "The Evil team has been informed, misleadingly.",
                "the Evil team",
                result.Delivered,
                result.Delivered + result.Failed);
        }

        public async Task<string> SendWhisperMessage(IMember sender, IMember recipient, string message)
        {
            IProcessLogger logger = m_processLoggerFactory.Create();

            try
            {
                await recipient.SendMessageAsync($"{sender.DisplayName} says:\n{message}");
                return $"Whisper successfully sent to {recipient.DisplayName}.";
            }
            catch (Exception ex)
            {
                logger.LogException(ex, "sending a whisper");
                return $"Unable to send a whisper to {recipient.DisplayName}. Their DMs may be unavailable.";
            }
        }

        public Task CommandEvilMessageAsync(IBotInteractionContext ctx, IMember demon, IReadOnlyCollection<IMember> minions, IMember? magician)
        {
            return m_townCommandQueue.QueueInteractionAsync("Informing...", ctx, async () =>
            {
                await m_commandMetricsDatabase.RecordCommand("evil", m_dateTime.Now);

                string msg = magician != null
                    ? await SendMagicianMessage(demon, minions, magician)
                    : await SendEvilMessage(demon, minions);

                return InteractionResult.FromMessage(msg);
            });
        }

        public Task CommandLunaticMessageAsync(IBotInteractionContext ctx, IMember lunatic, IReadOnlyCollection<IMember> fakeMinions)
        {
            return m_townCommandQueue.QueueInteractionAsync("Informing...", ctx, async () =>
            {
                await m_commandMetricsDatabase.RecordCommand("lunatic", m_dateTime.Now);
                string msg = await SendLunaticMessage(lunatic, fakeMinions);
                return InteractionResult.FromMessage(msg);
            });
        }

        public Task CommandLegionMessageAsync(IBotInteractionContext ctx, IReadOnlyCollection<IMember> legions)
        {
            return m_townCommandQueue.QueueInteractionAsync("Informing...", ctx, async () =>
            {
                await m_commandMetricsDatabase.RecordCommand("legion", m_dateTime.Now);
                string msg = await SendLegionMessage(legions);
                return InteractionResult.FromMessage(msg);
            });
        }

        public Task CommandWhisperMessageAsync(IBotInteractionContext ctx, IMember sender, IMember recipient, string message)
        {
            return m_townCommandQueue.QueueInteractionAsync("Sending whisper...", ctx, async () =>
            {
                await m_commandMetricsDatabase.RecordCommand("whisper", m_dateTime.Now);
                string msg = await SendWhisperMessage(sender, recipient, message);
                return InteractionResult.FromMessage(msg);
            });
        }
    }
}