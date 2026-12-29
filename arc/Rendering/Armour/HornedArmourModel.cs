using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Armour;

internal sealed class HornedArmourModel : ForestArmourModel
{
    private const float SpikeGrow = 0.25f;

    private static readonly PieceBox s_rightHorn = new(24, 0, -5.5f, -1.5f, -1.5f, 5, 3, 3);
    private static readonly PieceBox s_rightTip = new(54, 16, -3.5f, -1.0f, -1.0f, 3, 2, 2);
    private static readonly PieceBox s_leftHorn = new(24, 0, 0.5f, -1.5f, -1.5f, 5, 3, 3) { IsMirrored = true };
    private static readonly PieceBox s_leftTip = new(54, 16, 0.5f, -1.0f, -1.0f, 3, 2, 2);
    private static readonly PieceBox s_spike = new(0, 0, -1.0f, -1.0f, -1.0f, 2, 2, 2);

    private HornedArmourModel(float grow, float hornSweep, float hornLift, float tipSweep) : base(grow)
    {
        ModelPart right = AddPiece(Head, s_rightHorn, SpikeGrow,
            new PiecePose(-4.0f, -6.5f, 0.0f, 0.0f, -hornSweep, hornLift));
        AddPiece(right, s_rightTip, SpikeGrow, new PiecePose(-4.5f, 0.0f, 0.0f, 0.0f, -tipSweep, hornLift));
        ModelPart left = AddPiece(Head, s_leftHorn, SpikeGrow,
            new PiecePose(4.0f, -6.5f, 0.0f, 0.0f, hornSweep, -hornLift));
        AddPiece(left, s_leftTip, SpikeGrow, new PiecePose(4.5f, 0.0f, 0.0f, 0.0f, tipSweep, -hornLift));
        AddPiece(RightArm, s_spike, SpikeGrow, new PiecePose(-3.75f, -2.5f, 3.0f, 45.0f, 10.0f, 35.0f));
        AddPiece(LeftArm, s_spike, SpikeGrow, new PiecePose(3.75f, -2.5f, 3.0f, -45.0f, -10.0f, 55.0f));
        AddPiece(RightLeg, s_spike, SpikeGrow, new PiecePose(-2.5f, 11.0f, 3.0f, 0.0f, -45.0f));
        AddPiece(LeftLeg, s_spike, SpikeGrow, new PiecePose(2.5f, 11.0f, 3.0f, 0.0f, 45.0f));
        CompileSkinnedDrawlist();
    }

    internal static HornedArmourModel MakeKnightmetal(float grow) => new(grow, 15.0f, 10.0f, 0.0f);

    internal static HornedArmourModel MakePhantom(float grow) => new(grow, 25.0f, 45.0f, 15.0f);
}
