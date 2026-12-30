using ArcTwilightForest.Cloth;
using ArcTwilightForest.Travellers;
using ConsolesForever.Client;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Travellers;

internal static class GloveHand
{
    private const float Scale = 0.0625f;

    private static readonly ResourceLocation s_texture =
        new(TwilightForestMod.Id, "models/armor/travellers_layer_1");

    internal static void Draw(Player player, bool isRight)
    {
        ItemInstance worn = player.GetItemSlot(EquipmentSlot.Chest);
        if (!VestGloves.AreShown(worn) || Shroud.IsOn(worn))
            return;
        HumanoidModel model = TravellersRendering.FindGloves(player);
        model.AttackTime = 0.0f;
        model.Crouching = false;
        model.SetupAnim(0.0f, 0.0f, 0.0f, 0.0f, 0.0f, Scale, player, new SkinAdjustments());
        ModelPart arm = isRight ? model.RightArm : model.LeftArm;
        arm.XRot = 0.0f;
        arm.Show = true;
        Minecraft.GetInstance().Textures.BindTexture(s_texture);
        arm.Render(Scale, false, false);
    }
}
