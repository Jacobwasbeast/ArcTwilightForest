using System;
using ArcTwilightForest.Castle;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Castle;

public sealed class RovingCube : ForestMonster
{
    private const double Health = 10.0;
    private const double Pace = 0.23;
    private const double Attack = 5.0;
    private const int Sparks = 3;
    private const double SparkSpread = 2.0;
    private const double SparkDrop = 0.25;

    public RovingCube(Level level) : base(level)
    {
    }

    internal override MobKind Kind => CastleMonsters.RovingCube;

    public override void RegisterGoals() => GoalSelector.AddGoal(0, new RestOnSymbolGoal(this), true);

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override void AiStep()
    {
        base.AiStep();
        if (!Level.IsClientSide)
            return;
        for (int i = 0; i < Sparks; ++i)
            Level.AddParticle(TwilightCastle.Annihilate, XOld + Scatter(),
                YOld + GetEyeHeight() - SparkDrop + Scatter(), ZOld + Scatter(), 0.0, 0.0, 0.0, Array.Empty<int>());
    }

    private double Scatter() => (Random.NextFloat() - Random.NextFloat()) * SparkSpread;
}
