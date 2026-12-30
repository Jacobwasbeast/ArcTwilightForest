using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Templates;

internal readonly record struct TemplateJoint(BlockPos Pos, Direction Front, Direction Top, string Name, string Target,
    string Pool, int Priority)
{
    internal Direction Heading => Front.Axis == DirectionAxis.Y ? Top : Front;
}
