# ClockBot

A Discord bot to assist with running a game of Blood on the Clocktower on Discord.

ClockBot provides character lookups, script information, player counts, session scheduling, and game records. It can also automatically react to messages mentioning the official scripts.

# Invite the Bot

First, you need to **>>** [invite ClockBot](https://discord.com/oauth2/authorize?client_id=1572640453419859978&permissions=286280784&integration_type=0&scope=bot+applications.commands) **<<**

For information about setting up a Town, see [SETUP.md](SETUP.md).

# Character Lookup

Use `/role` to look up official Blood on the Clocktower characters by name. Character autocomplete is available for official characters.

# Scripts

ClockBot provides information about the three official scripts and supports registering custom scripts for your server.

Use `/showallscripts` to list the official and registered custom scripts available to your server. Use `/showscript` to display an individual script's name, author, and Script Maker link.

Administrators can register and remove custom scripts. Custom scripts are stored separately for each Discord server. Characters from custom scripts are not added to `/role` autocomplete.

# Player Count

Use `/playercount` to display the player count chart for the Town associated with the current channel.

# Next Session

ClockBot can maintain one upcoming session schedule per Discord server.

Use `/next` to display the scheduled date and time, Storytellers, their assigned scripts, and confirmed players. Script names link to their Script Maker pages when a link is available.

Administrators can manage the schedule and attendance lists.

# Game Records

ClockBot can maintain a manual record of completed games for each Discord server.

Use `/record` to display recorded results, including Good and Evil wins, the highest current player winstreak, special win condition totals, and wins affected by Storyteller mistakes.

A player's winstreak counts consecutive games that the player personally won, regardless of which team they played on. A loss resets that player's streak.

Administrators can add, adjust, and remove game records.

# Automatic Script Reactions

ClockBot can automatically react to new messages mentioning one or more of the official scripts.

| Script | Recognized terms |
| --- | --- |
| Trouble Brewing | `trouble brewing`, `tb` |
| Bad Moon Rising | `bad moon rising`, `bmr` |
| Sects & Violets | `sects and violets`, `sex and violence`, `s&v` |

Matching is case-insensitive. Abbreviations are matched as standalone terms. A message can match multiple scripts and receive multiple reactions.

For this feature to work, the server must have custom emojis with these exact names:

- `TroubleBrewing`
- `BadMoonRising`
- `SectsAndViolets`

ClockBot also needs permission to view the channel and add reactions. Message Content Intent must be enabled in the Discord Developer Portal under **Bot → Privileged Gateway Intents**.

# Command Details

For a complete list of commands and their parameters, see [COMMANDS.md](COMMANDS.md).

# Permission Details

The bot requests the following Discord permissions:

| Permission | Why? |
| ---------- | ---- |
| Manage Channels | Retained for Town channel and category management functionality. |
| Add Reactions | Required for automatic script reactions. |
| View Channels | Required to access channels and check new messages. |
| Send Messages | Allows the bot to send messages in channels. |
| Embed Links | Allows the bot to include links and embeds in its messages. |
| Connect | Retained for voice channel functionality. |
| Move Members | Retained for moving players between voice channels. |
| Manage Roles | Retained for Town role management functionality. |

These are the permissions requested by the invite link. Some are retained for Town and gameplay functionality that is not currently exposed through the registered slash commands.

ClockBot does not request the Discord Administrator permission.