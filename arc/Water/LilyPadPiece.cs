using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Water;

public sealed class LilyPadPiece : IStringRepresentable
{
    private readonly string _name;
    private readonly int _east;
    private readonly int _south;

    private LilyPadPiece(string name, int index, int east, int south)
    {
        _name = name;
        Index = index;
        _east = east;
        _south = south;
    }

    internal static LilyPadPiece[] Values { get; } =
    {
        new("nw", 0, 0, 0), new("ne", 1, 1, 0), new("se", 2, 1, 1), new("sw", 3, 0, 1)
    };

    internal int Index { get; }

    internal static HashSet<LilyPadPiece> All => new(Values);

    internal BlockPos From(BlockPos corner) => corner.Offset(_east, 0, _south);

    internal BlockPos CornerOf(BlockPos pos) => pos.Offset(-_east, 0, -_south);

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
