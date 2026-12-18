using Bot.Api.Database;
using MongoDB.Driver;

namespace Bot.Database
{
    public interface IGameRecordDatabaseFactory
    {
        IGameRecordDatabase CreateGameRecordDatabase(IMongoDatabase db);
    }

    public class GameRecordDatabaseFactory : IGameRecordDatabaseFactory
    {
        public IGameRecordDatabase CreateGameRecordDatabase(IMongoDatabase db)
        {
            return new GameRecordDatabase(db);
        }
    }
}