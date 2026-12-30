using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class JoinedTemplate
{
    private JoinedTemplate(string name, TemplateSpot spot, TemplateJoint source, List<TemplateJoint> spare)
    {
        Name = name;
        Spot = spot;
        Source = source;
        Spare = spare;
    }

    internal string Name { get; }
    internal TemplateSpot Spot { get; }
    internal TemplateJoint Source { get; }
    internal IReadOnlyList<TemplateJoint> Spare { get; }

    internal static JoinedTemplate Find(string name, TemplateJoint to, string joint, Random random) =>
        Find(name, to.Pos, to.Front, to.Top, joint, random);

    internal static JoinedTemplate Find(string name, BlockPos pos, Direction front, Direction top, string joint,
        Random random)
    {
        if (string.IsNullOrEmpty(name))
            return null;
        ForestTemplate template = ForestTemplates.Get(name);
        List<TemplateJoint> joints = Order(template.Joints, random);
        int match = joints.FindIndex(other => other.Name == joint && CanMeet(front, top, other));
        if (match < 0)
            return null;
        TemplateJoint own = joints[match];
        joints.RemoveAt(match);
        Rotation rotation = front.Axis == DirectionAxis.Y
            ? QuarterTurns.Between(own.Top, top)
            : QuarterTurns.Between(own.Front.GetOpposite(), front);
        var spot = new TemplateSpot(template, pos.Relative(front).Subtract(own.Pos), rotation, pivot: own.Pos);
        for (int i = 0; i < joints.Count; ++i)
            joints[i] = spot.Turn(joints[i]);
        return new JoinedTemplate(name, spot, spot.Turn(own), joints);
    }

    internal bool TryFind(string joint, out TemplateJoint found)
    {
        foreach (TemplateJoint spare in Spare)
        {
            if (spare.Name != joint)
                continue;
            found = spare;
            return true;
        }

        found = default;
        return false;
    }

    private static List<TemplateJoint> Order(IReadOnlyList<TemplateJoint> joints, Random random)
    {
        var shuffled = new List<TemplateJoint>(joints);
        Mth.Shuffle(shuffled, random);
        var ordered = new List<TemplateJoint>(shuffled.Count);
        foreach (TemplateJoint joint in shuffled)
        {
            int place = ordered.Count;
            while (place > 0 && ordered[place - 1].Priority < joint.Priority)
                --place;
            ordered.Insert(place, joint);
        }

        return ordered;
    }

    private static bool CanMeet(Direction front, Direction top, TemplateJoint other) =>
        CanMeet(front, other.Front) && CanMeet(top.GetOpposite(), other.Top);

    private static bool CanMeet(Direction source, Direction other) => source.Axis == DirectionAxis.Y
        ? source.GetOpposite() == other
        : other.Axis != DirectionAxis.Y;
}
