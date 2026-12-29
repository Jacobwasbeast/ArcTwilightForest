using ArcTwilightForest.Candles;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Trinkets;

internal static class FanGust
{
    internal const double Radius = 2.0;
    private const double Reach = 3.0;
    private const double Push = 2.0;
    private const int FlowerOdds = 3;
    private const int PlayerWear = 2;
    private const int PlayerRest = 40;

    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "fan_gust");

    internal static int Blow(Level level, Player player, Item fan)
    {
        AABB box = FindBox(player);
        return BlowBlocks(level, box) + BlowEntities(level, player, box, fan);
    }

    internal static void Show(Player player)
    {
        Vec3 look = player.GetLookAngle();
        double x = player.X + look.X * Reach;
        double y = player.Y + player.GetEyeHeight() + look.Y * Reach;
        double z = player.Z + look.Z * Reach;
        foreach (ServerPlayer watcher in PlayerLookup.Tracking(player))
            if (watcher != player)
                Send(watcher, x, y, z, look);
        if (player is ServerPlayer self)
            Send(self, x, y, z, look);
    }

    private static void Send(ServerPlayer watcher, double x, double y, double z, Vec3 look)
    {
        if (watcher.Connection != null)
            ServerPlayNetworking.Send(watcher, Channel, PacketByteBufs.Create().WriteDouble(x).WriteDouble(y)
                .WriteDouble(z).WriteDouble(look.X).WriteDouble(look.Y).WriteDouble(look.Z));
    }

    private static AABB FindBox(Player player)
    {
        Vec3 look = player.GetLookAngle();
        double x = player.X + look.X * Reach;
        double y = player.Y + player.GetEyeHeight() + look.Y * Reach;
        double z = player.Z + look.Z * Reach;
        return new AABB(x - Radius, y - Radius, z - Radius, x + Radius, y + Radius, z + Radius);
    }

    private static int BlowBlocks(Level level, AABB box)
    {
        int blown = 0;
        var low = new BlockPos(box.MinX, box.MinY, box.MinZ);
        var high = new BlockPos(box.MaxX, box.MaxY, box.MaxZ);
        foreach (BlockPos pos in BlockBox.Each(low, high))
        {
            BlockState state = level.GetBlockState(pos);
            if (CandleFlames.IsLit(state))
            {
                CandleFlames.Extinguish(level, pos, state);
                ++blown;
                continue;
            }

            if (state.GetBlock() is not FlowerBlock || level.Random.NextInt(FlowerOdds) != 0)
                continue;
            level.DestroyBlock(pos, true);
            ++blown;
        }

        return blown;
    }

    private static int BlowEntities(Level level, Player player, AABB box, Item fan)
    {
        Vec3 look = player.GetLookAngle();
        int blown = 0;
        foreach (Entity entity in level.GetEntities(player, box, null))
        {
            if (entity is Player other)
            {
                if (other.IsSneaking())
                    continue;
                player.Field0x738.AddCooldown(fan, PlayerRest);
                blown += PlayerWear;
            }
            else if (!entity.IsPushable(player) && entity is not (ItemEntity or IProjectile))
            {
                continue;
            }

            entity.Xd = look.X * Push;
            entity.Yd = look.Y * Push;
            entity.Zd = look.Z * Push;
            entity.HurtMarked = true;
            ++blown;
        }

        return blown;
    }
}
