using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Maps;

public abstract class BlankMapItem : Item
{
    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance blank = player.GetItemInHand(hand);
        if (!CanChart(level, player))
            return new InteractionResultHolder(InteractionResult.Fail, blank);
        if (level.IsClientSide)
            return new InteractionResultHolder(InteractionResult.Success, blank);
        if (!TryChart(level, player, out ItemInstance map))
            return new InteractionResultHolder(InteractionResult.Fail, blank);
        level.PlaySound(null, player.X, player.Y, player.Z, SoundEvents.UICartographyTableTakeResult,
            SoundSource.Players, 1.0f, 1.0f, TwilightSounds.Range);
        if (!player.Abilities.Instabuild)
            blank.Shrink(1);
        if (blank.IsEmpty())
            return new InteractionResultHolder(InteractionResult.Success, map);
        if (!player.Inventory.Add(map))
            player.Drop(map, false);
        return new InteractionResultHolder(InteractionResult.Success, blank);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    protected virtual bool CanChart(Level level, Player player) => true;

    protected abstract bool TryChart(Level level, Player player, out ItemInstance map);
}
