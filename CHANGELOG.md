# ClockBot Changelog

## Version 4.0.0

* Complete rewrite of the bot in C# using .NET 10 and DSharpPlus 5.
* Replaced the legacy Python implementation with the new C# application.
* Updated project dependencies and resolved known security vulnerabilities.
* Improved error handling, nullability, and overall code maintainability.
* Added character autocomplete to the `/role` command for official characters.
* Added the `/playercount` command.
* Redesigned custom script management to use Blood on the Clocktower Script Maker links instead of JSON URLs.
* Added `/_admin_addscript` and `/_admin_removescript` commands for registering and removing custom scripts on individual servers.
* Added `/showallscripts` to display the three official scripts and all custom scripts registered on the server, including their authors.
* Added `/showscript` to display a script's name, author, and Script Maker link.
* Updated official script listings to use Script Maker links and identify The Pandemonium Institute as the author.
* Removed custom script downloading, parsing, and caching. Custom scripts are now stored as registrations only.
* Added `/next` to display the next scheduled session for a Discord server, including its date, time, Storytellers, assigned scripts, and confirmed players.
  * Added `/_admin_updateschedule` to update the scheduled session date and time.
  * Added `/_admin_addstoryteller` and `/_admin_removestoryteller` to manage the next session's Storytellers and script assignments.
  * Added `/_admin_addplayer` and `/_admin_removeplayer` to manage confirmed players for the next session.
  * Added `/_admin_clearschedule` to clear the next session's schedule and attendance lists.
  * Added script links to the `/next` output.
* Added a game-record system to track completed games, including outcomes, player lists, special win conditions, and Storyteller mistakes.
  * Added `/_admin_addnewrecord` to register completed games.
  * Added `/_admin_adjustrecord` to update existing game records.
  * Added `/_admin_removerecord` to remove game records.
  * Added `/record` to display game-record statistics, including Good and Evil wins, special win condition totals, Storyteller mistake wins, and player winstreaks.
* Added automatic script emoji reactions to new messages containing recognized script names and abbreviations. Supports Trouble Brewing (`tb`), Bad Moon Rising (`bmr`), and Sects & Violets (`s&v`), including the phrase `sex and violence`.
* Improved command authorization for Administrator and Town-specific Storyteller commands.
* Made most Discord-game commands hidden while updating.

# Bot on the Clocktower Changelog

## Version 3.0.0

* Brand new version of the bot rewritten from scratch in C# using DSharpPlus

## Version 2.0.1

* Fix crash when doing the `!character` command with no custom scripts registered

## Version 2.0.0

* **New feature:** `!voteTimer 5 minutes` to start a countdown timer that will perform the `!vote` command after 5 minutes.</br>Times can range from 15 seconds to 20 minutes.</br>Also has corresponding `!stopVoteTimer` command to cancel the timer, as well as shortcuts `!vt` and `!svt`.
* **New feature:** The bot can now look up characters with the `!character` command.</br>For custom characters, this requires some setup:</br>`!addScript <json url>` adds a custom script to the list of scripts the bot knows about on this server.
* Added `!setChatChannel <chat channel name>` command to support `!voteTimer`.
* The bot will now announce notable new versions (at our discretion, not every minor tiny change) to all registered servers

## Version 1.1.0

* The bot no longer **requires** the Night category. Run `!help` for `createTown` or `addTown` for details.

## Version 1.0.4

* Improved `!townInfo` output when used in an unrecognized channel
* Fixed exception when `!removeTown` is run with no params
* Optional MONGO_DB to allow for Dev DB separate from Prod

## Version 1.0.3

* Improved `!removeTown` error messages and made it flexible - either run in the control channel, or name the town
* Fixed index out of range in `!destroyTown`
* Fixed exception when `!addTown` is passed no parameters

## Version 1.0.2

* Fix bug in `!addTown` that would silently fail

## Version 1.0.1

* Cleaned up response messages for consistency and clarity

## Version 1.0.0

* Initial version with Setup and Gameplay command sets; see README.md for details

---
