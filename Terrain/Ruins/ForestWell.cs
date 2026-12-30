using System.Collections.Generic;
using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Landmarks.Templates;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Ruins;

internal abstract class ForestWell : TemplateRuin
{
    private readonly string _name;

    protected ForestWell(string name) => _name = Folder + "well/" + name;

    protected sealed override string PickName(Random random) => _name + "_top";

    protected sealed override void Build(PieceCanvas canvas, TemplateSpot spot)
    {
        var changes = new List<BlockChange> { AgedMasonry.Cobblestone, AgedMasonry.StoneBricks };
        WoodPalettes.AddSwap(changes, "oak", canvas.Random);
        Lay(canvas, spot, changes.ToArray());
        changes.Add(GroundBlending.Rule);
        ForestTemplate shaft = ForestTemplates.Get(_name + "_bottom");
        Lay(canvas, spot.Join(shaft, spot.Corner.Below(shaft.Size.Y)), changes.ToArray());
    }
}
