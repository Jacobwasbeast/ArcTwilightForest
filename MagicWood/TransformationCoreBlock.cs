using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.MagicWood;

public sealed class TransformationCoreBlock : LogCoreBlock
{
    private const int Tries = 16;
    private const float Volume = 0.1f;
    private const float HighestPitch = 2.0f;

    internal TransformationCoreBlock(MaterialColor heart, MaterialColor bark) : base(heart, bark)
    {
    }

    protected override void Work(Level level, BlockPos pos, Random random)
    {
        level.PlaySound(null, pos, TwilightSounds.TransformationCore, SoundSource.Blocks, Volume,
            random.NextFloat() * HighestPitch, TwilightSounds.Range);
        for (int i = 0; i < Tries; ++i)
        {
            BlockPos picked = PickNear(pos, random);
            var changed = new BlockPos(picked.X, pos.Y, picked.Z);
            if (changed.DistSqr(pos) > Range * Range || !BiomeChange.Enchant(level, changed))
                continue;
            CoreSparks.ShowTransformed(level, changed, random);
            return;
        }
    }
}
