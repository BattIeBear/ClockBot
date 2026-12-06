using Bot.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bot.Core.Interaction
{
    public abstract class BaseInteractionQueue<TKey> where TKey : notnull
    {
        private readonly IBotSystem m_botSystem;
        private readonly IShutdownPreventionService m_shutdownPreventionService;

        private readonly Dictionary<TKey, Queue<QueueItem>> m_keyToCommandQueue = new();
        private readonly object m_queueLock = new();

        private readonly TaskCompletionSource m_readyToShutdown = new();
        private bool m_shutdownRequested = false;

        const string ShutdownRequestedMessage = "Bot on the Clocktower is restarting. Please wait a few moments, then try again.";

        public BaseInteractionQueue(IServiceProvider serviceProvider)
        {
            serviceProvider.Inject(out m_botSystem);
            serviceProvider.Inject(out m_shutdownPreventionService);

            m_shutdownPreventionService.RegisterShutdownPreventer(m_readyToShutdown.Task);
            m_shutdownPreventionService.ShutdownRequested += OnShutdownRequsted;
        }

        public async Task QueueInteractionAsync(string initialMessage, IBotInteractionContext context, Func<Task<InteractionResult>> queuedTask)
        {
            try
            {
                await context.DeferInteractionResponse();

                bool shutdownRequested;
                lock (m_queueLock)
                {
                    shutdownRequested = m_shutdownRequested;
                }

                var webhook = m_botSystem.CreateWebhookBuilder()
                    .WithContent(shutdownRequested ? ShutdownRequestedMessage : initialMessage);

                await context.EditResponseAsync(webhook);

                if (shutdownRequested)
                {
                    return;
                }

                QueueItem newItem = new(context, queuedTask);
                var key = KeyFromContext(context);
                bool startProcessing = false;

                lock (m_queueLock)
                {
                    if (m_shutdownRequested)
                    {
                        shutdownRequested = true;
                    }
                    else
                    {
                        if (m_keyToCommandQueue.TryGetValue(key, out var queue))
                        {
                            queue.Enqueue(newItem);
                        }
                        else
                        {
                            queue = new();
                            queue.Enqueue(newItem);
                            m_keyToCommandQueue.Add(key, queue);
                            startProcessing = true;
                        }
                    }
                }

                if (shutdownRequested)
                {
                    var shutdownWebhook = m_botSystem.CreateWebhookBuilder()
                        .WithContent(ShutdownRequestedMessage);

                    await context.EditResponseAsync(shutdownWebhook);
                    return;
                }

                if (startProcessing)
                {
                    _ = ProcessQueueAsync(key);
                }
            }
            catch (Exception e)
            {
                await ExceptionReportingHelper.TrySendExceptionToMemberAsync($"Queue Request [{GetFriendlyStringForKey(KeyFromContext(context))}]", context.Member, e);
            }
        }

        protected abstract TKey KeyFromContext(IBotInteractionContext context);
        protected abstract string GetFriendlyStringForKey(TKey key);

        private async Task ProcessQueueAsync(TKey key)
        {
            while (true)
            {
                QueueItem? item = null;

                lock (m_queueLock)
                {
                    if (m_keyToCommandQueue.TryGetValue(key, out var queue))
                    {
                        if (queue.Count > 0)
                        {
                            item = queue.Dequeue();
                        }
                        else
                        {
                            m_keyToCommandQueue.Remove(key);
                        }
                    }

                    if (m_shutdownRequested && !m_keyToCommandQueue.Any())
                    {
                        m_readyToShutdown.TrySetResult();
                    }
                }

                if (item is null)
                {
                    return;
                }

                try
                {
                    var result = await item.CommandFunc();

                    string messageWithLogs = result.LogMessages.Count > 0
                        ? $"{string.Join('\n', result.LogMessages)}\n{result.Message}"
                        : result.Message;

                    var webhook = m_botSystem.CreateWebhookBuilder()
                        .WithContent(messageWithLogs)
                        .AddEmbeds(result.Embeds);

                    if (result.IncludeComponents)
                    {
                        foreach (var components in result.ComponentSets)
                        {
                            webhook.AddComponents(components);
                        }
                    }

                    await item.Context.EditResponseAsync(webhook);
                }
                catch (Exception e)
                {
                    await ExceptionReportingHelper.TrySendExceptionToMemberAsync(
                        $"Queue Process [{GetFriendlyStringForKey(KeyFromContext(item.Context))}]",
                        item.Context.Member,
                        e);
                }
            }
        }

        private void OnShutdownRequsted(object? sender, EventArgs e)
        {
            lock (m_queueLock)
            {
                m_shutdownRequested = true;

                if (!m_keyToCommandQueue.Any())
                {
                    m_readyToShutdown.TrySetResult();
                }
            }

            m_shutdownPreventionService.ShutdownRequested -= OnShutdownRequsted;
        }

        private class QueueItem
        {
            public IBotInteractionContext Context { get; }
            public Func<Task<InteractionResult>> CommandFunc { get; }

            public QueueItem(IBotInteractionContext context, Func<Task<InteractionResult>> commandFunc)
            {
                Context = context;
                CommandFunc = commandFunc;
            }
        }
    }
}