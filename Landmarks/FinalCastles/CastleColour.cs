using ArcTwilightForest.Building;
using ArcTwilightForest.Castle;
using ArcTwilightForest.Fields;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class CastleColour
{
    private CastleColour(Block runes, Block door, Block field)
    {
        Runes = runes.DefaultBlockState;
        Door = door.DefaultBlockState;
        Field = field.DefaultBlockState;
    }

    internal static CastleColour Yellow { get; } =
        new(TwilightMasonry.YellowRunes, TwilightCastle.YellowDoor, TwilightFields.Green);

    internal static CastleColour Blue { get; } =
        new(TwilightMasonry.BlueRunes, TwilightCastle.BlueDoor, TwilightFields.Blue);

    internal static CastleColour Pink { get; } =
        new(TwilightMasonry.PinkRunes, TwilightCastle.PinkDoor, TwilightFields.Pink);

    internal static CastleColour Violet { get; } =
        new(TwilightMasonry.VioletRunes, TwilightCastle.VioletDoor, TwilightFields.Violet);

    internal BlockState Runes { get; }
    internal BlockState Door { get; }
    internal BlockState Field { get; }
}
