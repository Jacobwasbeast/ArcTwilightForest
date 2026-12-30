using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class TowerBlocks
{
    private const float CrackedShare = 0.1f;
    private const float MossyShare = 0.2f;
    private const float InfestedShare = 0.225f;

    private static readonly BlockState s_cracked = Find("cracked_towerwood");
    private static readonly BlockState s_mossy = Find("mossy_towerwood");
    private static readonly BlockState s_infested = Find("infested_towerwood");

    internal static BlockState Towerwood { get; } = Find("towerwood");
    internal static BlockState Encased { get; } = Find("encased_towerwood");
    internal static BlockState Vanishing { get; } = Find("unbreakable_vanishing_block");
    internal static BlockState Reappearing { get; } = Find("reappearing_block");
    internal static BlockState Locked { get; } = Find("locked_vanishing_block");
    internal static BlockState Builder { get; } = Find("carminite_builder");
    internal static BlockState Antibuilder { get; } = Find("antibuilder");
    internal static BlockState Reactor { get; } = Find("carminite_reactor");
    internal static BlockState GhastTrap { get; } = Find("ghast_trap");
    internal static BlockState Fence => GameBlocks.OakFence.DefaultBlockState;
    internal static BlockState Lamp => GameBlocks.RedstoneLamp.DefaultBlockState;
    internal static BlockState Wire => GameBlocks.RedstoneWire.DefaultBlockState;
    internal static BlockState Plate => GameBlocks.OakPressurePlate.DefaultBlockState;
    internal static BlockState Air => GameBlocks.Air.DefaultBlockState;

    internal static BlockState TopSlab =>
        GameBlocks.SpruceSlab.DefaultBlockState.SetValue(HalfSlabBlock.Type, HalfSlabBlock.Top);

    internal static BlockState MakeStair(Direction facing, bool isUpsideDown = false) =>
        Fittings.MakeStair(GameBlocks.SpruceStairs, facing, isUpsideDown);

    internal static BlockState PickWall(Random random)
    {
        float roll = random.NextFloat();
        if (roll < CrackedShare)
            return s_cracked;
        if (roll < MossyShare)
            return s_mossy;
        return roll < InfestedShare ? s_infested : Towerwood;
    }

    private static BlockState Find(string name) => TwilightRegistry.FindBlock(name).DefaultBlockState;
}
