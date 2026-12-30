using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

internal sealed class SwungBlock
{
    private const double Fall = 0.04;
    private const double Reach = 0.2;
    private const double Radius = Size / 2.0;

    internal const double Size = 0.75;

    private double _speed;

    internal Vector3d Position { get; private set; }
    internal Vector3d OldPosition { get; private set; }
    internal bool IsGrounded { get; private set; }

    internal void Move(Vector3d position)
    {
        OldPosition = Position;
        Position = position;
    }

    internal void Drop(Level level)
    {
        OldPosition = Position;
        if (IsGrounded)
            return;
        _speed -= Fall;
        HitResult ground = level.Clip(Vec3.NewTemp(Position.X, Position.Y, Position.Z),
            Vec3.NewTemp(Position.X, Position.Y + _speed, Position.Z));
        IsGrounded = ground is { Entity: null };
        Position = IsGrounded
            ? new Vector3d(Position.X, ground.Location.Y, Position.Z)
            : Position + new Vector3d(0.0, _speed, 0.0);
    }

    internal AABB GetStrikeBox() => AABB.NewTemp(Position.X - Radius - Reach, Position.Y, Position.Z - Radius - Reach,
        Position.X + Radius + Reach, Position.Y + Size, Position.Z + Radius + Reach);

    internal bool IsInWall(Level level)
    {
        var pos = new BlockPos(Position.X, Position.Y + Radius, Position.Z);
        return level.GetBlockState(pos).IsSolidRender();
    }
}
