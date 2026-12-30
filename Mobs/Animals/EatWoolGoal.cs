using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Animals;

internal sealed class EatWoolGoal : Goal
{
    private const double Range = 16.0;
    private const double Bite = 6.25;
    private const float Turn = 20.0f;

    private readonly QuestRam _ram;
    private ItemEntity _wool;

    internal EatWoolGoal(QuestRam ram)
    {
        _ram = ram;
        SetRequiredControlFlags(3);
    }

    public override string GetName() => "EatWool";

    public override bool CanUse()
    {
        _wool = null;
        double nearest = double.MaxValue;
        foreach (Entity entity in _ram.Level.GetEntitiesOfClass(typeof(ItemEntity),
                     _ram.BoundingBox.Grow(Range, Range, Range)))
        {
            var item = (ItemEntity)entity;
            double distance = _ram.DistanceToSqr(item);
            if (distance >= nearest || (!item.OnGround && !item.IsInWater()) || !item.IsAlive() ||
                !_ram.Wants(item.GetItem()) || !_ram.CanSee(item))
                continue;
            nearest = distance;
            _wool = item;
        }

        return _wool != null;
    }

    public override bool CanContinueToUse() =>
        _ram.IsAlive() && !_ram.GetNavigation().IsDone() && _wool != null && _wool.IsAlive() &&
        _ram.Wants(_wool.GetItem());

    public override void Start()
    {
        _ram.GetNavigation().Stop();
        LookAtWool();
        _ram.GetNavigation().MoveTo(_wool, 1.0);
    }

    public override void Tick()
    {
        if (!_ram.Wants(_wool.GetItem()))
            return;
        LookAtWool();
        if (_ram.DistanceToSqr(_wool) < Bite && _ram.TryAccept(_wool.GetItem()))
            _wool.Remove();
    }

    private void LookAtWool() =>
        _ram.GetLookControl().SetLookAt(_wool, _ram.GetMaxHeadYRot() + Turn, _ram.GetMaxHeadXRot());
}
