using System;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Trophies;

internal sealed class TrophyKind
{
    internal TrophyKind(string boss, TrophyRank rank, int signal, TrophyCry cry, Action<ServerLevel, BlockPos> spark)
    {
        Name = boss + "_trophy";
        WallName = boss + "_wall_trophy";
        Rank = rank;
        Signal = signal;
        Cry = cry;
        Spark = spark;
    }

    internal string Name { get; }
    internal string WallName { get; }
    internal TrophyRank Rank { get; }
    internal int Signal { get; }
    internal TrophyCry Cry { get; }
    internal TrophyCry? RareCry { get; init; }
    internal Action<ServerLevel, BlockPos> Spark { get; }
    internal TrophyOutline Outline { get; init; } = TrophyOutline.Head;
    internal bool IsFloating => Outline == TrophyOutline.Floating;
    internal StandingTrophyBlock Floor { get; private set; }
    internal WallTrophyBlock Wall { get; private set; }
    internal Item Item { get; private set; }

    internal void Build()
    {
        Floor = new StandingTrophyBlock(this);
        Wall = new WallTrophyBlock(this);
        Item = new ArcItemSettings().EquipmentSlot(stack => EquipmentSlot.Head).Apply(new TrophyItem(this));
    }
}
