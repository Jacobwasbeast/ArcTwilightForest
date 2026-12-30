using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Progression;

internal sealed class GuardGlow
{
    private const int Life = 60;
    private const float FadeTicks = 20.0f;

    private int _ticksLeft = Life;

    internal GuardGlow(Level level, BoundingBox box)
    {
        Level = level;
        Box = box;
    }

    internal Level Level { get; }
    internal BoundingBox Box { get; }
    internal float Alpha => Math.Min(_ticksLeft / FadeTicks, 1.0f);

    internal bool Covers(Level level, BoundingBox box) => Level == level && Box.X0 == box.X0 && Box.Y0 == box.Y0 &&
        Box.Z0 == box.Z0 && Box.X1 == box.X1 && Box.Y1 == box.Y1 && Box.Z1 == box.Z1;

    internal void Renew() => _ticksLeft = Life;

    internal bool Advance() => --_ticksLeft > 0;
}
