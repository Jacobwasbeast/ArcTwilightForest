using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals.Flight;

internal static class FreeFlight
{
    private const float AirFriction = 0.91f;
    private const float Push = 0.02f;
    private const float GroundPush = 0.1f;
    private const float FrictionScale = 0.16277136f;
    private const double WaterDrag = 0.8;
    private const double LavaDrag = 0.5;
    private const float LongestStride = 1.0f;
    private const float StrideScale = 4.0f;
    private const float StrideChange = 0.4f;

    internal static void Travel(Mob mob, float xxa, float yya, float zza)
    {
        float push = Push;
        double drag = AirFriction;
        if (mob.IsInWater())
            drag = WaterDrag;
        else if (mob.IsInLava())
            drag = LavaDrag;
        else if (mob.OnGround)
        {
            float friction = GetGroundFriction(mob) * AirFriction;
            push = GroundPush * FrictionScale / (friction * friction * friction);
            drag = friction;
        }

        mob.MoveRelative(xxa, yya, zza, push);
        mob.Move(MoverType.Self, mob.Xd, mob.Yd, mob.Zd, false);
        mob.Xd *= drag;
        mob.Yd *= drag;
        mob.Zd *= drag;
        Animate(mob);
    }

    private static float GetGroundFriction(Mob mob)
    {
        var below = new BlockPos(mob.X, mob.BoundingBox.MinY - 1.0, mob.Z);
        BlockState ground = mob.Level.GetBlockState(below);
        return ground.GetBlock().GetFriction(ground, mob.Level, below);
    }

    private static void Animate(Mob mob)
    {
        double x = mob.X - mob.Xo;
        double z = mob.Z - mob.Zo;
        float stride = Math.Min((float)Math.Sqrt(x * x + z * z) * StrideScale, LongestStride);
        mob.AnimationSpeedOld = mob.AnimationSpeed;
        mob.AnimationSpeed += (stride - mob.AnimationSpeed) * StrideChange;
        mob.AnimationPosition += mob.AnimationSpeed;
    }
}
