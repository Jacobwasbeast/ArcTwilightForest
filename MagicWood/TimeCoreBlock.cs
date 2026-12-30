using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.MagicWood;

public sealed class TimeCoreBlock : LogCoreBlock
{
    private const int BlocksPerSecond = 480;
    private const float Volume = 0.35f;
    private const float Pitch = 0.5f;

    private static readonly Tag<Block> s_timeless =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":time_core_excluded"));

    internal TimeCoreBlock(MaterialColor heart, MaterialColor bark) : base(heart, bark)
    {
    }

    protected override void Work(Level level, BlockPos pos, Random random)
    {
        level.PlaySound(null, pos, TwilightSounds.TimeCore, SoundSource.Blocks, Volume, Pitch, TwilightSounds.Range);
        for (int i = 0; i < BlocksPerSecond; ++i)
        {
            BlockPos hurried = PickNear(pos, random);
            BlockState state = level.GetBlockState(hurried);
            if (state.GetMaterial() == Material.Air || s_timeless.Contains(state.GetBlock()) ||
                !Hurry(level, hurried, state, random))
                continue;
            double top = state.GetBlock().GetShape(state, level, hurried).MaxY;
            CoreSparks.ShowTime(level, hurried.X + 0.5, hurried.Y + top, hurried.Z + 0.5);
        }
    }

    private static bool Hurry(Level level, BlockPos pos, BlockState state, Random random)
    {
        bool hurried = state.GetBlock().IsTicking();
        if (hurried)
            state.GetBlock().RandomTick(level, pos, state, random);
        if (level.GetBlockEntity(pos) is not ITickable machine)
            return hurried;
        machine.Tick();
        return true;
    }
}
