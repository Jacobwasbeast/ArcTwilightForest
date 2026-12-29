using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcTwilightForest.Gear;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Shields;

internal static class ShieldRendering
{
    private static readonly ResourceLocation s_texture = new(TwilightForestMod.Id, "entity/knightmetal_shield");

    internal static void Register()
    {
        var model = new KnightmetalShieldModel();
        Item shield = TwilightGear.KnightmetalShield;
        ItemModelRegistry.RegisterPredicate(shield, new Identifier("minecraft:blocking"),
            (stack, level, holder) =>
                holder != null && holder.IsUsingItem() && holder.UseItem == stack ? 1.0f : 0.0f);
        DrawnItems.Register(shield, "knightmetal_shield",
            (renderer, stack, holder, transform, alpha, leftHand) => Draw(model, stack));
    }

    private static void Draw(KnightmetalShieldModel model, ItemInstance stack)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(1.0f, -1.0f, -1.0f);
        minecraft.Textures.BindTexture(s_texture);
        model.Draw();
        if (stack.HasFoil())
            EnchantedShine.Draw(model.Draw);
        minecraft.Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.PopMatrix();
    }
}
