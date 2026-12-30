using ArcTwilightForest.Food;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class Deer : ForestAnimal
{
    private const double Health = 10.0;
    private const double Pace = 0.2;
    private const float CrackerHealing = 4.0f;
    private const float PitchSpread = 0.2f;

    private static readonly Bait s_bait = new("deer");

    public Deer(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightAnimals.Deer;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 2.0), true);
        GoalSelector.AddGoal(2, new BreedGoal(this, 1.0), true);
        GoalSelector.AddGoal(3, new TemptGoal(this, 1.25, s_bait.Items, false), true);
        GoalSelector.AddGoal(4, new FollowParentGoal(this, 1.25), true);
        GoalSelector.AddGoal(4, new AvoidEntityGoal(this, typeof(Player), 16.0f, 1.5, 1.8), true);
        GoalSelector.AddGoal(5, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(6, new LookAtPlayerGoal(this, typeof(Player), 6.0f), true);
        GoalSelector.AddGoal(7, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder tooltipData) =>
        tooltipData.ItemInstance.GetItem() == TwilightFood.DeerCracker && GetHealth() < GetMaxHealth()
            ? StringId.TooltipsFeed
            : base.GetInteractTooltip(tooltipData);

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        if (base.MobInteract(player, hand))
            return true;
        ItemInstance stack = player.GetItemInHand(hand);
        if (stack.GetItem() != TwilightFood.DeerCracker || GetHealth() >= GetMaxHealth())
            return false;
        UsePlayerItem(player, stack);
        return true;
    }

    public override void UsePlayerItem(Player player, ItemInstance stack)
    {
        if (stack.GetItem() == TwilightFood.DeerCracker)
        {
            if (!Level.IsClientSide)
                Heal(CrackerHealing);
            Level.PlaySound(null, X, Y, Z, TwilightAnimals.DeerEat, GetSoundSource(), 1.0f,
                1.0f + (Random.NextFloat() - Random.NextFloat()) * PitchSpread, TwilightSounds.Range);
        }

        base.UsePlayerItem(player, stack);
    }

    public override bool IsFood(ItemInstance stack) => s_bait.Contains(stack);

    public override AgableMob GetBreedOffspring(AgableMob partner) => new Deer(Level);

    public override void PlayStepSound(BlockPos pos, Block block)
    {
    }
}
