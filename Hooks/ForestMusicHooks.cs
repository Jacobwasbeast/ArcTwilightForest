using Arc;
using ArcTwilightForest.Sounds;
using ConsolesForever.Client.Audio;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(SoundEngine))]
public static class ForestMusicHooks
{
    [Inject("GetMusicEvent", At.Return)]
    public static void Choosing(SoundEngine self, ref CallbackInfo ci, ref string result)
    {
        if (ForestMusic.IsFitting(result))
            result = ForestMusic.Name;
    }

    [Inject("IsNetherEvent", At.Return)]
    public static void Interrupting(string @event, ref CallbackInfo ci, ref bool result) =>
        result |= @event == ForestMusic.Name;
}
