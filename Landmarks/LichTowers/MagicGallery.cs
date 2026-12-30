using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Paintings;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class MagicGallery : TowerPart
{
    private const string ArtMarker = "painting";
    private const string Folder = "lich_tower/gallery/";
    private const int PaintingTries = 2;

    private readonly int _art;

    internal MagicGallery(JoinedTemplate join) : base(join, PartRole.Indoors, TowerMasonry.Room) =>
        _art = PaintingArts.Find(join.Name[Folder.Length..]);

    internal override void Build(PieceCanvas canvas)
    {
        ClearDoorway(canvas);
        base.Build(canvas);
    }

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
        if (marker != ArtMarker)
        {
            TowerPaintings.Hang(canvas, marker, pos, Rotation, PaintingTries, 1);
            return;
        }

        var painting = new MagicPaintingEntity(canvas.Level, pos);
        painting.TryHang(Turn(Direction.South), _art);
        canvas.Level.AddEntity(painting);
    }

    private void ClearDoorway(PieceCanvas canvas)
    {
        BlockPos door = Join.Source.Pos;
        Direction right = Join.Source.Front.GetCounterClockWise();
        int span = right.Axis == DirectionAxis.X ? Box.GetXSpan() : Box.GetZSpan();
        bool isWide = (span & 1) == 0;
        BlockPos left = door.Relative(Join.Source.Front.GetClockWise());
        BlockPos far = door.Relative(right, isWide ? 2 : 1);
        RemoveBanister(canvas, left);
        RemoveBanister(canvas, left.Above());
        RemoveBanister(canvas, far);
        RemoveBanister(canvas, far.Below());
        if (isWide)
            RemoveBanister(canvas, door.Relative(right).Below());
    }
}
