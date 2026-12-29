using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Critters;

public abstract class CritterBlockEntity : BlockEntity, ITickable
{
    private const int Sides = 4;
    private const float RightAngle = 90.0f;

    internal float RestingDegrees => new Random(Pos.X * 31 + Pos.Y * 17 + Pos.Z).NextInt(Sides) * RightAngle;

    public sealed override void Tick()
    {
        if (Level.IsClientSide)
            Animate(Level.Random);
    }

    protected abstract void Animate(Random random);
}
