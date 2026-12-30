using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcTwilightForest.Fields;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal sealed class FieldFace
{
    private readonly int _link;
    private readonly int _parents;
    private readonly bool _isJoined;

    internal FieldFace(JsonValue condition, Direction side, JavaModelQuad quad)
    {
        Side = side;
        Quad = quad;
        _link = FieldLink.IndexOf(condition.Members["direction"].Text);
        _isJoined = condition.Members["if"].Text == "true";
        foreach (JsonValue parent in condition.Members["parents"].Items)
            _parents |= 1 << FieldLink.IndexOf(parent.Text);
        Mirrored = FieldLink.Mirror(_link, side.Axis);
    }

    internal Direction Side { get; }
    internal JavaModelQuad Quad { get; }
    private int Mirrored { get; }

    internal bool IsShown(int links, IReadOnlyList<int> linksBeside)
    {
        if ((links & _parents) != _parents || (links & 1 << _link) != 0 != _isJoined)
            return false;
        return !_isJoined || Mirrored == _link || (linksBeside[Side.Data3D] & 1 << Mirrored) == 0;
    }
}
