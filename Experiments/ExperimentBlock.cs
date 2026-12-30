using Arc.Api.Achievements;
using ArcTwilightForest.Building;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Experiments;

public sealed class ExperimentBlock : BoxedBlock
{
    internal const int Nutrition = 4;
    internal const float Saturation = 0.3f;
    private const int LastBite = 7;
    private const int StrongestSignal = 15;
    private const float ReturnVolume = 0.5f;

    private static readonly AABB s_near = PixelBox.Make(1, 0, 1, 8, 8, 8);
    private static readonly AABB s_half = PixelBox.Make(1, 0, 1, 8, 8, 15);
    private static readonly AABB s_far = PixelBox.Make(8, 0, 8, 15, 8, 15);
    private static readonly AABB[][] s_shapes =
    {
        new[] { PixelBox.Make(1, 0, 1, 15, 8, 15) }, new[] { s_half, s_far }, new[] { s_half }, new[] { s_near }
    };

    internal ExperimentBlock() : base(Material.Cake, MaterialColor.None)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Bites, LastBite).SetValue(Regrows, false));
        SetTicking(true);
    }

    private static AbstractProperty<int> Bites { get; } =
        (AbstractProperty<int>)IntegerProperty.Create("omnomnom", 0, LastBite);
    private static BooleanProperty Regrows { get; } = (BooleanProperty)BooleanProperty.Create("regenerate");

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;

    public override Item GetResource(BlockState state, Random random, int lootBonus) => ConsolesForever.Items.Items.Air;

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(TwilightExperiments.Slice);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData,
            tooltipData.Player.IsSneaking() ? StringId.TooltipsCollect : StringId.TooltipsEat) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.IsSneaking() ? !state.GetValue(Regrows) : player.CanEat(false);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking())
            return TakeSlice(level, pos, state, player);
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() == TwilightExperiments.Slice)
            return state.GetValue(Bites) != 0
                   && Improve(level, pos, state.SetValue(Bites, state.GetValue(Bites) - 1), player, held);
        if (held.GetItem() == ConsolesForever.Items.Items.Redstone && !state.GetValue(Regrows)
                                                                    && state.GetValue(Bites) == 0)
        {
            if (!level.IsClientSide)
                GearFeats.EndlessExperiment.Give(player);
            return Improve(level, pos, state.SetValue(Regrows, true), player, held);
        }

        return Eat(level, pos, state, player);
    }

    public override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (!level.IsClientSide && state.GetValue(Regrows) && state.GetValue(Bites) != 0)
            level.SetBlockAndUpdate(pos, state.SetValue(Bites, state.GetValue(Bites) - 1));
    }

    public override bool MayPlace(Level level, BlockPos pos)
    {
        return base.MayPlace(level, pos) && CanSurvive(level, pos, DefaultBlockState);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return level.GetBlockState(pos.Below()).GetMaterial().IsSolid();
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!CanSurvive(level, pos, state))
            level.RemoveBlock(pos);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return LastBite + 1 - state.GetValue(Bites) + (state.GetValue(Regrows) ? LastBite : 0);
    }

    public override bool IsSignalSource(BlockState state) => state.GetValue(Regrows);

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return state.GetValue(Regrows) ? StrongestSignal - state.GetValue(Bites) * 2 : 0;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Bites, Regrows }, 2);
    }

    protected override AABB[] GetBoxes(BlockState state) => s_shapes[state.GetValue(Bites) / 2];

    private static bool Improve(Level level, BlockPos pos, BlockState next, Player player, ItemInstance held)
    {
        if (level.IsClientSide)
            return true;
        level.SetBlockAndUpdate(pos, next);
        level.PlaySound(null, pos, SoundType.Cloth.PlaceSound, SoundSource.Blocks, 1.0f, 1.0f, 16.0f);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return true;
    }

    private static bool TakeSlice(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (state.GetValue(Regrows))
            return false;
        if (level.IsClientSide)
            return true;
        Shrink(level, pos, state);
        level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Players, ReturnVolume, 1.0f, 16.0f);
        if (player.Abilities.Instabuild)
            return true;
        var slice = new ItemInstance(TwilightExperiments.Slice);
        if (!player.Inventory.Add(slice))
            player.Drop(slice, false);
        return true;
    }

    private static bool Eat(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!player.CanEat(false))
            return false;
        if (level.IsClientSide)
            return true;
        player.FoodData.Eat(Nutrition, Saturation);
        ArcAchievements.Award(player, GearFeats.SlicesEaten);
        ItemClues.Eaten.Note(player, TwilightExperiments.Slice);
        level.PlaySound(null, pos, SoundEvents.GenericEat, SoundSource.Players, ReturnVolume,
            level.Random.NextFloat() * 0.1f + 0.9f, 16.0f);
        Shrink(level, pos, state);
        return true;
    }

    private static void Shrink(Level level, BlockPos pos, BlockState state)
    {
        int bites = state.GetValue(Bites);
        if (bites < LastBite)
            level.SetBlockAndUpdate(pos, state.SetValue(Bites, bites + 1));
        else
            level.RemoveBlock(pos);
    }
}
