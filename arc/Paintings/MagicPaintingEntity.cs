using System;
using System.Collections.Generic;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Entities.Players;
using ConsolesForever.GameRules;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Network;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Paintings;

public sealed class MagicPaintingEntity : HangingEntity
{
    private const string NameKey = "variant";
    private const int FacingBits = 2;
    private const int FacingMask = 3;

    private static EntityDataAccessor<int> s_look;

    public MagicPaintingEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
    }

    internal MagicPaintingEntity(Level level, BlockPos pos) : base(level, pos)
    {
        FjDerivedCtorCalls();
    }

    internal PaintingArt Art => PaintingArts.All[EntityData.Get(s_look) >> FacingBits];

    internal static void DefineData() =>
        s_look = SynchedEntityData.DefineId(TwilightPaintings.EntityType.GetGameType(),
            ConsolesForever.Entities.EntityType.Entity, EntityDataSerializers.Int);

    internal bool TryHang(Direction facing, int art)
    {
        Show(facing, art);
        return Survives();
    }

    internal bool TryHangLargest(Direction facing)
    {
        var fitting = new List<int>();
        int largest = 0;
        for (int i = 0; i < PaintingArts.All.Length; ++i)
        {
            int area = PaintingArts.All[i].Width * PaintingArts.All[i].Height;
            if (area < largest || !TryHang(facing, i))
                continue;
            if (area > largest)
                fitting.Clear();
            largest = area;
            fitting.Add(i);
        }

        return fitting.Count > 0 && TryHang(facing, fitting[Random.NextInt(fitting.Count)]);
    }

    public override ulong GetType() => TwilightPaintings.EntityType.GetGameType();

    public override int GetWidth() => Art.Width;

    public override int GetHeight() => Art.Height;

    public override ItemInstance GetCloneItemInstance() => MagicPaintingItem.Create(Art);

    public override void PlayPlacementSound() => PlaySound(SoundEvents.PaintingPlace, 1.0f, 1.0f);

    public override void DefineSynchedData() => EntityData.Define(s_look, 0);

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (accessor.Id == s_look.Id)
            SetDirection(Direction.From2DDataValue(EntityData.Get(s_look) & FacingMask));
    }

    public override void DropItem(Entity breaker)
    {
        if (!Level.GetGameRules().GetBoolean((int)GameRulesRule.Doentitydrops))
            return;
        PlaySound(SoundEvents.PaintingBreak, 1.0f, 1.0f);
        if (breaker is not Player { Abilities.Instabuild: true })
            SpawnAtLocation(GetCloneItemInstance(), 0.0f);
    }

    public override void MoveTo(double x, double y, double z, float yRot, float xRot) => SetPos(x, y, z);

    public override void LerpTo(double x, double y, double z, float yRot, float xRot, int steps, bool teleport)
    {
        BlockPos pos = Pos.Offset(x - X, y - Y, z - Z);
        SetPos(pos.X, pos.Y, pos.Z);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        tag.PutString(NameKey, TwilightForestMod.Id + ":" + Art.Name);
        base.AddAdditonalSaveData(tag);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Show(Direction, Math.Max(0, PaintingArts.Find(new Identifier(tag.GetString(NameKey)).GetPath())));
    }

    private void Show(Direction facing, int art)
    {
        EntityData.Set(s_look, art << FacingBits | facing.Data2D, true);
        SetDirection(facing);
    }
}
