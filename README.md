# Juragan Baju Simulator

A portfolio showcase by **Mahran (Kangbochil)** (GitHub: [mhrn1234](https://github.com/mhrn1234)), game designer and product owner.

A mobile fashion-retail tycoon game for Android. You start with a street clothes stall and grow it into a two-floor shophouse store.

**Google Play:** https://play.google.com/store/apps/details?id=com.kangbochil.juraganbaju

This is a public showcase. The game's own repository stays private; this repo holds a summary, a few screenshots and some code samples.

![The shop floor of the two-floor shophouse store](screenshots/ruko-shop-floor.jpg)

## The game

- **What you do:** buy stock (colours and sizes), lay out tables, rails and mannequins, haggle with shoppers, catch shoplifters and read the day report. The shop grows from a street stall (*lapak*) into a two-floor shophouse (*ruko*).
- **Who it is for:** casual mobile players who like shop and tycoon games. It is set in Indonesia, and the game is in Indonesian and English.
- **Status:** live on Google Play. First Play test upload on 26 Nov 2026, first public release 1.0.0 in December 2026, current version 1.2.0 (28 Dec 2026).

## My role

I'm the game designer, product owner, tester and release manager. I didn't write the code by hand. AI coding assistants wrote it, and I directed the work.

- **Game design:** the shop loop, the stall-to-shophouse progression, the shopper types and the rules they follow.
- **Product decisions:** what goes into each version, what waits, and what gets cut. I approve every design, price and piece of player-facing text.
- **Testing:** I play builds on a real Android phone and decide when a build is good enough.
- **Releases:** I sign the builds, run Google Play Console and ship the updates.

My background in retail and process improvement shaped the game's stock, layout and selling mechanics.

## How I work with AI

The code was written with AI coding assistants, mainly Claude Code. About 790 of the 1,144 commits on the private repo's main branch credit Claude as author or co-author. My part is the decisions, the specs and the checking.

- **Written rules first.** A rules file tells the AI the scope, folder layout, naming, which public APIs are frozen, and that every tuning number lives in one balance file with a note on where it comes from.
- **Plan, then build.** Anything bigger than one script starts as a written plan that I approve. Then the AI builds one step at a time, compiling between steps.
- **Independent checks.** An independent AI review found the worst bug of version 1.1 (problem 2 below). Since late December a separate AI session reviews every change, its pictures and its tests before it merges.
- **A mistakes log.** Every bug or wrong assumption goes into a log with what happened, the fix and a rule for next time, and the AI reads it before working.
- **Several sessions in parallel.** One coordinating session hands out work to separate sessions (code, art, QA, release), and only one heavy Unity job runs at a time on my laptop.
- **AI-made assets, labelled.** The app icon and the background music are AI-generated, and a few street textures were made with AI tools. The 3D props are built by Python scripts in Blender. The shopper characters are based on Quaternius's free (CC0) modular character packs.

## Architecture

Unity 6 project, C#. The code sits in four main layers:

| Layer | What it holds |
|---|---|
| `Data` | Data types, the single balance file with every tuning number, and all player-facing text in one place (Indonesian first, English second) |
| `Core` | Plain C# game rules with no Unity types: pricing and money math, demand, levels, the day clock, the store's open/closed state machine, saving and cloud-save merging |
| `Gameplay` | Unity components: shoppers (NavMesh), the shoplifter, fixtures, camera, lighting, sound, and adapters for ads, billing, Play Games and analytics |
| `UI` | uGUI screens: HUD, stock window, sales report, shop list, menus |

- The store's state machine raises one event (`OnStateChanged`) and the other systems subscribe to it.
- Ads, purchases and analytics sit behind small interfaces with fake versions, so the Editor and the tests never call the real services.
- Editor tools build the game scene from code, run economy simulators, and take test pictures at the phone's quality level.
- About 2,100 automated EditMode tests. Most of them run without the Unity engine (see problem 3).

**Tech stack:** Unity 6 (6000.6), URP, C#, uGUI, AI Navigation (NavMesh), Input System, Newtonsoft Json.NET, Unity In-App Purchasing, Google Mobile Ads, Firebase Analytics, Google Play Games Services (sign-in and cloud save), Play In-App Review, Android (IL2CPP, target API 36), Blender with Python scripts, and Unity MCP by AnkleBreaker Studio. Made with AnkleBreaker MCP.

## Technical problems solved

1. **Saves that survive crashes and updates.** A phone can die halfway through a save, and the save format changed 11 times as features were added. Each save writes to a temp file, flushes it to disk, keeps the old save as a backup, and swaps the new file in with a rename. Loading tries the main file, then the backup, then a finished temp file. A file that can't be read is kept aside, never deleted. Each format version has its own migration step, an old-format fixture file and a test that loads it. *Result:* players keep their shops across updates, and a save that can't be read is reported out loud instead of silently starting a new game.

2. **Shophouse purchases vanished on every restart (v1.1.0).** A repair step that runs on every load only kept item ids it knew from the first stage, so it quietly dropped everything bought in the shophouse. No test had saved and reloaded a shophouse save. An independent AI review found it. *Result:* fixed in 1.1.1 within two days, with a save-and-load test of a full late-game save, a one-time in-game gift for affected players, and a new rule: any new kind of id in a save list needs a repair step and a save-and-load test in the same change.

3. **Testing on an 8 GB RAM laptop.** Opening Unity for every test run was too slow and too heavy for my laptop. The game rules are plain C# with no Unity types, so a shell script compiles those folders with the .NET C# compiler and runs the NUnit tests outside Unity. Tests that need the engine are listed and run in Unity's Test Runner. *Result:* quick test runs during development, and a full suite run in Unity before every release build.

4. **Shoppers didn't walk the path the design asked for.** The walking loop through the shophouse was drawn in code and tested, but no shopper actually used it. Shoppers left round the outside wall and queued four deep behind the cashier. I spotted it in the store screenshots. *Result:* shoppers now walk the loop corner by corner, visit the displays in order, enter and leave through the door and pay at two counter spots with no line. New rule: a path or layout that only a test reads is not done.

5. **Test pictures didn't match the phone.** The new indoor lights looked different in two pictures of the same build. Some picture tools rendered at the PC quality level, while the phone uses the mobile level, where URP draws at most 4 extra lights per object and a second directional light lights nothing. *Result:* the shop's lighting and layout picture tools now switch to the phone's quality level first (the remaining tools are being moved over), and lights are only judged from phone-level pictures.

## Screenshots

| | |
|---|---|
| ![Shop floor of the two-floor shophouse store, busy with shoppers](screenshots/ruko-shop-floor.jpg) | ![Second floor of the shophouse: stock room and rooms upstairs](screenshots/ruko-second-floor.jpg) |
| Shophouse shop floor (version 1.1.0, Play store capture) | Shophouse second floor (version 1.1.0, Play store capture) |
| ![A shopper haggles: accept or refuse her offer](screenshots/ruko-haggle.jpg) | ![The street stall with string lights, before opening](screenshots/lapak-street-stall.jpg) |
| Haggling with a shopper (version 1.1.0, Play store capture) | Street stall, new look (merged 29 Dec 2026, not in a released build yet) |

## Code samples

Short, non-sensitive files from the game, in [`code-samples/`](code-samples/). Balance numbers and other tuning values are left out on purpose.

- [`SaveSystem.Excerpt.cs`](code-samples/Core/SaveSystem.Excerpt.cs): the atomic save and the layered recovery on load.
- [`DayClock.cs`](code-samples/Core/DayClock.cs): the in-game clock. It only moves when ticked, so it pauses by itself when the app loses focus.
- [`TapGuard.cs`](code-samples/Core/TapGuard.cs) and [`TapGuardTests.cs`](code-samples/Tests/TapGuardTests.cs): stops a double tap from pressing a button on the card that just appeared.

## Rights

The code samples and screenshots are shown for review only. All rights reserved, © 2026 Kang Bo Chil.
