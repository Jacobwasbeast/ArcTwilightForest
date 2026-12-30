using ConsolesForever.Blocks.States;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Landmarks.Templates;

internal static class NamedBlocks
{
    private const string NameTag = "Name";

    internal static BlockState Get(string name)
    {
        var tag = new CompoundTag();
        tag.PutString(NameTag, name);
        return NbtUtils.ReadBlockState(tag);
    }
}
