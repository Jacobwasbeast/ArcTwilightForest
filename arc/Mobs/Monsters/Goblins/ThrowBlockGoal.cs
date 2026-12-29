using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

internal sealed class ThrowBlockGoal : Goal
{
    private const double Range = 42.0;
    private const int Chance = 56;
    private const int ShortestCooldown = 100;
    private const int CooldownSpread = 100;

    private readonly BlockChainGoblin _goblin;
    private int _cooldown;

    internal ThrowBlockGoal(BlockChainGoblin goblin)
    {
        _goblin = goblin;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "ThrowBlock";

    public override bool CanUse()
    {
        LivingEntity target = _goblin.GetTarget();
        if (target != null && _goblin.DistanceToSqr(target) <= Range && _cooldown <= 0)
            return _goblin.GetSensing().CanSee(target) && _goblin.GetRandom().NextInt(Chance) == 0;
        --_cooldown;
        return false;
    }

    public override bool CanContinueToUse() => _goblin.ThrowLength > 0.0f;

    public override void Start()
    {
        _goblin.IsThrowing = true;
        _cooldown = ShortestCooldown + _goblin.GetRandom().NextInt(CooldownSpread);
    }
}
