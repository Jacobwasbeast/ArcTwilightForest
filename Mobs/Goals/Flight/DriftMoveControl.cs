using System;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals.Flight;

internal sealed class DriftMoveControl : MoveControl
{
    private const double Push = 0.1;
    private const int ShortestDelay = 2;
    private const int DelaySpread = 5;

    private int _delay;

    internal DriftMoveControl(Mob mob) : base(mob)
    {
    }

    public override void Tick()
    {
        if (Operation != MoveControlOperation.MoveTo || _delay-- > 0)
            return;
        _delay += Mob.GetRandom().NextInt(DelaySpread) + ShortestDelay;
        double x = WantedX - Mob.X;
        double y = WantedY - Mob.Y;
        double z = WantedZ - Mob.Z;
        double distance = Math.Sqrt(x * x + y * y + z * z);
        if (distance <= 0.0)
            return;
        double push = Push * SpeedModifier / distance;
        Mob.Xd += x * push;
        Mob.Yd += y * push;
        Mob.Zd += z * push;
    }
}
