using ArcTwilightForest.Building;
using ArcTwilightForest.Castle;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Progression;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Trophies;

public sealed class TrophyPedestalBlock : BoxedBlock
{
    private const int ShieldReach = 5;
    private const double WitnessReach = 16.0;
    private const float Volume = 4.0f;
    private const float Pitch = 0.1f;

    private static readonly AABB[] s_boxes =
    {
        PixelBox.Make(1, 0, 1, 15, 3, 15), PixelBox.Make(2, 3, 2, 14, 13, 14), PixelBox.Make(1, 13, 1, 15, 16, 15),
        PixelBox.Make(1, 12, 1, 4, 13, 4), PixelBox.Make(12, 12, 1, 15, 13, 4),
        PixelBox.Make(1, 12, 12, 4, 13, 15), PixelBox.Make(12, 12, 12, 15, 13, 15)
    };

    private readonly SoundEvent _awakening = TwilightRegistry.AddSound("block.twilightforest.trophy_pedestal.activate");

    internal TrophyPedestalBlock() : base(Material.Stone, MaterialColor.Stone)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Active, false));
    }

    internal static BooleanProperty Active { get; } = (BooleanProperty)BooleanProperty.Create("active");

    public override BlockStateDefinition CreateBlockStateDefinition() => new(this, new Property[] { Active }, 1);

    public override bool CanContainLiquid(BlockState state) => true;

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        level.UpdateNeighbourForOutputSignal(pos, this);
        if (level.IsClientSide || state.GetValue(Active) ||
            !TrophyTags.WakesPedestals.Contains(level.GetBlock(pos.Above())))
            return;
        if (IsAllowed(level, pos))
        {
            level.SetBlockAndUpdate(pos, state.SetValue(Active, true));
            BreakShields(level, pos);
            level.PlaySound(null, pos, _awakening, SoundSource.Blocks, Volume, Pitch, TwilightSounds.Range);
        }

        ProgressFeats.TrophyPlaced.GiveNear(level, pos, WitnessReach);
    }

    public override float GetDestroyProgress(BlockState state, Player player, Level level, BlockPos pos) =>
        state.GetValue(Active) ? base.GetDestroyProgress(state, player, level, pos) : 0.0f;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) =>
        state.GetValue(Active) ? PistonPushReaction.Normal : PistonPushReaction.Block;

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) =>
        level.GetBlock(pos.Above()) is StandingTrophyBlock trophy ? trophy.Kind.Signal : 0;

    protected override AABB[] GetBoxes(BlockState state) => s_boxes;

    private static bool IsAllowed(Level level, BlockPos pos)
    {
        if (level is ServerLevel server && !ProgressionRule.IsEnforced(server))
            return true;
        bool isAllowed = false;
        AABB area = AABB.NewTemp(pos).Grow(WitnessReach);
        foreach (Player player in level.Players)
        {
            if (!player.BoundingBox.Intersects(area))
                continue;
            if (player.Abilities.Instabuild || ProgressFeats.Lich.IsDoneBy(player))
                isAllowed = true;
            else
                PlayerNotice.Tell(player, "misc.twilightforest.pedestal_ineligible");
        }

        return isAllowed;
    }

    private static void BreakShields(Level level, BlockPos pos)
    {
        foreach (BlockPos near in BlockBox.Each(pos.Offset(-ShieldReach, -ShieldReach, -ShieldReach),
                     pos.Offset(ShieldReach, ShieldReach, ShieldReach)))
            if (level.GetBlock(near) is StrongholdShieldBlock)
                level.DestroyBlock(near, false);
    }
}
