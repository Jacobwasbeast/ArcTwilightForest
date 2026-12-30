using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Portals;

internal static class PortalLighter
{
    private const int CheckTicks = 20;
    private const int WarningTicks = 100;
    private const double Reach = 32.0;
    private const double LightningReach = 3.0;

    private static readonly Tag<Item> s_activator =
        TagRegistry.Item(new Identifier(TwilightForestMod.Id + ":portal/activator"));

    internal static void Tick(ServerLevel level)
    {
        if (level.GetGameTime() % CheckTicks != 0 || !CanLightIn(level.Dimension.GetDimensionType()))
            return;
        foreach (Player player in level.Players)
        {
            ItemEntity thrown = FindThrown(level, player);
            if (thrown != null)
                Light(level, player, thrown);
        }
    }

    private static bool CanLightIn(DimensionType dimension)
    {
        return dimension == DimensionType.Overworld || dimension == TwilightWorld.Forest;
    }

    private static ItemEntity FindThrown(Level level, Player player)
    {
        string name = player.GetName();
        AABB reach = player.BoundingBox.Grow(Reach);
        foreach (Entity entity in level.GetEntitiesOfClass(typeof(ItemEntity), reach))
        {
            var thrown = (ItemEntity)entity;
            if (!thrown.Removed && thrown.Thrower == name && s_activator.Contains(thrown.GetItem().GetItem()) &&
                PortalPool.CanFormIn(level.GetBlockState(new BlockPos(thrown))))
                return thrown;
        }

        return null;
    }

    private static void Light(ServerLevel level, Player player, ItemEntity thrown)
    {
        var start = new BlockPos(thrown);
        List<BlockPos> pool = PortalPool.Find(level, start);
        if (pool == null)
            return;
        if (!PortalSafety.IsSafe(level, start))
        {
            if (level.GetGameTime() % WarningTicks == 0)
                PlayerNotice.Tell(player, "misc.twilightforest.portal_unsafe");
            return;
        }

        ItemInstance stack = thrown.GetItem();
        stack.Shrink(1);
        if (stack.IsEmpty())
            thrown.Remove();
        else
            thrown.SetItem(stack);
        Strike(level, start);
        BlockState portal = TwilightPortals.Portal.DefaultBlockState;
        foreach (BlockPos pos in pool)
            level.SetBlock(pos, portal, Block.UpdateClients, false);
        PortalSites.Get(level).Add(start);
        ProgressFeats.PortalLit.Give(player);
    }

    private static void Strike(ServerLevel level, BlockPos pos)
    {
        var bolt = new LightningBolt(level, pos.X + 0.5, pos.Y, pos.Z + 0.5, true);
        level.AddGlobalEntity(bolt);
        foreach (Entity victim in level.GetEntitiesOfClass(typeof(Entity), AABB.NewTemp(pos).Grow(LightningReach)))
            victim.ThunderHit(bolt);
    }
}
