using System;
using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Woods;

internal sealed class HangingSignModel : Model
{
    private const int TextureWidth = 64;
    private const int TextureHeight = 32;
    private const float Scale = 0.0625f;
    private const float ChainReach = 5.0f;
    private const float ChainTop = -6.0f;
    private const float ChainTurn = MathF.PI / 4.0f;

    private readonly ModelPart _board;
    private readonly ModelPart _beam;
    private readonly ModelPart _joinedChains;
    private readonly ModelPart[] _chains;

    internal HangingSignModel()
    {
        TexWidth = TextureWidth;
        TexHeight = TextureHeight;
        _board = AddPart(0, 12, -7.0f, 0.0f, -1.0f, 14, 10, 2);
        _beam = AddPart(0, 0, -8.0f, -6.0f, -2.0f, 16, 2, 4);
        _joinedChains = AddPart(14, 6, -6.0f, -6.0f, 0.0f, 12, 6, 0);
        _chains = new[]
        {
            AddChain(0, -ChainReach, -ChainTurn), AddChain(6, -ChainReach, ChainTurn),
            AddChain(0, ChainReach, -ChainTurn), AddChain(6, ChainReach, ChainTurn)
        };
    }

    internal void Draw(bool hasBeam, bool isAttached)
    {
        _board.Render(Scale, true, false);
        if (hasBeam)
            _beam.Render(Scale, true, false);
        if (isAttached)
        {
            _joinedChains.Render(Scale, true, false);
            return;
        }

        foreach (ModelPart chain in _chains)
            chain.Render(Scale, true, false);
    }

    private ModelPart AddChain(int u, float x, float turn)
    {
        ModelPart chain = AddPart(u, 6, -1.5f, 0.0f, 0.0f, 3, 6, 0);
        chain.SetPos(x, ChainTop, 0.0f);
        chain.YRot = turn;
        return chain;
    }

    private ModelPart AddPart(int u, int v, float x, float y, float z, int width, int height, int depth)
    {
        var part = new ModelPart(this, u, v);
        part.AddBox(x, y, z, width, height, depth);
        return part;
    }
}
