using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Ruins;

internal abstract class TemplateRuin : Feature
{
    protected const string Folder = "feature/";

    private const int ChunkWidth = 16;

    protected TemplateRuin() : base(false)
    {
    }

    protected virtual int Lift => 0;

    public sealed override bool Place(Level level, Random random, BlockPos origin)
    {
        ForestTemplate template = ForestTemplates.Get(PickName(random));
        Rotation rotation = Rotation.GetRandom(random);
        Mirror mirror = Mirror.Values[random.NextInt(Mirror.Values.Length)];
        BoundingBox frame = new TemplateSpot(template, default, rotation, mirror).Box;
        var size = new BlockPos(frame.GetXSpan(), frame.GetYSpan(), frame.GetZSpan());
        int left = origin.X & -ChunkWidth;
        int front = origin.Z & -ChunkWidth;
        int x = left + random.NextInt(ChunkWidth - size.X);
        int z = front + random.NextInt(ChunkWidth - size.Z);
        if (!RuinGround.TryLevel(level, x, z, size, false, out int floor))
            return false;
        var corner = new BlockPos(x - frame.X0, floor + Lift - frame.Y0, z - frame.Z0);
        var clip = new BoundingBox(left, 1, front, left + ChunkWidth - 1, Level.MaxBuildHeight - 1,
            front + ChunkWidth - 1);
        Build(new PieceCanvas(level, clip, random), new TemplateSpot(template, corner, rotation, mirror));
        return true;
    }

    protected abstract string PickName(Random random);

    protected abstract void Build(PieceCanvas canvas, TemplateSpot spot);

    protected virtual void Furnish(PieceCanvas canvas, TemplateSpot spot, string marker, BlockPos pos)
    {
    }

    protected void Lay(PieceCanvas canvas, TemplateSpot spot, params BlockChange[] changes)
    {
        spot.Place(canvas, changes);
        foreach (TemplateMarker marker in spot.FindMarkers(canvas.Clip))
            Furnish(canvas, spot, marker.Name, marker.Pos);
    }

    protected static Direction ReadSide(char letter) => letter switch
    {
        'E' => Direction.East,
        'S' => Direction.South,
        'W' => Direction.West,
        _ => Direction.North
    };
}
