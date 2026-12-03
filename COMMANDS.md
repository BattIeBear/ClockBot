# ClockBot Command Reference

This document describes the slash commands currently available in ClockBot.

## Command Access

Commands are available according to the user's permissions:

- **Everyone:** Available to all server members.
- **Storyteller:** Available to members assigned the Storyteller role for the town associated with the current channel.
- **Administrator:** Requires the Discord Administrator permission.
- **Storyteller or Administrator:** Available to either of those groups.

Storyteller access is determined by the town configuration for the current channel. It is not based on a single server-wide Storyteller role.

---

# Town Management Commands

These commands configure and manage towns on a Discord server. All commands in this section require Administrator access, except `/towninfo`, which is available to Storytellers and Administrators.

## `/createtown <townName> [playerRole] [stRole] [useNight]`

**Access:** Administrator

Create a new town on the server.

The bot creates the town's channels, categories, and roles. The optional `playerRole` and `stRole` parameters let you specify existing server roles to control who can see the town and its control channels.

`useNight` determines whether the bot creates a Night category and its Cottages. It defaults to `true`.

## `/destroytown <townName>`

**Access:** Administrator

Destroy the channels and roles created by `/createtown` for the specified town.

## `/addtown <controlChannel> <townSquare> <dayCategory> <stRole> <villagerRole> [nightCategory] [chatChannel]`

**Access:** Administrator

Register an existing town with ClockBot.

Use this when the channels, categories, and roles have already been created manually rather than through `/createtown`.

The required parameters identify the control channel, Town Square, Day category, Storyteller role, and Villager role. The optional parameters identify the Night category and chat channel.

The selected channels must have the appropriate Discord channel types and category relationships.

## `/removetown [dayCat]`

**Access:** Administrator

Unregister a town without deleting its channels or roles.

If `dayCat` is omitted, run the command from the town's control channel. Otherwise, specify the town's Day category.

## `/modifytown [chatChannel] [nightCat]`

**Access:** Administrator

Modify optional town settings. You can specify a text chat channel, a Night category, or both.

## `/towninfo`

**Access:** Storyteller or Administrator

Display information about the town registered for the current server and channel.

---

# Gameplay Commands

These commands control the flow of a game. All commands in this section require Storyteller access.

## `/night`

Move all active players from Town Square into the Night Cottages.

## `/day`

Move all active players from the Cottages back to Town Square.

## `/vote`

Move all active players to Town Square for voting.

## `/votetimer <timeString>`

Start a timer that moves all active players to Town Square for voting when it expires.

Time can be specified in formats such as `5m30s` or `2 minutes`. Valid durations are between 10 seconds and 20 minutes.

## `/stopvotetimer`

Cancel an outstanding `/votetimer`.

## `/endgame`

End the current game and remove the associated game roles and other game-specific settings.

## `/storytellers <user1> [user2] [user3] [user4] [user5]`

Explicitly specify which users should be Storytellers for the game.

You must provide at least one user. Up to five users can be specified. Previous Storytellers will have their Storyteller role and `(ST)` nickname prefix removed.

## `/evil <demon> <minion1> [minion2] [minion3] [magician]`

Send private messages to the evil team identifying their teammates.

The Demon receives the names of their Minions. Each Minion receives the Demon and the other Minions. The optional `magician` parameter identifies a Magician in the game.

## `/lunatic <lunatic> <fakeMinion1> [fakeMinion2] [fakeMinion3]`

Send a private message to the Lunatic that makes them believe they are the Demon, including the specified fake Minions.

## `/whisper <recipient> <message>`

Privately send a message to a player.

---

# Lookup and Script Commands

## `/role <lookupString>`

**Access:** Everyone

Look up a character by name. Character autocomplete is available and supports official characters as well as custom characters registered for the server.

## `/addscript <name> <author> <link>`

**Access:** Administrator

Register a custom Blood on the Clocktower script for the server.

Provide the script's name, author, and Blood on the Clocktower Script Maker link. Custom script registrations are specific to the server.

## `/removescript <name>`

**Access:** Administrator

Remove a custom script registration from the server.

## `/showallscripts`

**Access:** Everyone

List the official scripts and custom scripts registered for the server.

## `/showscript <name>`

**Access:** Everyone

Display a script's details, including its author and Script Maker link.

---

# Player Count

## `/playercount`

**Access:** Everyone

Display the player count chart for the town associated with the current channel.

---

# Next Session Scheduling

ClockBot can maintain one upcoming session schedule per Discord server. The schedule can include its date and time, Storytellers and their assigned scripts, and confirmed players.

## `/next`

**Access:** Everyone

Display the next scheduled session, including its date and time, Storytellers, their scripts when available, and confirmed players.

Script names include links to their Script Maker pages when a link is available.

## `/next_updateschedule [date] [time]`

**Access:** Administrator

Update the date and time of the next session.

The date uses `MM/DD/YYYY` format, and the time uses `h:mm AM/PM` format. Leave either parameter blank to set that field to TBD.

## `/next_addstoryteller <user> [scriptName]`

**Access:** Administrator

Add a Storyteller to the next session. The optional script parameter identifies the script they will run. Script autocomplete is available.

If the Storyteller is already listed, their script assignment is updated instead of creating a duplicate entry.

## `/next_removestoryteller <user>`

**Access:** Administrator

Remove a Storyteller from the next session.

## `/next_addplayer <user>`

**Access:** Administrator

Add a confirmed player to the next session.

## `/next_removeplayer <user>`

**Access:** Administrator

Remove a player from the next session.

Adding someone as a player or Storyteller moves them out of the other list, so the same person cannot appear in both lists.

## `/next_clear`

**Access:** Administrator

Clear the next session's schedule, Storytellers, and confirmed players.

---

# Announcement Settings

## `/announce <hear>`

**Access:** Administrator

Choose whether the server receives announcements about new ClockBot versions and features.

Set `hear` to `true` to receive announcements or `false` to disable them.