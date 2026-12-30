using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Woods;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class TowerFoyer : TowerPart
{
    private const string FirstChest = "chest_a@";
    private const string SecondChest = "chest_b@";

    private readonly string _chest;

    internal TowerFoyer(JoinedTemplate join, bool usesFirstChest) : base(join,
        new PartRole(0, BeardKind.Box, 1, PartRole.EmptySpawns, true), TowerMasonry.Aged)
    {
        _chest = usesFirstChest ? FirstChest : SecondChest;
    }

    internal Direction Outward => Turn(Direction.South);
    internal int Ground => Box.Y0 + GroundDelta;

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        if (!marker.StartsWith(_chest))
            return;
        canvas.PlaceChest(TowerLoot.Room, Turn(Direction.ByName(marker[_chest.Length..])), pos);
        canvas.Put(TwilightWoods.Canopy.Planks.DefaultBlockState, pos.Below());
    }
}
