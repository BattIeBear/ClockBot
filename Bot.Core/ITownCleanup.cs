using Bot.Api;
using System;
using System.Threading.Tasks;

namespace Bot.Core
{
    public delegate Task TownCleanupRequestedEventHandler(object? sender, TownCleanupRequestedArgs e);
    public interface ITownCleanup
    {
        Task RecordActivityAsync(TownKey townKey);

        event TownCleanupRequestedEventHandler CleanupRequested;
    }

    public class TownCleanupRequestedArgs : EventArgs
    {
        public TownKey TownKey { get; }

        public TownCleanupRequestedArgs(TownKey townKey)
        {
            TownKey = townKey;
        }
    }
}
