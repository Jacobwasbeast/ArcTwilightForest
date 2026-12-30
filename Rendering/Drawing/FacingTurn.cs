using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Drawing;

internal static class FacingTurn
{
    private const float RightAngle = 90.0f;
    private const float HalfTurn = 180.0f;

    internal static void Apply(Direction facing)
    {
        if (facing == Direction.UP)
            return;
        if (facing == Direction.Down)
        {
            GlStateManager.Rotatef(HalfTurn, 1.0f, 0.0f, 0.0f);
            return;
        }

        GlStateManager.Rotatef(RightAngle, 1.0f, 0.0f, 0.0f);
        float roll = facing == Direction.North ? HalfTurn
            : facing == Direction.West ? RightAngle
            : facing == Direction.East ? -RightAngle
            : 0.0f;
        GlStateManager.Rotatef(roll, 0.0f, 0.0f, 1.0f);
    }
}
