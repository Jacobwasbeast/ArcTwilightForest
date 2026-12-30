using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Mobs.Monsters;

internal sealed class RedcapPlantTntGoal : RedcapGoal
{
    private const double Reach = 25.0;
    private const double LitRange = 8.0;
    private const int Range = 5;

    internal RedcapPlantTntGoal(Redcap redcap) : base(redcap)
    {
    }

    public override string GetName() => "RedcapPlantTnt";

    public override bool CanUse()
    {
        return Redcap.Tnt > 0 && Redcap.GetTarget() is { } target && Redcap.DistanceToSqr(target) < Reach &&
               !IsWatchedBy(target) && Griefing.IsAllowed(Redcap.Level) && Redcap.Level
                   .GetEntitiesOfClass(typeof(PrimedTnt), Redcap.BoundingBox.Grow(LitRange)).Count == 0 &&
               FindTnt(Range) == null;
    }

    public override void Start()
    {
        var pos = new BlockPos(Redcap);
        Redcap.Hold(Item.ByBlock(Blocks.Tnt));
        if (!Redcap.Level.IsEmptyBlock(pos))
            return;
        --Redcap.Tnt;
        Redcap.PlayAmbientSound();
        Redcap.Level.SetBlockAndUpdate(pos, Blocks.Tnt.DefaultBlockState);
    }

    public override void Stop() => Redcap.HoldPick();
}
