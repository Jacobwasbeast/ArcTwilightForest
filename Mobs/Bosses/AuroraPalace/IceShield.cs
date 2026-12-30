using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Bosses.AuroraPalace;

public sealed class IceShield : MultiEntityMobPart
{
    private const float Size = 0.75f;
    private const double Core = -0.2;

    internal IceShield(SnowQueen queen) : base(queen, "ice", Size, Size)
    {
    }

    public override bool IsPickable() => true;

    public override bool DisplayFireAnimation() => false;

    internal bool Touches(Entity entity) => BoundingBox.Grow(Core, Core, Core).Intersects(entity.BoundingBox);

    internal void Advance(double x, double y, double z)
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        ++TickCount;
        ClearFire();
        SetPos(x, y, z);
    }
}
