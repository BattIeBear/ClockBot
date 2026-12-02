using Bot.Api.Database;
using MongoDB.Driver;

namespace Bot.Database
{
    public interface INextSessionDatabaseFactory
    {
        INextSessionDatabase CreateNextSessionDatabase(IMongoDatabase db);
    }

    public class NextSessionDatabaseFactory : INextSessionDatabaseFactory
    {
        public INextSessionDatabase CreateNextSessionDatabase(IMongoDatabase db)
        {
            return new NextSessionDatabase(db);
        }
    }
}
