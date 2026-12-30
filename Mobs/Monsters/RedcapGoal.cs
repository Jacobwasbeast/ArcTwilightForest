using System;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Monsters;

internal abstract class RedcapGoal : Goal
{
    private const float QuarterTurn = 90.0f;
    private const float NarrowSight = 60.0f;
    private const float WideSight = 300.0f;

    protected RedcapGoal(Redcap redcap) => Redcap = redcap;

    protected Redcap Redcap { get; }

    protected bool IsWatchedBy(LivingEntity target)
    {
        float angle = (float)Math.Atan2(Redcap.Z - target.Z, Redcap.X - target.X) * Mth.RadToDeg - QuarterTurn;
        float difference = Math.Abs((target.YRot - angle) % 360.0f);
        return difference is < NarrowSight or > WideSight;
    }

    protected BlockPos? FindTnt(int range)
    {
        var center = new BlockPos(Redcap);
        for (int x = -range; x <= range; ++x)
        for (int y = -range; y <= range; ++y)
        for (int z = -range; z <= range; ++z)
        {
            BlockPos pos = center.Offset(x, y, z);
            if (Redcap.Level.GetBlockState(pos).GetBlock() == Blocks.Tnt)
                return pos;
        }

        return null;
    }
}
