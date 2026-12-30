using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Magnets;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.MagicWood;

public sealed class MiningCoreBlock : LogCoreBlock
{
    private const float Volume = 0.1f;

    private static readonly Tag<Block> s_ignored =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":mining_tree_excluded"));

    internal MiningCoreBlock(MaterialColor heart, MaterialColor bark) : base(heart, bark)
    {
    }

    protected override void Work(Level level, BlockPos pos, Random random)
    {
        List<BlockPos> moved = OreVeins.Pull(level, pos, PickNear(pos, random), s_ignored);
        if (moved.Count == 0)
            return;
        foreach (BlockPos ore in moved)
            CoreSparks.ShowOre(level, ore, random);
        level.PlaySound(null, pos, TwilightSounds.MagnetGrab, SoundSource.Blocks, Volume, 1.0f, TwilightSounds.Range);
    }
}
