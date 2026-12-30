using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Critters;

public sealed class MoonwormBlockEntity : CritterBlockEntity
{
    internal WormCrawl Crawl { get; } = new();

    public override ulong GetType() => TwilightCritters.MoonwormType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new MoonwormBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override void Animate(Random random) => Crawl.Tick(random);
}
