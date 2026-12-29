using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Ice;

public sealed class SnowGuardian : IceMonster
{
    private const double Health = 10.0;
    private const double Pace = 0.23;
    private const double Attack = 3.0;
    private const int Group = 2;
    private const int Flurry = 3;
    private const int OutfitCount = 4;

    public SnowGuardian(Level level) : base(level)
    {
    }

    internal override MobKind Kind => IceMonsters.SnowGuardian;

    public override void RegisterGoals() => AddCommonGoals(new MeleeAttackGoal(this, 1.0, false));

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override int GetMaxSpawnClusterSize() => Group;

    public override void AiStep()
    {
        base.AiStep();
        if (Level.IsClientSide)
            Snow(Flurry);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        data = base.FinalizeMobSpawn(difficulty, data, name);
        PopulateDefaultEquipmentSlots(difficulty);
        PopulateDefaultEquipmentEnchantments(difficulty);
        return data;
    }

    public override void PopulateDefaultEquipmentSlots(DifficultyInstance difficulty)
    {
        GuardianOutfit outfit = IceMonsters.GetOutfit(Random.NextInt(OutfitCount));
        SetItemSlot(EquipmentSlot.Mainhand, new ItemInstance(outfit.Sword));
        SetItemSlot(EquipmentSlot.Chest, new ItemInstance(outfit.Chestplate));
        SetItemSlot(EquipmentSlot.Head, new ItemInstance(outfit.Helmet));
    }
}
