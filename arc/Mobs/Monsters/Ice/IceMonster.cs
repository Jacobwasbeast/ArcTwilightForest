using System;
using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Ice;

public abstract class IceMonster : ForestMonster
{
    private const double Drift = 0.6;
    private const float FlakeWidth = 0.3f;
    private const float FlakeHeight = 0.5f;
    private const int Flakes = 3;
    private const int PuffChance = 4;
    private const double PuffSpeed = 0.1;
    private const float MeltingPoint = 1.0f;
    private const int MeltTicks = 20;

    protected IceMonster(Level level) : base(level)
    {
    }

    private bool IsMelting
    {
        get
        {
            var pos = new BlockPos(this);
            return Level.GetBiome(pos).GetTemperature(pos) > MeltingPoint;
        }
    }

    public override void AiStep()
    {
        if (!OnGround && Yd < 0.0)
            Yd *= Drift;
        base.AiStep();
        if (Level.IsClientSide && IsAlive())
            Snow(Flakes);
        else if (TickCount % MeltTicks == 0 && IsMelting)
            Hurt(DamageSource.OnFire, 1.0f);
    }

    public override bool CanRide(Entity vehicle) => false;

    protected void AddCommonGoals(Goal attack)
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, attack, true);
        CommonGoals.AddIdling(this, 2, 3);
        CommonGoals.AddHunting(this);
    }

    protected void Snow(int flakes)
    {
        bool isMelting = IsMelting;
        for (int i = 0; i < flakes; ++i)
        {
            double x = Xo + Scatter(FlakeWidth);
            double y = Yo + GetEyeHeight() + Scatter(FlakeHeight);
            double z = Zo + Scatter(FlakeWidth);
            Show(IceMonsters.Flake, x, y, z, 0.0);
            if (!isMelting)
                continue;
            if (Random.NextInt(PuffChance) == 0)
                Show(ParticleType.ParticleExplode, x, y, z, PuffSpeed);
            if (Random.NextBoolean())
                Show(ParticleType.ParticleDripWater, x, y, z, 0.0);
        }
    }

    private float Scatter(float spread) => (Random.NextFloat() - Random.NextFloat()) * spread;

    private void Show(ParticleType particle, double x, double y, double z, double lift) =>
        Level.AddParticle(particle, x, y, z, 0.0, lift, 0.0, Array.Empty<int>());
}
