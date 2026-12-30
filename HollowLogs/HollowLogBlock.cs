using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.HollowLogs;

public abstract class HollowLogBlock : BoxedBlock
{
    private const float InnerLow = 0.124f;
    private const float InnerHigh = 0.876f;

    private readonly Item _item;

    protected HollowLogBlock(MaterialColor color, Item item) : base(Material.Wood, color) => _item = item;

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(_item ?? Item.ByBlock(this));
    }

    protected static bool IsInner(float first, float second)
    {
        return first is >= InnerLow and <= InnerHigh && second is >= InnerLow and <= InnerHigh;
    }

    protected static void Fill(Level level, BlockPos pos, BlockState lined, Player player, ItemInstance held,
        SoundType sound)
    {
        level.SetBlockAndUpdate(pos, lined);
        PlaySound(level, pos, sound, sound.PlaceSound);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
    }

    protected static void Shear(Level level, BlockPos pos, BlockState cleared, Player player, ItemInstance shears,
        Block taken)
    {
        level.SetBlockAndUpdate(pos, cleared);
        level.PlaySound(null, pos, SoundEvents.SheepShear, SoundSource.Blocks, 1.0f, 1.0f, 16.0f);
        if (player.Abilities.Instabuild)
            return;
        shears.HurtAndBreak(1, player);
        PopResource(level, pos, new ItemInstance(taken));
    }

    protected static void PlaySound(Level level, BlockPos pos, SoundType type, SoundEvent sound)
    {
        level.PlaySound(null, pos, sound, SoundSource.Blocks, (type.Volume + 1.0f) * 0.5f, type.Pitch * 0.8f, 16.0f);
    }
}
