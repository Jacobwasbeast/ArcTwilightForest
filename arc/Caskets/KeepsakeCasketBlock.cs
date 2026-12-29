using ArcTwilightForest.Charms;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Caskets;

public sealed class KeepsakeCasketBlock : CasketBlock
{
    internal const int MostWear = 2;
    private const string WearKey = "CasketDamage";
    private const float Volume = 0.5f;

    internal KeepsakeCasketBlock(CasketSounds sounds) : base(sounds) =>
        RegisterDefaultState(DefaultBlockState.SetValue(Wear, 0));

    internal static IntegerProperty Wear { get; } =
        (IntegerProperty)IntegerProperty.Create("damage", 0, MostWear);

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        int wear = state.GetValue(Wear);
        if (IsCased(state) || held.IsEmpty() || held.GetItem() != TwilightCharms.KeepAll || wear == 0)
            return base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide);
        if (level.IsClientSide)
            return true;
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        level.SetBlockAndUpdate(pos, state.SetValue(Wear, wear - 1));
        level.PlaySound(null, pos, TwilightSounds.CasketRepair, SoundSource.Blocks, Volume,
            level.Random.NextFloat() * 0.1f + 0.9f, TwilightSounds.Range);
        return true;
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (GetWear(itemInstance) > 0)
            level.SetBlockAndUpdate(pos, state.SetValue(Wear, GetWear(itemInstance)));
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
    }

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Facing, Casing, Wear }, 3);

    internal static int GetWear(ItemInstance stack) =>
        stack.HasTag() ? System.Math.Clamp(stack.Tag.GetInt(WearKey), 0, MostWear) : 0;

    internal static void SetWear(ItemInstance stack, int wear)
    {
        if (wear > 0)
        {
            stack.Tag ??= new CompoundTag();
            stack.Tag.PutInt(WearKey, wear);
        }
        else if (stack.HasTag())
        {
            stack.Tag.Remove(WearKey);
            if (stack.Tag.IsEmpty())
                stack.Tag = null;
        }
    }

    protected override ItemInstance MakeItem(BlockState state)
    {
        ItemInstance item = base.MakeItem(state);
        SetWear(item, state.GetValue(Wear));
        return item;
    }
}
