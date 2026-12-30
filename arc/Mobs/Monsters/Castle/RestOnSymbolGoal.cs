using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Castle;

internal sealed class RestOnSymbolGoal : Goal
{
    private const int Chance = 40;
    private const int Reach = 16;
    private const int Rise = 5;
    private const double Rested = 0.1;
    private const double Lost = 100.0;

    private readonly PathfinderMob _mob;
    private BlockPos _symbol;

    internal RestOnSymbolGoal(PathfinderMob mob)
    {
        _mob = mob;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "RestOnSymbol";

    public override bool CanUse() => _mob.GetRandom().NextInt(Chance) == 0 && TryFindSymbol() && GetDistance() > Rested;

    public override bool CanContinueToUse()
    {
        double distance = GetDistance();
        return distance > Rested && distance < Lost;
    }

    public override void Start() => _mob.GetNavigation().MoveTo(_symbol.X, _symbol.Y, _symbol.Z, 1.0);

    public override void Tick()
    {
        if (_mob.GetNavigation().IsDone())
            _mob.GetMoveControl().SetWantedPosition(_symbol.X + 0.5, _symbol.Y, _symbol.Z + 0.5, 1.0);
    }

    private bool TryFindSymbol()
    {
        var here = new BlockPos(_mob);
        foreach (BlockPos pos in BlockBox.Each(here.Offset(-Reach, -Rise, -Reach), here.Offset(Reach, Rise, Reach)))
        {
            if (!IsSymbol(pos))
                continue;
            _symbol = pos;
            return true;
        }

        return false;
    }

    private bool IsSymbol(BlockPos pos)
    {
        Level level = _mob.Level;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            BlockPos next = pos.Relative(side);
            if (!level.HasChunkAt(next) || level.GetBlock(next) != Blocks.RedstoneWire)
                return false;
        }

        return level.IsEmptyBlock(pos);
    }

    private double GetDistance() => Math.Sqrt(_mob.DistanceToSqr(_symbol.X + 0.5, _symbol.Y, _symbol.Z + 0.5));
}
