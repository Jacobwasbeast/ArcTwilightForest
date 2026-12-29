using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

internal sealed class HideInTowerwoodGoal : RandomStrollGoal
{
    private const int StrollChance = 10;
    private const int LookChance = 10;
    private const int BurrowChance = 5;

    private BlockPos? _wood;

    internal HideInTowerwoodGoal(PathfinderMob mob) : base(mob, 1.0, StrollChance) => SetRequiredControlFlags(1);

    public override string GetName() => "HideInTowerwood";

    public override bool CanUse()
    {
        _wood = null;
        if (Mob.GetTarget() != null || !Mob.GetNavigation().IsDone())
            return false;
        Random random = Mob.GetRandom();
        if (random.NextInt(LookChance) == 0 && Griefing.IsAllowed(Mob.Level))
        {
            BlockPos beside = new BlockPos(Mob.X, Mob.Y + 0.5, Mob.Z).Relative(Direction.GetRandomDirection(random));
            if (IsHome(beside))
            {
                _wood = beside;
                return true;
            }
        }

        return base.CanUse();
    }

    public override bool CanContinueToUse() => _wood == null && base.CanContinueToUse();

    public override void Start()
    {
        if (_wood is not { } wood)
        {
            base.Start();
            return;
        }

        if (!IsHome(wood) || Mob.GetRandom().NextInt(BurrowChance) != 0)
            return;
        Mob.Level.SetBlockAndUpdate(wood, TowerMonsters.InfestedTowerwood.DefaultBlockState);
        Mob.SpawnAnim();
        Mob.Remove();
    }

    private bool IsHome(BlockPos pos) => Mob.Level.GetBlock(pos) == TowerMonsters.Towerwood;
}
