using ArcTwilightForest.Notices;
using ArcTwilightForest.Trinkets;
using ConsolesForever.Client.Players;

namespace ArcTwilightForest.Rendering.Travellers.Displays;

internal sealed class MoonLine : DisplayLine
{
    private const int Unset = -1;

    private int _phase = Unset;
    private bool _isKnown;

    internal MoonLine() : base("moon", 4, 2)
    {
    }

    protected override bool HasChanged(LocalPlayer player)
    {
        int phase = GetIcon(player);
        bool isKnown = player.Level.Dimension.IsNaturalDimension();
        if (phase == _phase && isKnown == _isKnown)
            return false;
        _phase = phase;
        _isKnown = isKnown;
        return true;
    }

    protected override string Describe(LocalPlayer player) => HoverLines.Fill(MoonDialItem.FindPhaseKey(player.Level));

    protected override bool HasIcon(LocalPlayer player) => true;

    protected override int GetIcon(LocalPlayer player) => player.Level.GetMoonPhase();
}
