using ConsolesForever.Blocks.BlockEntities;

namespace ArcTwilightForest.Threads;

public sealed class RedThreadEntity : BlockEntity
{
    public override ulong GetType() => TwilightThreads.ThreadType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new RedThreadEntity();
        Clone(copy);
        return copy;
    }
}
