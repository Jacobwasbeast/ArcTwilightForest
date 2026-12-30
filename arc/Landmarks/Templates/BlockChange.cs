using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Templates;

internal abstract class BlockChange
{
    internal abstract BlockState Change(Level level, BlockPos pos, BlockState state);

    internal virtual void Adjust(BlockPos pos, CompoundTag data)
    {
    }

    protected static Random MakeRandom(BlockPos pos, int salt) =>
        new(new Random(Mth.GetSeed(pos.X, pos.Y, pos.Z)).NextLong() * salt);
}
