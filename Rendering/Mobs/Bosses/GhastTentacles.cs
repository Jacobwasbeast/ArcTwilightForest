using ConsolesForever.Client.Models;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class GhastTentacles
{
    private const int Count = 9;
    private const int Joints = 4;
    private const float Offset = 9.0f;
    private const float Twist = 0.4f;
    private const float TwistPace = 0.3f;

    private static readonly string[] s_joints = { "", "_extension", "_extension_2", "_tip" };
    private static readonly float[] s_rest = { 0.2f, 0.1f, 0.1f, 0.1f };
    private static readonly float[] s_pace = { 0.3335f, 0.4445f, 0.5555f, 0.6665f };
    private static readonly float[] s_bend = { 0.15f, 0.2f, 0.25f, 0.3f };

    private readonly ModelPart[] _parts = new ModelPart[Count * Joints];

    internal GhastTentacles(ModelPart body)
    {
        for (int i = 0; i < Count; ++i)
        {
            ModelPart parent = body;
            for (int joint = 0; joint < Joints; ++joint)
            {
                string name = "tentacle_" + i + s_joints[joint];
                parent = parent.Children.Find(child => child.Name == name);
                _parts[i * Joints + joint] = parent;
            }
        }
    }

    internal void Wave(float age)
    {
        for (int i = 0; i < Count; ++i)
        {
            float time = (age + i * Offset) / 2.0f;
            for (int joint = 0; joint < Joints; ++joint)
                _parts[i * Joints + joint].XRot = s_rest[joint] + Mth.Cos(time * s_pace[joint]) * s_bend[joint];
            _parts[i * Joints].YRot = Twist * Mth.Sin(time * TwistPace);
        }
    }
}
