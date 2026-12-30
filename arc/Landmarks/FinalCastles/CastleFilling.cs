using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class CastleFilling : TemplatePiece
{
    private const string Folder = "final_castle/temp/";
    private const string JointFolder = "final_castle/";

    private CastleFilling(JoinedTemplate join) : base(join.Spot.Box, new TemplateLayer(join.Spot))
    {
    }

    internal static void Add(LandmarkLayout layout, string template, string joint, BlockPos pos, Direction front,
        Direction top)
    {
        if (JoinedTemplate.Find(Folder + template, pos, front, top, JointFolder + joint, layout.Random) is { } join)
            layout.Add(new CastleFilling(join));
    }
}
