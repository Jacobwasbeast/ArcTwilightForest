using System;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Gear;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

internal sealed class KnightSummons : BossSummons
{
    private const int Knights = 6;
    private const double Distance = 4.0;

    internal KnightSummons() : base(level => new KnightPhantom(level), CandleFlames.Ominous)
    {
        Lowest = -2;
    }

    internal override bool Summon(Level level, BlockPos pos)
    {
        for (int i = 0; i < Knights; ++i)
        {
            var knight = (KnightPhantom)Place(level, pos, pos);
            double angle = i * 2.0 * Math.PI / Knights;
            knight.MoveTo(knight.X + Math.Cos(angle) * Distance, pos.Y, knight.Z + Math.Sin(angle) * Distance,
                knight.YRot, 0.0f);
            knight.Enlist(i);
            if (i == Knights - 1 && level.GetDifficulty() == Difficulty.Hard)
                knight.SetItemSlot(EquipmentSlot.Offhand, new ItemInstance(TwilightGear.KnightmetalShield));
            level.AddEntity(knight);
        }

        return true;
    }
}
