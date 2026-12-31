# The Twilight Forest for Arc

The Twilight Forest for Consoles Forever, rebuilt in C# as an ArcLoader mod. The forest, its landmarks, all the bosses
and creatures, the magic trees and the gear are here, and every menu works with a mouse, a controller, touch and split
screen.

This is an unofficial fork. Team Twilight didn't make it and doesn't support it, so please don't take problems with it
to them.

## Getting there

Dig a 2 by 2 pool of water, plant flowers all around it and throw in a diamond.

Beat the bosses in order: some places stay closed until you have a trophy or prize from the one before. The achievements
page shows what comes next.

## Controls

| | Keyboard | Controller | Touch |
| --- | --- | --- | --- |
| Swap hotbar with the traveller's belt | V | Not set | Hotbar, top right |
| Zoom with the goggles (hold) | Z | D-pad up | Magnifier, top right |
| Next map on the item display | X | D-pad down | Map, top right |
| See red thread through walls | Not set | Not set | Spool, top right |

A touch button only shows while you wear what it needs.

You can choose a button for anything marked Not set in the game's controls menu.

## What works differently

- **Colours of the land** change by whole columns, because biomes in this game have no height.
- **Achievements** are goals on one page of the game's own list. Hidden ones stay hidden until you earn them.
- **Darkness** is Blindness, and copper, amethyst and mud recipes use older materials.
- **Shulker boxes** taken apart in the uncrafting table give back what was inside.

## What is missing

- Anything made from blocks newer than Minecraft 1.16.5: the vangrove, cherry and bamboo variants, armour trims,
  powder snow and decorated pots.
- Candle cakes, the Curios slots for charms and the developer commands.
- Links to other mods.

The final castle has no boss yet, as in the original.

## Building

There is no download, so you build it yourself. You need .NET 10 and Arc API 0.75.0 or newer.

1. Put `ArcLoader`, `ArcLoaderAPI` and `ConsolesForever` next to the `ArcMods` folder and build each one.
2. Run `dotnet build -c Release` here.
3. Copy `bin/Release/net10.0` into your mods folder.

## License

The code is LGPL 2.1, see [LICENSE](LICENSE). The art is CC BY-NC-SA 4.0, see [ASSET_LICENSE](ASSET_LICENSE). The sounds
and the buildings in `data` belong to Team Twilight, all rights reserved, so don't share a built copy.
