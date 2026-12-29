using ArcTwilightForest.Gear;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

internal sealed class KnightGuard
{
    private const float Reach = 2.0f;
    private const int StrikeRest = 20;
    private const int LongestGuard = 180;
    private const float Turn = 10.0f;
    private const float Nod = 500.0f;

    private readonly KnightPhantom _knight;
    private int _rest;
    private int _guardTicks;
    private bool _isGuarding;

    internal KnightGuard(KnightPhantom knight) => _knight = knight;

    internal void Tick()
    {
        if (_knight.GetTarget() is not { } target)
            return;
        _knight.LookAt(target, Turn, Nod);
        if (!target.IsAlive())
            return;
        if (_knight.GetSensing().CanSee(target) && _rest-- <= 0 && IsInReach(target))
        {
            _rest = StrikeRest;
            _knight.DoHurtTarget(target);
        }

        if (_isGuarding && _knight.Drill.Formation != KnightFormation.Charge &&
            _knight.GetOffhandItem().GetItem() == TwilightGear.KnightmetalShield)
            _knight.StartUsingItem(InteractionHand.OffHand);
        else
            _knight.StopUsingItem();
        if (_isGuarding)
            _isGuarding = ++_guardTicks <= LongestGuard;
        else
            _isGuarding = --_guardTicks < 0;
    }

    private bool IsInReach(Entity target) =>
        target.DistanceTo(_knight) < Reach && target.BoundingBox.MaxY > _knight.BoundingBox.MinY &&
        target.BoundingBox.MinY < _knight.BoundingBox.MaxY;
}
