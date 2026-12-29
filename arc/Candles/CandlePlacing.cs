using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Candles;

internal static class CandlePlacing
{
    internal static void PlaySound(Level level, BlockPos pos) =>
        level.PlaySound(null, pos, SoundType.Cloth.PlaceSound, SoundSource.Blocks, 1.0f,
            level.Random.NextFloat() * 0.1f + 0.9f, TwilightSounds.Range);

    internal static void GiveBack(Player player, CandleColour colour)
    {
        ItemInstance candle = colour.MakeItem(1);
        if (player.Abilities.Instabuild && player.Inventory.Contains(candle))
            return;
        if (player.AddItem(candle) == 0 && !player.Abilities.Instabuild)
            player.Drop(candle, false);
    }
}
