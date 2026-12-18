using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bot.Api.Database
{
    public interface IGameRecordDatabase
    {
        Task<bool> AddRecordAsync(IGameRecord record);
        Task<bool> AdjustRecordAsync(IGameRecord record);
        Task<bool> RemoveRecordAsync(ulong guildId, DateTime date, int gameInt);
        Task<IReadOnlyList<IGameRecord>> GetRecordsAsync(ulong guildId);
        Task InitializeAsync();
    }
}