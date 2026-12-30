using System;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class SpikedBallModel : Model
{
    private const float Scale = 0.0625f;
    private const int SpikeU = 24;
    private const float Quarter = MathF.PI / 4.0f;
    private const float Minor = -35.0f * MathF.PI / 180.0f;
    private const float Major = -55.0f * MathF.PI / 180.0f;

    private static readonly (float X, float Y, float Z, float XRot, float YRot, float ZRot)[] s_spikes =
    {
        (0, -9, 0, 0, 0, 0),
        (0, -8, 4, Quarter, 0, 0),
        (4, -8, 4, Major, Quarter, 0),
        (4, -8, 0, 0, 0, Quarter),
        (4, -8, -4, Minor, -Quarter, 0),
        (0, -8, -4, Quarter, 0, 0),
        (-4, -8, -4, Minor, Quarter, 0),
        (-4, -8, 0, 0, 0, Quarter),
        (-4, -8, 4, Major, -Quarter, 0),
        (0, -4, 4, 0, 0, 0),
        (4, -4, 5, 0, Quarter, 0),
        (5, -4, 0, 0, 0, 0),
        (4, -4, -4, 0, Quarter, 0),
        (0, -4, -5, 0, 0, 0),
        (-4, -4, -4, 0, Quarter, 0),
        (-5, -4, 0, 0, 0, 0),
        (-4, -4, 4, 0, Quarter, 0),
        (0, 1, 0, 0, 0, 0),
        (0, 0, 4, Quarter, 0, 0),
        (4, 0, 4, Minor, Quarter, 0),
        (4, 0, 0, 0, 0, Quarter),
        (4, 0, -4, Major, -Quarter, 0),
        (0, 0, -4, Quarter, 0, 0),
        (-4, 0, -4, Major, Quarter, 0),
        (-4, 0, 0, 0, 0, Quarter),
        (-4, 0, 4, Minor, -Quarter, 0)
    };

    private readonly ModelPart _ball;
    private readonly ModelPart _link;

    internal SpikedBallModel()
    {
        TexWidth = 32;
        TexHeight = 16;
        _ball = new ModelPart(this, 0, 0);
        _ball.AddBox(-4, -8, -4, 8, 8, 8);
        foreach ((float x, float y, float z, float xRot, float yRot, float zRot) in s_spikes)
        {
            ModelPart spike = MakeSpike();
            spike.SetPos(x, y, z);
            (spike.XRot, spike.YRot, spike.ZRot) = (xRot, yRot, zRot);
            _ball.AddChild(spike);
        }

        _link = MakeSpike();
    }

    internal static ResourceLocation Texture { get; } = new(TwilightForestMod.Id, "entity/block_and_chain");

    internal void DrawBall() => _ball.Render(Scale, true, false);

    internal void DrawLink() => _link.Render(Scale, true, false);

    private ModelPart MakeSpike()
    {
        var spike = new ModelPart(this, SpikeU, 0);
        spike.AddBox(-1, -1, -1, 2, 2, 2);
        return spike;
    }
}
