using ArcTwilightForest.Critters;
using ArcTwilightForest.Rendering.Drawing;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Critters;

internal static class CritterPose
{
    private const float HalfTurn = 180.0f;

    internal static bool TryEnter(CritterBlockEntity critter, double x, double y, double z, int turn)
    {
        BlockState state = critter.Level.GetBlockState(critter.Pos);
        if (state.GetBlock() is not CritterBlock)
            return false;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        Turn(state.GetValue(DirectionalBlock.Facing), critter.RestingDegrees, turn);
        return true;
    }

    internal static void EnterItem(int turn)
    {
        GlStateManager.PushMatrix();
        Turn(Direction.North, 0.0f, turn);
    }

    private static void Turn(Direction facing, float restingDegrees, int turn)
    {
        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        FacingTurn.Apply(facing);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(HalfTurn + restingDegrees - turn, 0.0f, 1.0f, 0.0f);
    }
}
