using DSharpPlus.Commands;
using DSharpPlus.Commands.ContextChecks;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Trees;
using DSharpPlus.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Bot.DSharp
{
    internal enum BotCommandAccess
    {
        Everyone,
        Storyteller,
        StorytellerOrAdministrator,
        Administrator
    }

    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class BotCommandAccessAttribute : Attribute
    {
        public BotCommandAccess Access { get; }

        public BotCommandAccessAttribute(BotCommandAccess access)
        {
            Access = access;
        }
    }

    internal sealed record BotCommandHelpEntry(
        string Name,
        string Description,
        BotCommandAccess Access);

    internal static class DSharpCommandRegistry
    {
        public static readonly Type[] CommandTypes =
        {
            typeof(DSharpGameSlashCommands),
            typeof(DSharpMessagingSlashCommands),
            typeof(DSharpLookupSlashCommands),
            typeof(DSharpMiscSlashCommands),
            typeof(DSharpSetupSlashCommands),
            typeof(DSharpNextSessionSlashCommands),
            typeof(DSharpHelpSlashCommands),
            typeof(DSharpGameRecordSlashCommands),
        };

        public static IReadOnlyList<BotCommandHelpEntry> GetHelpCommands()
        {
            List<BotCommandHelpEntry> commands = new();

            foreach (var commandType in CommandTypes)
            {
                var methods = commandType.GetMethods(
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.DeclaredOnly);

                foreach (var method in methods)
                {
                    var commandAttribute = method.GetCustomAttributesData()
                        .FirstOrDefault(attribute =>
                            attribute.AttributeType.Name == "CommandAttribute");

                    if (commandAttribute is null ||
                        commandAttribute.ConstructorArguments.Count == 0)
                    {
                        continue;
                    }

                    string? commandName = commandAttribute.ConstructorArguments[0].Value as string;

                    if (string.IsNullOrWhiteSpace(commandName))
                    {
                        continue;
                    }

                    var accessAttribute = method.GetCustomAttribute<BotCommandAccessAttribute>();

                    bool requiresAdministrator = method.GetCustomAttributesData()
                        .Any(attribute =>
                            attribute.AttributeType.Name == "RequirePermissionsAttribute");

                    BotCommandAccess access = accessAttribute?.Access ??
                        (requiresAdministrator
                            ? BotCommandAccess.Administrator
                            : BotCommandAccess.Everyone);

                    string description = method.GetCustomAttribute<DescriptionAttribute>()?.Description
                        ?? "No description available.";

                    commands.Add(new BotCommandHelpEntry(
                        commandName,
                        description,
                        access));
                }
            }

            return commands
                .Where(command => command.Name.Contains("helpclockbot") == false)
                .OrderBy(command => command.Name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
    }

    public class DSharpHelpSlashCommands
    {
        [Command("helpclockbot")]
        [Description("List public ClockBot commands")]
        public async Task HelpCommand(SlashCommandContext ctx)
        {
            var commands = DSharpCommandRegistry.GetHelpCommands()
                .Where(command => command.Access == BotCommandAccess.Everyone);

            await SendHelpAsync(ctx, "ClockBot Commands", commands);
        }

        //[Command("_storyteller_helpclockbot")]
        [Description("List ClockBot commands available to Storytellers")]
        public async Task HelpStorytellerCommand(SlashCommandContext ctx)
        {
            if (!await DSharpCommandPermissions.RequireStorytellerAsync(ctx))
            {
                return;
            }

            var commands = DSharpCommandRegistry.GetHelpCommands()
                .Where(command =>
                    command.Access == BotCommandAccess.Storyteller ||
                    command.Access == BotCommandAccess.StorytellerOrAdministrator);

            await SendHelpAsync(ctx, "ClockBot Storyteller Commands", commands);
        }

        [Command("_admin_helpclockbot")]
        [Description("List ClockBot commands available to Administrators")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        public async Task HelpAdministratorCommand(SlashCommandContext ctx)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
            {
                return;
            }

            var commands = DSharpCommandRegistry.GetHelpCommands()
                .Where(command =>
                    (command.Access == BotCommandAccess.Administrator ||
                    command.Access == BotCommandAccess.StorytellerOrAdministrator) && 
                    (command.Name.Contains("next") || command.Name.Contains("schedule")) == false);

            await SendHelpAsync(ctx, "ClockBot Administrator Commands", commands);
        }

        [Command("_admin_helpclockbot_schedule")]
        [Description("List ClockBot commands available for scheduling")]
        [RequirePermissions(new DiscordPermission[] { }, new DiscordPermission[] { DiscordPermission.Administrator })]
        public async Task HelpAdministratorCommandSchedule(SlashCommandContext ctx)
        {
            if (!await DSharpCommandPermissions.RequireAdministratorAsync(ctx))
            {
                return;
            }

            var commands = DSharpCommandRegistry.GetHelpCommands()
                .Where(command =>
                    (command.Access == BotCommandAccess.Administrator ||
                    command.Access == BotCommandAccess.StorytellerOrAdministrator) &&
                    (command.Name.Contains("next") || command.Name.Contains("schedule")) == true);

            await SendHelpAsync(ctx, "ClockBot Administrator Commands", commands);
        }

        private static async Task SendHelpAsync(
            SlashCommandContext ctx,
            string heading,
            IEnumerable<BotCommandHelpEntry> commands)
        {
            StringBuilder message = new();

            message.AppendLine($"**{heading}**");

            foreach (var command in commands.OrderBy(
                command => command.Name,
                StringComparer.OrdinalIgnoreCase))
            {
                message.AppendLine();
                message.AppendLine($"`/{command.Name}:` {command.Description}");
            }

            await ctx.RespondAsync(message.ToString(), true);
        }
    }
}
