# ClockBot Command Reference

This document describes the slash commands currently available in ClockBot.

## Command Access

Commands are available according to the user's Discord permissions:

- **Everyone:** Available to all server members.
- **Administrator:** Requires the Discord Administrator permission.

Administrator commands are prefixed with `/_admin_`. They are not available to ordinary server members.

---

# General Commands

## `/helpclockbot`

**Access:** Everyone

Display the list of commands available to all server members.

## `/role <lookupString>`

**Access:** Everyone

Look up a character by name. Character autocomplete supports official characters and custom characters registered for the server.

## `/playercount`

**Access:** Everyone

Display the player count chart for the town associated with the current channel.

## `/showallscripts`

**Access:** Everyone

Display the three official scripts and all custom scripts registered for the server, including their authors.

## `/showscript <name>`

**Access:** Everyone

Display a script's name, author, and Blood on the Clocktower Script Maker link.

## `/next`

**Access:** Everyone

Display the next scheduled session for the Discord server, including its date and time, Storytellers, their assigned scripts, and confirmed players.

Script names include links to their Script Maker pages when a link is available.

## `/record`

**Access:** Everyone

Display the recorded game results for the server, including Good and Evil wins, the highest current player winstreak, special win condition totals, and wins affected by Storyteller mistakes.

A player's winstreak counts consecutive games that the player personally won, regardless of which team they played on. A loss resets that player's streak.

---

# Administrator Commands

These commands require the Discord Administrator permission.

## Help

### `/_admin_helpclockbot`

Display the administrative commands available through ClockBot.

### `/_admin_helpclockbot_schedule`

Display the administrative scheduling commands.

## Town Management

### `/_admin_addscript <name> <author> <link>`

Register a custom Blood on the Clocktower script for the server.

Provide the script's name, author, and Blood on the Clocktower Script Maker link. Custom script registrations are specific to the server.

### `/_admin_removescript <name>`

Remove a custom script registration from the server.

## Next Session Scheduling

ClockBot maintains one upcoming session schedule per Discord server. The schedule includes its date and time, Storytellers and their assigned scripts, and confirmed players.

### `/_admin_updateschedule [date] [time]`

Update the date and time of the next session.

The date uses `MM/DD/YYYY` format, and the time uses `h:mm AM/PM` format. Leave either parameter blank to set that field to TBD.

### `/_admin_addstoryteller <user> [scriptName]`

Add a Storyteller to the next session. The optional script parameter identifies the script they will run. Script autocomplete is available.

If the Storyteller is already listed, their script assignment is updated instead of creating a duplicate entry.

### `/_admin_removestoryteller <user>`

Remove a Storyteller from the next session.

### `/_admin_addplayer <user>`

Add a confirmed player to the next session.

### `/_admin_removeplayer <user>`

Remove a player from the next session.

Adding someone as a player or Storyteller moves them out of the other list, so the same person cannot appear in both lists.

### `/_admin_clearschedule`

Clear the next session's schedule, Storytellers, and confirmed players.

## Game Records

ClockBot supports a manual game-record ledger for tracking completed games. Records are stored separately for each Discord server.

Game dates accept `MM/DD/YYYY` or `MM/DD/YY` format. Two-digit years are interpreted as 20XX. The game number identifies the order in which games were played on that date, beginning with 1.

Player names are entered as comma-separated lists, not Discord user mentions. Each player must appear only once in a game record.

### `/_admin_addnewrecord <gameDate> <gameInt> <goodWin> <goodPlayers> <evilPlayers> [specialWinConditions] [storytellerMistake]`

Add a completed game to the game-record ledger.

- `gameDate`: Date the game was played.
- `gameInt`: Game number for that date (1, 2, 3, etc.).
- `goodWin`: Whether the Good team won.
- `goodPlayers`: Comma-separated names of the Good players.
- `evilPlayers`: Comma-separated names of the Evil players.
- `specialWinConditions`: Optional special win conditions, separated by commas. Use `None` if there are none.
- `storytellerMistake`: Whether a Storyteller mistake affected the result. Defaults to `false`.

Both teams must have at least one player. Player names must be unique within the record. A record cannot be added if one already exists for the same date and game number.

### `/_admin_adjustrecord <gameDate> <gameInt> <goodWin> <goodPlayers> <evilPlayers> [specialWinConditions] [storytellerMistake]`

Update an existing game record.

The parameters have the same meanings and validation rules as `/_admin_addnewrecord`. The specified date and game number must already exist.

### `/_admin_removerecord <gameDate> <gameInt>`

Remove an existing game record using its date and game number.

---