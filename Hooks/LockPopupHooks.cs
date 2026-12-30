using Arc;
using ArcTwilightForest.Notices;
using ConsolesForever.Client.Gui.Components;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(PressStartToPlayComponent))]
public static class LockPopupHooks
{
    [Inject("ShowAchievementMenu", At.Head)]
    public static void OpenKey(PressStartToPlayComponent self, ref CallbackInfo ci) =>
        self.Toast.Achievement = LockPopup.FindKey(self.Toast.Achievement);
}
