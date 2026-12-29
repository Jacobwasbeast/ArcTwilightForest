using Arc;
using ArcTwilightForest.Rendering.Woods;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes.Menus;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Core;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(SignEntryMenuScene))]
public static class SignEditorHooks
{
    [Inject("DrawSign", At.Head)]
    public static void FindArt(SignEntryMenuScene self, ref CallbackInfo ci)
    {
        if (self.SignTexture < 0 && SignArt.IsOurs(self.Sign.GetBlock()))
            self.SignTexture = Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed,
                SignRendererLocal.SignTexture(self.Sign.GetBlock()).ShortName);
    }
}
