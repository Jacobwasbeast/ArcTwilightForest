using System.Collections.Generic;
using Arc;
using ArcTwilightForest.Trinkets;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(HUDScene))]
public static class QuietEffectHooks
{
    [Inject("UpdateEffects", At.Return)]
    public static void Listing(HUDScene self, MultiplayerLocalPlayer player, ref CallbackInfo ci)
    {
        List<HudEffect> shown = self.State.Effects;
        if (shown.Count == 0)
            return;
        foreach (MobEffectInstance effect in player.GetActiveEffects())
        {
            if (!PocketWatchItem.IsQuiet(effect))
                continue;
            ResourceLocation icon = MobEffect.MobEffectRegistry.GetKey(effect.Effect);
            for (int i = shown.Count - 1; i >= 0; --i)
                if (shown[i].Icon == icon)
                    shown.RemoveAt(i);
        }
    }
}
