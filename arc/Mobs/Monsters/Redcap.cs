using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Monsters;

public class Redcap : ForestMonster
{
    private const string TntTag = "TNTLeft";
    private const double Health = 20.0;
    private const double Pace = 0.28;
    private const double Attack = 2.0;
    private const double DangerRange = 2.0;
    private const double DangerPace = 2.0;
    private const float DropChance = 0.2f;

    public Redcap(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightMonsters.Redcap;

    internal bool IsShy => LastHurtByPlayerTime <= 0;

    internal int Tnt { get; set; } = 1;

    private protected virtual Item PickItem => GameItems.IronPickaxe;

    private protected virtual Item BootItem => GameItems.IronBoots;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new AvoidDangerGoal(this, typeof(PrimedTnt), DangerRange, 1.0, DangerPace), true);
        GoalSelector.AddGoal(2, new RedcapDodgeGoal(this), true);
        GoalSelector.AddGoal(3, new RedcapLightTntGoal(this), true);
        GoalSelector.AddGoal(5, new MeleeAttackGoal(this, 1.0, false), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        data = base.FinalizeMobSpawn(difficulty, data, name);
        PopulateDefaultEquipmentSlots(difficulty);
        PopulateDefaultEquipmentEnchantments(difficulty);
        SetDropChance(EquipmentSlot.Mainhand, DropChance);
        SetDropChance(EquipmentSlot.Feet, DropChance);
        return data;
    }

    public override void PopulateDefaultEquipmentSlots(DifficultyInstance difficulty)
    {
        HoldPick();
        SetItemSlot(EquipmentSlot.Feet, new ItemInstance(BootItem));
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(TntTag, Tnt);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Tnt = tag.GetInt(TntTag);
    }

    internal void Hold(Item item) => SetItemSlot(EquipmentSlot.Mainhand, new ItemInstance(item));

    internal void HoldPick() => Hold(PickItem);
}
