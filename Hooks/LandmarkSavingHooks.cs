using Arc;
using ArcTwilightForest.Maps;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(MapItemSavedData))]
public static class LandmarkSavingHooks
{
    [Inject("Save", At.Return)]
    public static void Saving(MapItemSavedData self, CompoundTag tag, ref CallbackInfo ci, ref CompoundTag result) =>
        LandmarkMarks.Save(self, tag);

    [Inject("Load", At.Return)]
    public static void Loading(MapItemSavedData self, CompoundTag tag, ref CallbackInfo ci) =>
        LandmarkMarks.Load(self, tag);
}
