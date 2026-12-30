using ConsolesForever.Blocks.States;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Landmarks.Templates;

internal static class NamedBlocks
{
    private const string NameTag = "Name";
    private const string PropertiesTag = "Properties";

    internal static BlockState Get(string name, CompoundTag properties = null)
    {
        var tag = new CompoundTag();
        tag.PutString(NameTag, name);
        if (properties != null)
            tag.Put(PropertiesTag, properties);
        return NbtUtils.ReadBlockState(tag);
    }
}
