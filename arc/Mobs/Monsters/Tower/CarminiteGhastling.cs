using ConsolesForever.Core;
using ConsolesForever.Blocks;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

public sealed class CarminiteGhastling : CarminiteGhastguard
{
    private const string MinionTag = "isMinion";
    private const double Health = 10.0;
    private const double MinionHealth = 6.0;
    private const double Sight = 16.0;
    private const float Wandering = 4.0f;
    private const float MinionWandering = 0.005f;
    private const float Eyes = 0.5f;
    private const int Group = 16;
    private const double CloseRange = 3.5;
    private const double Tolerance = 0.025;

    private static readonly Item s_pumpkin = Item.ByBlock(Blocks.Pumpkin);

    public CarminiteGhastling(Level level) : base(level)
    {
    }

    internal bool IsMinion { get; private set; }
    internal override MobKind Kind => TowerMonsters.Ghastling;
    internal override SoundEvent WarnSound => TowerMonsters.GhastlingWarn;
    internal override SoundEvent ShootSound => TowerMonsters.GhastlingShoot;
    internal override float WanderRange => IsMinion ? MinionWandering : Wandering;

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Sight);
    }

    public override ResourceLocation GetDefaultLootTable() => IsMinion ? null : base.GetDefaultLootTable();

    public override float GetEyeHeight() => Eyes;

    public override int GetMaxSpawnClusterSize() => Group;

    public override bool IsIgnoringBlockTriggers() => true;

    public override bool CheckSpawnRules() => base.CheckSpawnRules() && SpawnRules.IsDark(this, SpawnRules.NightLight);

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(MinionTag, IsMinion);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        if (tag.GetBoolean(MinionTag))
            BecomeMinion();
    }

    internal override bool CanAttack(LivingEntity target)
    {
        ItemInstance helmet = target.GetItemSlot(EquipmentSlot.Head);
        if (!helmet.IsEmpty() && helmet.GetItem() == s_pumpkin)
            return false;
        return target.DistanceToSqr(this) <= CloseRange * CloseRange
            ? target.CanSee(this)
            : Gaze.IsMeeting(target, this, Tolerance);
    }

    internal void BecomeMinion()
    {
        IsMinion = true;
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(MinionHealth);
        SetHealth(GetMaxHealth());
    }
}
