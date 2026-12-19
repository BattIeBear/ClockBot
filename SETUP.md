# ClockBot Setup Details

The expected setup for using ClockBot is to have a set of categories, channels, and roles representing a "Town".

For these setup examples, we will use a Town named "Ravenswood Bluff", but you can use whatever Town name you like.

## Categories and Channels

A Town consists of a Day category and can optionally have a Night category.

The default setup for Ravenswood Bluff uses the following structure:

**Ravenswood Bluff** (Day category)

- `#ravenswood-bluff-control` — The Town's Control text channel.
- `Town Square` — The main voice channel for the Town.
- `#chat` — An optional text channel for players.
- `Dark Alley` — An additional voice channel.
- `Library` — An additional voice channel.
- `Graveyard` — An additional voice channel.
- `Pie Shop` — An additional voice channel.

**Ravenswood Bluff - Night** (Night category)

- `Cottage` — The Night category contains 20 Cottage voice channels.

The Day category contains the channels used during the day. Town Square is the main voice channel, while the additional voice channels provide places for players to have private conversations.

The Control channel is intended for Town administration.

The Night category is optional. When used, it contains 20 Cottage voice channels for the Storyteller to use during the night phase.

The Town name determines the default Day category, Control channel, and Night category names. The default names for these channels and categories can be changed when configuring a Town.

## Roles

It is recommended (but optional) that your server has the following roles:

* A role for server members who like to be Storytellers. Example role name: **BotC Storyteller**
* A role for server members who play the game. Example role name: **BotC Player**
  * If your server is entirely based around playing Blood on the Clocktower, this is unnecessary.

You should grant these roles to appropriate server members, as the bot will not grant these roles for you.

![image](https://user-images.githubusercontent.com/151635/162869896-faa53bac-4b13-4671-9c71-bbf42e56f563.png)

These roles combine with Town-specific roles to affect the visibility of the various channels involved in a Town.

Each Town has its own Storyteller and Villager roles. For Ravenswood Bluff, the default names are **Ravenswood Bluff Storyteller** and **Ravenswood Bluff Villager**.

The Town-specific Storyteller role identifies the Storytellers for that Town. The Town-specific Villager role identifies the players and is used to grant access to the Day category.

The optional server-wide Storyteller and Player roles can also be selected when configuring a Town. The server-wide Storyteller role can be granted access to the Control channel. The server-wide Player role can be used to restrict access to the Day category and grant access to Town Square.

## Channel Visibility

The Town's channels are intended to separate players from Storytellers and keep the Night category hidden from players.

The Town-specific Villager role is granted access to the Day category. The bot is granted access to the Day category and permission to move members. The Town-specific Storyteller role is given permission to move members.

The Control channel is intended for the bot and Storytellers rather than ordinary players. The bot is granted access, and the Town-specific Villager role does not receive access through its Day category role permissions. If a server-wide Storyteller role is selected, it is granted access to the Control channel.

If a server-wide Player role is selected, it is granted access to Town Square. The Day category is then hidden from everyone by default, with access granted through the appropriate Town-specific and server-wide roles.

The Night category is hidden from everyone by default. The Town-specific Storyteller role and the bot are granted access, along with permission to move members.

### A note on Server Administrators

ClockBot's Town setup is designed to hide nighttime channels from ordinary members. Unfortunately, Discord server Administrators and Owners can always see all channels, regardless of channel visibility settings.

For this reason, if a server Administrator or Owner wants to play in a game without being able to see hidden channels, it is recommended that they create a separate non-Administrator Discord account for playing.

## Current Town Setup Availability

The Town structure described above reflects the defaults and channel configuration used by ClockBot's Town setup implementation.

The Town creation and management slash commands are currently not registered with Discord. This means commands such as `/createtown` and `/addtown` are not currently available to create or register a new Town through Discord.