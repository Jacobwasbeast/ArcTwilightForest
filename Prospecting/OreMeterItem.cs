using System.Collections.Generic;
using Arc.Api.Tags;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Prospecting;

public sealed class OreMeterItem : UncommonItem
{
    private const string Texts = "misc.twilightforest.ore_meter_";
    private const float Volume = 0.5f;
    private const float LowestPitch = 0.9f;
    private const float PitchRange = 0.1f;
    private const float ClickVolume = 0.25f;
    private const float ClickPitch = 0.75f;

    private static readonly Tag<Block> s_targets =
        TagRegistry.Block(TwilightRegistry.Id("ore_meter_targetable"));

    internal OreMeterItem()
    {
        SetMaxStackSize(1);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity entity, int slot, bool selected)
    {
        if (!level.IsClientSide && OreMeterData.IsScanning(itemInstance))
            OreMeterData.Step(itemInstance, level);
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance meter = player.GetItemInHand(hand);
        if (OreMeterData.IsScanning(meter))
            return new InteractionResultHolder(InteractionResult.Pass, meter);
        if (level.IsClientSide)
            return new InteractionResultHolder(InteractionResult.Success, meter);
        if (player.IsSneaking())
        {
            ChangeRange(level, player, meter);
        }
        else
        {
            var origin = new BlockPos(player.X, player.Y, player.Z);
            OreMeterData.Begin(meter, level, origin.X >> 4, origin.Z >> 4);
            Play(level, player, TwilightSounds.OreMeterCrackle);
        }

        return new InteractionResultHolder(InteractionResult.Success, meter);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        Block block = level.GetBlock(pos);
        if (!player.IsSneaking() || !s_targets.Contains(block))
            return InteractionResult.Pass;
        if (simulate)
            return InteractionResult.Success;
        if (level.IsClientSide)
        {
            player.DisplayClientMessage(HoverLines.Fill(Texts + "set_block", HoverLines.NameOf(block)), true);
            return InteractionResult.Success;
        }

        OreMeterData.SetFilter(player.GetItemInHand(hand), block);
        Play(level, player, TwilightSounds.OreMeterTarget);
        return InteractionResult.Success;
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        if (OreMeterData.GetFilter(itemInstance) is { } filter)
            HoverLines.AddPlain(lines, HoverLines.Fill(Texts + "targeted_block", HoverLines.NameOf(filter)));
    }

    internal static void Play(Level level, Player player, SoundEvent sound)
    {
        level.PlaySound(null, player.X, player.Y, player.Z, sound, SoundSource.Players, Volume,
            level.Random.NextFloat() * PitchRange + LowestPitch, TwilightSounds.Range);
    }

    private static void ChangeRange(Level level, Player player, ItemInstance meter)
    {
        int range = (OreMeterData.GetRange(meter) + 1) % (OreMeterData.MostRange + 1);
        OreMeterData.SetRange(meter, range);
        PlayerNotice.Tell(player, Texts + "new_range", range);
        level.PlaySound(null, player.X, player.Y, player.Z, SoundEvents.ComparatorClick, SoundSource.Players,
            ClickVolume, ClickPitch + range * PitchRange, TwilightSounds.Range);
    }
}
