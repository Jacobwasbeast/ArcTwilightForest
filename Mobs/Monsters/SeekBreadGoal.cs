using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Monsters;

internal sealed class SeekBreadGoal : Goal
{
    private const double Range = 8.0;
    private const double Speed = 1.2;
    private const int Chance = 10;
    private const float HeadTurn = 10.0f;

    private readonly Kobold _kobold;

    internal SeekBreadGoal(Kobold kobold)
    {
        _kobold = kobold;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "SeekBread";

    public override bool CanUse()
    {
        return !_kobold.IsPanicked && _kobold.GetRandom().NextInt(Chance) == 0 &&
               _kobold.GetMainHandItem().IsEmpty() && FindBread() != null;
    }

    public override void Start() => Approach();

    public override void Tick() => Approach();

    private void Approach()
    {
        if (!_kobold.GetMainHandItem().IsEmpty() || FindBread() is not { } bread)
            return;
        _kobold.GetNavigation().MoveTo(bread, Speed);
        _kobold.GetLookControl().SetLookAt(bread, HeadTurn, _kobold.GetMaxHeadXRot());
    }

    private Entity FindBread() => _kobold.Level.GetEntitiesOfClass(typeof(ItemEntity),
        _kobold.BoundingBox.Grow(Range)).Find(entity => Kobold.IsBread(((ItemEntity)entity).GetItem()));
}
