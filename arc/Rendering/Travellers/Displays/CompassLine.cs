using System;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Travellers.Displays;

internal sealed class CompassLine : DisplayLine
{
    private int _x = int.MinValue;
    private int _y;
    private int _z;

    internal CompassLine() : base(null, 1, 1)
    {
    }

    protected override bool HasChanged(LocalPlayer player)
    {
        int x = Mth.Floor(player.X);
        int y = Mth.Floor(player.Y);
        int z = Mth.Floor(player.Z);
        if (x == _x && y == _y && z == _z)
            return false;
        _x = x;
        _y = y;
        _z = z;
        return true;
    }

    protected override string Describe(LocalPlayer player) => FormattableString.Invariant($"{_x}, {_y}, {_z}");
}
