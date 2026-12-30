using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed record RoomOffer(Func<int, Direction, BlockPos, StrongholdPiece> Make, int Weight, int Limit = 0,
    int LowestDepth = 0)
{
    internal bool IsEndless => Limit == 0;
}
