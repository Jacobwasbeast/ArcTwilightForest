using System;
using ConsolesForever.Blocks.BlockEntities;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Critters;

public sealed class FireflyBlockEntity : CritterBlockEntity
{
    private const int SparkOdds = 20;
    private const double Sight = 16.0;

    internal BugTurn Turn { get; } = new();
    internal FireflyGlow Glow { get; } = new();

    public override ulong GetType() => TwilightCritters.FireflyType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new FireflyBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override void Animate(Random random)
    {
        if (random.NextInt(SparkOdds) == 0 &&
            Level.GetNearestPlayer(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, Sight, false, Sight) != null)
            Level.AddParticle(TwilightCritters.Spark, Pos.X + random.NextFloat(), Pos.Y + random.NextFloat(),
                Pos.Z + random.NextFloat(), 0.0, 0.0, 0.0, Array.Empty<int>());
        Turn.Tick(random);
        Glow.Tick(random);
    }
}
