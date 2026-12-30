using ConsolesForever.Blocks.BlockEntities;

namespace ArcTwilightForest.Trophies;

public sealed class TrophyEntity : BlockEntity
{
    public override ulong GetType() => TwilightTrophies.Type.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TrophyEntity();
        Clone(copy);
        return copy;
    }
}
