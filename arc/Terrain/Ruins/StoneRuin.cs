using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Landmarks.Templates;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Ruins;

internal sealed class StoneRuin : TemplateRuin
{
    private readonly BlockChange _aging;
    private readonly string[] _names;

    internal StoneRuin(BlockChange aging, params string[] names)
    {
        _aging = aging;
        _names = names;
    }

    protected override string PickName(Random random) => Folder + _names[random.NextInt(_names.Length)];

    protected override void Build(PieceCanvas canvas, TemplateSpot spot) => Lay(canvas, spot, _aging);
}
