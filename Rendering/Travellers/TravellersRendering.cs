using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Loading;
using ArcTwilightForest.Rendering.Travellers.Displays;
using ArcTwilightForest.Rendering.Travellers.Moves;
using ArcTwilightForest.Travellers;
using ArcTwilightForest.Travellers.Moves;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcTwilightForest.Rendering.Travellers;

internal static class TravellersRendering
{
    private static readonly ResourceLocation s_goggleEyes =
        new("twilightforest:textures/models/armor/travellers_layer_1_down.png");
    private static readonly Deferred<GogglesModel> s_goggles = new(() => new GogglesModel());
    private static readonly Deferred<TravellersBootsModel> s_boots = new(() => new TravellersBootsModel());
    private static readonly Deferred<VestModel> s_vest = new(() => new VestModel(true, false, false));
    private static readonly GloveModels s_gloves = new(false);
    private static readonly GloveModels s_glovedVest = new(true);
    private static readonly Deferred<WingsModel> s_wings = new(() => new WingsModel(true, false));
    private static readonly Deferred<WingsModel> s_beltedWings = new(() => new WingsModel(true, true));
    private static readonly Deferred<WingsModel> s_belt = new(() => new WingsModel(false, true));

    internal static void Register()
    {
        Use(TravellersGear.Goggles, (wearer, stack) => s_goggles.Value);
        Use(TravellersGear.Boots, (wearer, stack) => s_boots.Value);
        Use(TravellersGear.Vest,
            (wearer, stack) => VestGloves.AreShown(stack) ? s_glovedVest.Find(wearer) : s_vest.Value);
        Use(TravellersGear.Gloves, (wearer, stack) => s_gloves.Find(wearer));
        Use(TravellersGear.Wings,
            (wearer, stack) => Upgrades.SwapHotbar.IsOn(stack) ? s_beltedWings.Value : s_wings.Value);
        Use(TravellersGear.Belt, (wearer, stack) => s_belt.Value);
        GearTooltip.Register();
        MoveView.Register();
        GearBindings.Register();
        GoggleZoom.Register();
        ItemDisplayView.Register();
        ArmorRenderingRegistry.RegisterTexture((ArmorItem)TravellersGear.Goggles,
            (wearer, stack, slot, isInner, isOverlay, original) =>
                GoggleZoom.IsActive(wearer) ? s_goggleEyes : original);
        ClientTickEvents.EndClientTick.Register(client =>
        {
            foreach (LocalPlayer player in client.LocalPlayers)
                if (player != null)
                    Tick(player);
        });
    }

    internal static HumanoidModel FindGloves(LivingEntity wearer) => s_gloves.Find(wearer);

    private static void Tick(LocalPlayer player)
    {
        GearMotion motion = GearMotion.Of(player);
        StepUp.Tick(player);
        SideStep.Recharge(player, motion);
        GradualGlide.Slow(player);
        GearMoves.TickShared(player, motion);
    }

    private static void Use(Item item, Func<LivingEntity, ItemInstance, HumanoidModel> choose) =>
        ArmorRenderingRegistry.RegisterModel((ArmorItem)item, (wearer, stack, slot, original) => choose(wearer, stack));
}
