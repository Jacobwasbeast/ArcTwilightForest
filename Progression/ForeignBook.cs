using ConsolesForever.Nbt;

namespace ArcTwilightForest.Progression;

internal static class ForeignBook
{
    private const string TranslatedTag = "TwilightTranslated";

    internal static void Mark(CompoundTag tag) => tag.PutBoolean(TranslatedTag, true);

    internal static bool IsMarked(CompoundTag tag) => tag != null && tag.Contains(TranslatedTag);
}
