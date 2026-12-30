using System;
using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Shapes;

internal readonly struct RestPose
{
    private const float Shoulder = 5.0f;

    private readonly ModelPart _part;
    private readonly float _x;
    private readonly float _y;
    private readonly float _z;

    internal RestPose(ModelPart part)
    {
        _part = part;
        _x = part.X;
        _y = part.Y;
        _z = part.Z;
    }

    internal void Restore() => Place(_x, _z);

    internal void RestoreArm()
    {
        float width = Math.Abs(_x) / Shoulder;
        Place(_part.X * width, _part.Z * width + _z);
    }

    private void Place(float x, float z)
    {
        _part.X = x;
        _part.Y = _y;
        _part.OriginalY = _y;
        _part.Z = z;
    }
}
