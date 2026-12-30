using System.Numerics;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Text;
using DamageSource = ConsolesForever.Entities.Damage.DamageSource;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class QuestRam : ForestAnimal, IHomebound
{
    private const double WitnessReach = 16.0;
    private const string ColourTag = "ColorFlags";
    private const string RewardedTag = "Rewarded";
    private const int Territory = 13;
    private const double Health = 70.0;
    private const double Pace = 0.23;
    private const double Fright = 1.38;
    private const double WayHome = 1.25;
    private const int RewardWait = 70;
    private const int ExtraRewardWait = 50;
    private const int GiftSparks = 50;
    private const int FinaleSparks = 5;

    private static EntityDataAccessor<int> s_colours;
    private static EntityDataAccessor<bool> s_isRewarded;

    private readonly HomeArea _home = new(Territory);
    private int _rewardDelay;

    public QuestRam(Level level) : base(level)
    {
    }

    HomeArea IHomebound.Home => _home;
    internal override MobKind Kind => TwilightAnimals.QuestRam;
    internal int ColourCount => BitOperations.PopCount((uint)Colours);

    private bool IsComplete => ColourCount == RamQuest.ColourCount;

    private int Colours
    {
        get => EntityData.Get(s_colours);
        set => EntityData.Set(s_colours, value, true);
    }

    private bool IsRewarded
    {
        get => EntityData.Get(s_isRewarded);
        set => EntityData.Set(s_isRewarded, value, true);
    }

    internal static void DefineData(ulong type)
    {
        s_colours = SynchedEntityData.DefineId(type, GameEntityType.Animal, EntityDataSerializers.Int);
        s_isRewarded = SynchedEntityData.DefineId(type, GameEntityType.Animal, EntityDataSerializers.Boolean);
    }

    internal bool HasColour(int colour) => (Colours & (1 << colour)) != 0;

    internal bool Wants(ItemInstance stack)
    {
        int colour = RamQuest.FindColour(stack);
        return colour >= 0 && !HasColour(colour);
    }

    internal bool TryAccept(ItemInstance stack)
    {
        if (!Wants(stack))
            return false;
        int colour = RamQuest.FindColour(stack);
        Colours |= 1 << colour;
        ShowColour(colour, GiftSparks);
        PlayAmbientSound();
        return true;
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_colours, 0);
        EntityData.Define(s_isRewarded, false);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, Fright), true);
        GoalSelector.AddGoal(2, new EatWoolGoal(this), true);
        GoalSelector.AddGoal(3, new FollowWoolGoal(this), true);
        GoalSelector.AddGoal(5, new WalkHomeGoal(this, WayHome), true);
        GoalSelector.AddGoal(5, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(6, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
    }

    public override void CustomServerAiStep()
    {
        if (--_rewardDelay <= 0)
        {
            _rewardDelay = RewardWait + Random.NextInt(ExtraRewardWait);
            if (IsComplete && !IsRewarded)
            {
                MobDrops.Spill(this, RamQuest.Reward, DamageSource.Generic, 1.0f);
                IsRewarded = true;
                WanderFeats.RamHelped.GiveNear(Level, new BlockPos(this), WitnessReach);
                LandmarkConquests.Conquer(Level, _home, Landmark.QuestGrove);
            }
        }

        if (IsComplete && !IsRewarded)
        {
            ShowColour(Random.NextInt(RamQuest.ColourCount), FinaleSparks);
            PlayAmbientSound();
        }

        base.CustomServerAiStep();
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder tooltipData) =>
        Wants(tooltipData.ItemInstance)
            ? StringId.TooltipsFeed
            : base.GetInteractTooltip(tooltipData);

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!Wants(held))
            return base.MobInteract(player, hand);
        if (Level.IsClientSide)
            return true;
        TryAccept(held);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return true;
    }

    public override bool IsFood(ItemInstance stack) => false;

    public override bool CanRide(Entity vehicle) => false;

    public override float GetVoicePitch() => (Random.NextFloat() - Random.NextFloat()) * 0.2f + 0.7f;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(ColourTag, Colours);
        tag.PutBoolean(RewardedTag, IsRewarded);
        _home.Save(tag);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Colours = tag.GetInt(ColourTag);
        IsRewarded = tag.GetBoolean(RewardedTag);
        _home.Load(tag);
    }

    private void ShowColour(int colour, int count)
    {
        if (Level is not ServerLevel level)
            return;
        float[] shade = DyeColor.FromBlockData(colour).TextureDiffuseColors;
        for (int i = 0; i < count; ++i)
        {
            level.SendParticles(ParticleType.ParticleMobSpell, false, X + (Random.NextDouble() - 0.5) * BbWidth * 1.5,
                Y + Random.NextDouble() * BbHeight * 1.5, Z + (Random.NextDouble() - 0.5) * BbWidth * 1.5, 0,
                shade[0], shade[1], shade[2], 1.0, null);
        }
    }
}
