using System.Collections.Generic;
using Arc.Api.Entity;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Stats;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Woods.Boats;

internal sealed class WoodBoatItem : Item
{
    private const double WaterSink = 0.12;
    private const double Slack = 0.1;

    private readonly BoatBuild _build;

    internal WoodBoatItem(BoatBuild build)
    {
        _build = build;
        MaxStackSize = 1;
    }

    public override GroupType CraftingGroup => GroupType.Vehicles;

    internal Boat Launch(Level level, double x, double y, double z, float turn)
    {
        Boat boat = WoodBoats.Make(level, _build);
        boat.MoveTo(x, y, z, turn, 0.0f);
        return boat;
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        TestUse(tooltipData.Level, tooltipData.Player, InteractionHand.MainHand) ? StringId.TooltipsPlace : null;

    public override bool TestUse(Level level, Player player, InteractionHand hand) =>
        FindBoat(level, player) is { } boat && Fits(level, boat);

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance stack = player.GetItemInHand(hand);
        if (IsInsideSomething(level, player))
            return new InteractionResultHolder(InteractionResult.Pass, stack);
        Boat boat = FindBoat(level, player);
        if (boat == null)
            return new InteractionResultHolder(InteractionResult.Pass, stack);
        if (!Fits(level, boat))
            return new InteractionResultHolder(InteractionResult.Fail, stack);
        if (WoodBoats.HasTooMany(level))
        {
            if (!level.IsClientSide)
                player.DisplayClientMessage(StringId.MaxBoats, true);
            return new InteractionResultHolder(InteractionResult.Success, stack);
        }

        if (!level.IsClientSide)
            level.AddEntity(boat);
        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, stack));
        if (!player.Abilities.Instabuild)
            stack.Shrink(1);
        return new InteractionResultHolder(InteractionResult.Success, stack);
    }

    private static bool Fits(Level level, Boat boat) =>
        level.GetCollisionAABBs(boat, boat.BoundingBox.Grow(-Slack), false, false, false).Count == 0;

    private static bool IsInsideSomething(Level level, Player player)
    {
        Vec3 look = player.GetViewVector(1.0f);
        double reach = player.GetItemReach();
        Vec3 eye = player.GetEyePosition(1.0f);
        AABB box = player.BoundingBox.Expand(look.X * reach, look.Y * reach, look.Z * reach).Grow(1.0);
        List<Entity> entities = level.GetEntities(player, box, null);
        foreach (Entity entity in entities)
            if (entity.IsPickable() && entity.BoundingBox.Grow(entity.GetPickRadius()).Contains(eye))
                return true;
        return false;
    }

    private Boat FindBoat(Level level, Player player)
    {
        HitResult hit = GetPlayerPOVHitResult(level, player, true);
        if (hit == null || hit.Type != HitResultType.Block)
            return null;
        bool isWater = level.GetBlockState(hit.AsBlockPos).GetMaterial() == ConsolesForever.Blocks.Material.Water;
        return Launch(level, hit.Location.X, isWater ? hit.Location.Y - WaterSink : hit.Location.Y, hit.Location.Z,
            player.YRot);
    }
}
