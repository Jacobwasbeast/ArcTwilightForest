using ArcTwilightForest.Candles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichSummons : BossSummons
{
    private const int FirstRest = 40;

    internal LichSummons() : base(level => new Lich(level), CandleFlames.Ominous)
    {
        Lowest = -4;
    }

    internal override bool Summon(Level level, BlockPos pos)
    {
        BlockPos feet = pos;
        while (feet.Y > 0 && level.IsEmptyBlock(feet.Below()))
            feet = feet.Below();
        feet = feet.Above();
        var lich = (Lich)Place(level, feet, feet);
        lich.AttackRest = FirstRest;
        lich.DimCandles();
        return level.AddEntity(lich);
    }
}
