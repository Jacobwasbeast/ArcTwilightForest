using System;
using ArcTwilightForest.Building;
using ArcTwilightForest.Ironwork;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Ropes;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class RoomFurnisher
{
    private const string Rope = "rope";
    private const string Chain = "chain";
    private const string Pedestal = "pedestal";
    private const string Below = "below";
    private const string AnyCount = "1-3";
    private const string AnyTurn = "0+15";
    private const string AnyLength = "1-2";
    private const string MinecraftSpace = "minecraft:";
    private const string TwilightSpace = "twilightforest:";
    private const char Then = '>';
    private const char Chance = '%';
    private const char Toward = '@';
    private const char Or = '|';
    private const char With = ':';
    private const char Dot = '.';
    private const int MostCauldronWater = 3;
    private const int PlainCandleOdds = 4;

    internal static bool IsHanging(string marker) =>
        marker.StartsWith(Rope, StringComparison.Ordinal) || marker.StartsWith(Chain, StringComparison.Ordinal);

    internal static void Furnish(PieceCanvas canvas, string marker, BlockPos pos, Rotation rotation)
    {
        int cut = marker.IndexOf(Then);
        if (cut >= 0)
            pos = Mount(canvas, marker[..cut], pos);
        string[] choices = marker[(cut + 1)..].Split(Toward);
        Direction facing = choices.Length == 1 ? Direction.South : Direction.ByName(choices[1]);
        string[] things = choices[0].Split(Or);
        canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
        Put(new FurnitureSpot(canvas, pos, rotation.Rotate(facing)),
            things[canvas.Random.NextInt(things.Length)].Split(With));
    }

    private static BlockPos Mount(PieceCanvas canvas, string mount, BlockPos pos)
    {
        switch (mount)
        {
            case Pedestal:
                canvas.Put(TwilightRegistry.FindBlock("twisted_stone_pillar").DefaultBlockState, pos);
                return pos.Above();
            case Below:
                return pos.Below();
        }

        BlockState binding = mount.StartsWith(Rope, StringComparison.Ordinal)
            ? TwilightRopes.Rope.DefaultBlockState
            : GameBlocks.Chain.DefaultBlockState;
        string length = mount[(mount.IndexOf(Chance) + 1)..];
        int count = FurnitureRolls.RollCount(IsHanging(length) ? AnyLength : length, canvas.Random);
        for (int i = 0; i < count; ++i)
            canvas.Put(binding, pos.Below(i));
        return pos.Below(count);
    }

    private static void Put(FurnitureSpot spot, string[] thing)
    {
        string name = thing[0];
        switch (name)
        {
            case "air":
                break;
            case "canopy_shelf":
            case "canopy_bookshelf":
                spot.Put(TwilightMasonry.CanopyShelf.DefaultBlockState);
                break;
            case "canopy_slab":
            case "canopy_stairs":
            case "terrorcotta_arcs":
                spot.Put(TwilightRegistry.FindBlock(name).DefaultBlockState);
                break;
            case "mason_jar":
                RoomStorage.PutJar(spot, thing[1], Get(thing, 2, "0"));
                break;
            case "chest":
                RoomStorage.PutChest(spot, thing[1]);
                break;
            case "chiseled_canopy_shelf":
                RoomStorage.PutShelf(spot);
                break;
            case "brewing_stand":
                RoomStorage.PutBrewingStand(spot);
                break;
            case "water_cauldron":
                spot.Put(GameBlocks.Cauldron.DefaultBlockState.SetValue(CauldronBlock.Level,
                    Math.Min(RollCount(spot, thing), MostCauldronWater)));
                break;
            case "sinister_spawner":
                RoomDangers.PutSpawner(spot, thing);
                break;
            case "lectern":
                RoomDangers.PutLectern(spot);
                break;
            case "zombie_trap":
                RoomDangers.PutZombieTrap(spot);
                break;
            case "wrought_iron_post":
                spot.Put(TwilightIronwork.Fence.DefaultBlockState);
                break;
            case "empty_lectern":
                spot.PutTurned(GameBlocks.Lectern.DefaultBlockState);
                break;
            case "candled_lectern":
                if (spot.Random.NextInt(PlainCandleOdds) != 0)
                    RoomLights.PutCandles(spot.Above, RoomLights.PlainCandle, RollCount(spot, thing));
                else
                    PutSkullCandles(spot.Above, RoomLights.Skeleton, thing);
                spot.PutTurned(GameBlocks.Lectern.DefaultBlockState);
                break;
            case "skeleton_candle":
                PutSkullCandles(spot, RoomLights.Skeleton, thing);
                break;
            case "zombie_candle":
                PutSkullCandles(spot, RoomLights.Zombie, thing);
                break;
            case "skeleton_skull":
                RoomLights.PutSkull(spot, RoomLights.Skeleton, RollTurn(spot, thing, 1));
                break;
            case "zombie_head":
                RoomLights.PutSkull(spot, RoomLights.Zombie, RollTurn(spot, thing, 1));
                break;
            case "candles":
                RoomLights.PutCandles(spot, RoomLights.PlainCandle, RollCount(spot, thing));
                break;
            default:
                if (name.EndsWith(RoomLights.PlainCandle, StringComparison.Ordinal))
                    RoomLights.PutCandles(spot, name, RollCount(spot, thing));
                else
                    spot.PutTurned(NamedBlocks.Get(FindName(name)));
                break;
        }
    }

    private static string FindName(string label)
    {
        int dot = label.IndexOf(Dot);
        return dot < 0 ? MinecraftSpace + label : TwilightSpace + label[(dot + 1)..];
    }

    private static void PutSkullCandles(FurnitureSpot spot, int skull, string[] thing)
    {
        int count = RollCount(spot, thing);
        RoomLights.PutSkullCandles(spot, skull, count, RollTurn(spot, thing, 2));
    }

    private static int RollCount(FurnitureSpot spot, string[] thing) =>
        FurnitureRolls.RollCount(Get(thing, 1, AnyCount), spot.Random);

    private static int RollTurn(FurnitureSpot spot, string[] thing, int place) =>
        FurnitureRolls.RollTurn(Get(thing, place, AnyTurn), spot.Random);

    private static string Get(string[] thing, int place, string fallback) =>
        thing.Length > place ? thing[place] : fallback;
}
