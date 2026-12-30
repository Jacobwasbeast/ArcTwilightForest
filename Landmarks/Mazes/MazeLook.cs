using System;
using ConsolesForever.Blocks.States;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Mazes;

internal sealed class MazeLook
{
    internal int CorridorWidth { get; init; }
    internal int Tall { get; init; }
    internal int HeadHeight { get; init; }
    internal int RootDepth { get; init; }
    internal Func<Random, BlockState> Wall { get; init; }
    internal BlockState Head { get; init; }
    internal BlockState Root { get; init; }
    internal BlockState Pillar { get; init; }
    internal BlockState Door { get; init; }
    internal BlockState Torch { get; init; }
    internal float TorchChance { get; init; }
    internal IMazePost Post { get; init; }
}
