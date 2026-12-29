using System;
using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Rendering.Connected;

internal sealed class JoinedStyle
{
    private readonly List<string> _names;
    private Block[] _blocks;

    internal JoinedStyle(string joinedTexture, List<string> names, bool hasBase, int tint, int emission,
        bool isCarpet = false)
    {
        JoinedTexture = joinedTexture;
        _names = names;
        HasBase = hasBase;
        Tint = tint;
        Emission = emission;
        IsCarpet = isCarpet;
    }

    internal string JoinedTexture { get; }
    internal bool HasBase { get; }
    internal int Tint { get; }
    internal int Emission { get; }
    internal bool IsCarpet { get; }

    internal bool Joins(Block block)
    {
        _blocks ??= _names.ConvertAll(name => Registry.Blocks.Get(new Identifier(name))).ToArray();
        return Array.IndexOf(_blocks, block) >= 0;
    }
}
