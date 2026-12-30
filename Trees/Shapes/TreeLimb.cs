using ConsolesForever.Core;

namespace ArcTwilightForest.Trees.Shapes;

internal readonly record struct TreeLimb(BlockPos Start, double Length, double Turn, double Tilt)
{
    internal BlockPos End => At(1.0);

    internal BlockPos At(double part) => TreeAngle.Translate(Start, Length * part, Turn, Tilt);
}
