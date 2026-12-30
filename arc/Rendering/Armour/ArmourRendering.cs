using System;
using Arc.Api.Client.Rendering;
using Arc.Api.Registries;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Loading;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Armour;

internal static class ArmourRendering
{
    private const float InnerGrow = 0.5f;
    private const float OuterGrow = 1.0f;
    private const string Folder = "models/armor/arctic_layer_";

    private static readonly ResourceLocation s_outerDyed = new(TwilightForestMod.Id, Folder + "1_dyed");
    private static readonly ResourceLocation s_innerDyed = new(TwilightForestMod.Id, Folder + "2_dyed");

    internal static void Register()
    {
        Register("arctic", grow => new ArcticArmourModel(grow));
        Register("fiery", grow => new FieryArmourModel(grow));
        Register("knightmetal", HornedArmourModel.MakeKnightmetal);
        Register("phantom", HornedArmourModel.MakePhantom);
        Register("yeti", grow => new YetiArmourModel(grow));
    }

    private static void Register(string metal, Func<float, ForestArmourModel> make)
    {
        var inner = new Deferred<ForestArmourModel>(() => make(InnerGrow));
        var outer = new Deferred<ForestArmourModel>(() => make(OuterGrow));
        foreach (string piece in new[] { "helmet", "chestplate", "leggings", "boots" })
        {
            Item item = Registry.Items.Get(TwilightRegistry.Id(metal + "_" + piece));
            if (item is not ForestArmourItem armour)
                continue;
            ArmorRenderingRegistry.RegisterModel(armour,
                (wearer, stack, slot, original) => slot == EquipmentSlot.Legs ? inner.Value : outer.Value);
            if (armour is ArcticArmourItem)
                ArmorRenderingRegistry.RegisterTexture(armour, (wearer, stack, slot, isInner, isOverlay, original) =>
                    isOverlay ? original : isInner ? s_innerDyed : s_outerDyed);
        }
    }
}
