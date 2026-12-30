using System.Collections.Generic;
using System.Globalization;
using ArcTwilightForest.Ironwork;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Mobs.Monsters.Tome;
using ArcTwilightForest.Spawners;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using GameItems = ConsolesForever.Items.Items;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class RoomDangers
{
    private const char Separator = ',';
    private const int DefaultRange = 4;
    private const int MobOdds = 10;
    private const int DirectionCount = 4;

    private static readonly Dictionary<string, ulong> s_mobs = new()
    {
        { "skeleton", EntityType.Skeleton },
        { "zombie", EntityType.Zombie },
        { "cave_spider", EntityType.CaveSpider },
        { "swarm_spider", TwilightMonsters.SwarmSpider.GameType }
    };

    internal static void PutSpawner(FurnitureSpot spot, string[] thing)
    {
        spot.Put(TwilightSpawners.Sinister.DefaultBlockState);
        if (spot.Canvas.Level.GetBlockEntity(spot.Pos) is not SinisterSpawnerEntity spawner)
            return;
        ulong mob = thing.Length > 1 && thing[1].Length > 0 ? PickNamed(thing[1], spot.Random) : PickAny(spot.Random);
        int range = ReadNumber(thing, 2, DefaultRange);
        spawner.Prepare(mob, range, ReadNumber(thing, 3, range));
    }

    internal static void PutLectern(FurnitureSpot spot)
    {
        BlockState lectern = GameBlocks.Lectern.DefaultBlockState;
        bool isMimic = spot.Random.NextBoolean();
        spot.PutTurned(isMimic ? lectern : lectern.SetValue(LecternBlock.HasBook, true));
        Level level = spot.Canvas.Level;
        if (isMimic)
            TomeMonsters.Place(level, spot.Pos);
        else if (level.GetBlockEntity(spot.Pos) is LecternBlockEntity holder)
            holder.SetBook(new ItemInstance(GameItems.WritableBook));
    }

    internal static void PutZombieTrap(FurnitureSpot spot)
    {
        PieceCanvas canvas = spot.Canvas;
        WroughtIronFenceBlock fence = TwilightIronwork.Fence;
        spot.Put(fence.SetCapped(fence.DefaultBlockState, canvas.Level.IsEmptyBlock(spot.Pos.Above())));
        int first = spot.Random.NextInt(DirectionCount);
        for (int i = 0; i < DirectionCount; ++i)
        {
            BlockPos beside = spot.Pos.Relative(Direction.From2DDataValue(first + i & DirectionCount - 1));
            if (!canvas.Clip.IsInside(beside))
                continue;
            LeashedGuards.Place(canvas.Level, spot.Pos, beside.Below());
            return;
        }
    }

    private static ulong PickNamed(string names, Random random)
    {
        string[] mobs = names.Split(Separator);
        return s_mobs[mobs[random.NextInt(mobs.Length)]];
    }

    private static ulong PickAny(Random random) => random.NextInt(MobOdds) switch
    {
        >= 7 => EntityType.Skeleton,
        6 => EntityType.Spider,
        5 => EntityType.CaveSpider,
        4 => TwilightMonsters.HedgeSpider.GameType,
        3 => TwilightMonsters.SwarmSpider.GameType,
        _ => EntityType.Zombie
    };

    private static int ReadNumber(string[] thing, int place, int fallback) =>
        thing.Length > place ? int.Parse(thing[place], CultureInfo.InvariantCulture) : fallback;
}
