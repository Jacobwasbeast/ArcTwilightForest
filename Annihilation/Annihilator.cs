using Arc.Api.Event.Player;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Castle;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Annihilation;

internal static class Annihilator
{
    private const float ToughestBlast = 8.0f;
    private const int SparkCount = 27;
    private const double SparkSpread = 0.25;
    private const double SparkSpeed = 0.2;
    private const float Volume = 0.125f;

    private static readonly Tag<Block> s_included =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":annihilation_inclusions"));

    internal static bool TryRemove(Player player, BlockPos pos)
    {
        Level level = player.Level;
        BlockState state = level.GetBlockState(pos);
        if (!player.Abilities.MayBuild || !IsRemovable(level, pos, state) ||
            !PlayerBlockBreakEvents.Before.Invoker()(level, player, pos, state, level.GetBlockEntity(pos)))
            return false;
        level.RemoveBlock(pos);
        level.PlaySound(null, pos, TwilightSounds.BlockAnnihilated, SoundSource.Blocks, Volume,
            level.Random.NextFloat() * 0.25f + 0.75f, TwilightSounds.Range);
        level.SendParticles(TwilightCastle.Annihilate, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SparkCount, SparkSpread,
            SparkSpread, SparkSpread, SparkSpeed, System.Array.Empty<int>());
        return true;
    }

    private static bool IsRemovable(Level level, BlockPos pos, BlockState state) =>
        s_included.Contains(state.GetBlock()) ||
        state.GetBlock().GetExplosionResistance(null) < ToughestBlast && state.GetDestroySpeed(level, pos) >= 0.0f;
}
