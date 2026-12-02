using Bot.Api;
using Bot.Base;
using System;
using Bot.Core.NextSession;

namespace Bot.Core.Lookup
{
    public static class LookupServiceFactory
    {
        public static IServiceProvider RegisterCoreLookupServices(IServiceProvider? parentServices)
        {
            ServiceProvider sp = new(parentServices);

            sp.AddService<IOfficialUrlProvider>(new OfficialUrlProvider());
            sp.AddService<IOfficialScriptParser>(new OfficialScriptParser(sp));
            sp.AddService<IStringDownloader>(new StringDownloader());
            sp.AddService<IOfficialCharacterCache>(new OfficialCharacterCache(sp));
            sp.AddService<ICharacterStorage>(new CharacterStorage(sp));
            sp.AddService<ICharacterLookup>(new CharacterLookup(sp));

            return sp;
        }

        public static IServiceProvider RegisterBotLookupServices(IServiceProvider serviceProvider)
        {
            ServiceProvider sp = new(serviceProvider);

            sp.AddService<ILookupEmbedBuilder>(new LookupEmbedBuilder(sp));
            sp.AddService<IBotLookupService>(new BotLookupService(sp));
            sp.AddService<IBotNextSessionService>(new BotNextSessionService(sp));

            return sp;
        }
    }
}
