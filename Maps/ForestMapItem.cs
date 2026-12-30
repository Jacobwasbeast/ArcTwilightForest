using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Maps;

public abstract class ForestMapItem : MapItem
{
    protected const int Width = 128;
    private const int ColumnStep = 16;
    private const int EdgeWidth = 2;

    internal bool TryCreate(Level level, int centerX, int centerZ, byte scale, out ItemInstance map)
    {
        map = new ItemInstance(this);
        int id = level.GetFreeMapId();
        if (id < 0)
            return false;
        SetMapId(map, id);
        string name = FormattableString.Invariant($"map_{id}");
        var data = new MapItemSavedData(name)
        {
            Scale = scale, XCenter = centerX, ZCenter = centerZ,
            Dimension = (sbyte)level.Dimension.GetDimensionType().Id, TrackingPosition = true
        };
        level.SetSavedData(name, data);
        data.SetDirty();
        return true;
    }

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity entity, int slot, bool selected)
    {
        if (level.IsClientSide || entity is not Player player)
            return;
        MapItemSavedData data = GetSavedData(itemInstance, level);
        data.TickCarriedBy(player, itemInstance);
        TrackHolder(itemInstance, data, player);
        if (!data.Locked && (selected || player.GetOffhandItem() == itemInstance) &&
            (sbyte)level.Dimension.GetDimensionType().Id == data.Dimension)
            Chart(itemInstance, level, player, data);
    }

    public override void OnCraftedBy(ItemInstance itemInstance, Level level, Player player)
    {
    }

    protected virtual void TrackHolder(ItemInstance map, MapItemSavedData data, Player player)
    {
    }

    protected abstract int GetReach(Level level);

    protected abstract byte GetPixel(ItemInstance map, Level level, MapItemSavedData data, int worldX, int worldZ,
        byte current);

    protected virtual void Chart(ItemInstance map, Level level, Player player, MapItemSavedData data)
    {
        int scale = 1 << data.Scale;
        int middleX = Mth.Floor(player.X - data.XCenter) / scale + Width / 2;
        int middleZ = Mth.Floor(player.Z - data.ZCenter) / scale + Width / 2;
        int reach = GetReach(level);
        int column = ++data.GetHoldingPlayer(player).Step & ColumnStep - 1;
        for (int x = Math.Max(0, middleX - reach + 1); x < Math.Min(Width, middleX + reach); ++x)
        {
            if ((x & ColumnStep - 1) != column)
                continue;
            for (int z = Math.Max(0, middleZ - reach + 1); z < Math.Min(Width, middleZ + reach); ++z)
            {
                int distance = (x - middleX) * (x - middleX) + (z - middleZ) * (z - middleZ);
                bool isEdge = distance > (reach - EdgeWidth) * (reach - EdgeWidth);
                if (distance >= reach * reach || isEdge && (x + z & 1) == 0)
                    continue;
                byte current = data.Colors[x + z * Width];
                byte pixel = GetPixel(map, level, data, (x - Width / 2) * scale + data.XCenter,
                    (z - Width / 2) * scale + data.ZCenter, current);
                if (pixel == current)
                    continue;
                data.Colors[x + z * Width] = pixel;
                data.SetDirty(x, z);
            }
        }
    }
}
