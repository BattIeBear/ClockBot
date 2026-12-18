using Bot.Base;
using System;

namespace Bot.Database
{
    public static class ServiceFactory
    {
        public static IServiceProvider RegisterServices(IServiceProvider parentServices)
        {
            var childSp = new ServiceProvider(parentServices);

            childSp.AddService<ITownDatabaseFactory>(new TownDatabaseFactory());
            childSp.AddService<IGameActivityDatabaseFactory>(new GameActivityDatabaseFactory());
            childSp.AddService<IMongoClientFactory>(new MongoClientFactory());
            childSp.AddService<ILookupRoleDatabaseFactory>(new LookupRoleDatabaseFactory());
            childSp.AddService<IAnnouncementDatabaseFactory>(new AnnouncementDatabaseFactory());
            childSp.AddService<IGameMetricDatabaseFactory>(new GameMetricDatabaseFactory());
            childSp.AddService<ICommandMetricDatabaseFactory>(new CommandMetricDatabaseFactory());
            childSp.AddService<INextSessionDatabaseFactory>(new NextSessionDatabaseFactory());
            childSp.AddService<IGameRecordDatabaseFactory>(new GameRecordDatabaseFactory());
            return childSp;
        }
    }
}
