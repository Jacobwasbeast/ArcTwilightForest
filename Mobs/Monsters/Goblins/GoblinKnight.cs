using System;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

public abstract class GoblinKnight : ForestMonster
{
    private const string ArmourTag = "hasArmor";
    private const float QuarterTurn = 90.0f;
    private const float FullTurn = 360.0f;
    private const float FrontStart = 150.0f;
    private const float FrontEnd = 230.0f;
    private const float BackStart = 300.0f;
    private const float BackEnd = 60.0f;
    private const int BrokenPieces = 3;

    protected GoblinKnight(Level level) : base(level) => HasArmour = true;

    internal bool HasArmour
    {
        get => EntityData.Get(ArmourData);
        private set
        {
            EntityData.Set(ArmourData, value, true);
            if (!Level.IsClientSide)
                ArmourBoost.Set(this, value);
        }
    }

    private protected abstract EntityDataAccessor<bool> ArmourData { get; }

    private protected abstract AttributeBoost ArmourBoost { get; }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(ArmourData, false);
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event != (byte)EntityEvent.StopAttacking)
        {
            base.HandleEntityEvent(@event, data);
            return;
        }

        var piece = new ItemInstance(GameItems.IronChestplate);
        for (int i = 0; i < BrokenPieces; ++i)
            BreakItem(piece);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(ArmourTag, HasArmour);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        HasArmour = tag.GetBoolean(ArmourTag);
    }

    protected bool IsHitInFront(Entity attacker) => GetHitAngle(attacker) is > FrontStart and < FrontEnd;

    protected void ExposeBack(Entity attacker)
    {
        if (!HasArmour || GetHitAngle(attacker) is not (> BackStart or < BackEnd))
            return;
        ShowBroken();
        HasArmour = false;
    }

    protected void ShowBroken() => Level.BroadcastEntityEvent(this, (byte)EntityEvent.StopAttacking, 0);

    private float GetHitAngle(Entity attacker)
    {
        float angle = (float)Math.Atan2(Z - attacker.Z, X - attacker.X) * Mth.RadToDeg - QuarterTurn;
        return Math.Abs((YBodyRot - angle) % FullTurn);
    }
}
