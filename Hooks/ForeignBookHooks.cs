using Arc;
using ArcTwilightForest.Progression;
using ConsolesForever.Items.Materials;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(WrittenBookItem))]
public static class ForeignBookHooks
{
    [WrapCall("GetName", "CompoundTag::GetString")]
    public static bool ReadingTitle(CompoundTag tag, ref string name, ref string result) =>
        !Translate(tag, name, ref result);

    [WrapCall("AppendHoverText", "CompoundTag::GetString")]
    public static bool ReadingAuthor(CompoundTag tag, ref string name, ref string result) =>
        !Translate(tag, name, ref result);

    private static bool Translate(CompoundTag tag, string name, ref string result)
    {
        if (!ForeignBook.IsMarked(tag))
            return false;
        result = L10N.GetString(tag.GetString(name));
        return true;
    }
}
