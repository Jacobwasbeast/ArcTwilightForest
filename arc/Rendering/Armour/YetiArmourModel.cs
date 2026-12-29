using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Armour;

internal sealed class YetiArmourModel : ForestArmourModel
{
    private const float ToeShrink = 0.01f;
    private const float BaseSweep = 30.0f;
    private const float TipSweep = 20.0f;

    private static readonly PieceBox s_leftBase = new(52, 8, -3.0f, -1.5f, -1.5f, 3, 3, 3);
    private static readonly PieceBox s_leftTip = new(34, 10, -4.0f, -1.0f, -1.0f, 5, 2, 2);
    private static readonly PieceBox s_rightBase = new(52, 8, 0.0f, -1.5f, -1.5f, 3, 3, 3);
    private static readonly PieceBox s_rightTip = new(34, 10, -1.0f, -1.0f, -1.0f, 5, 2, 2);
    private static readonly PieceBox s_ruff = new(44, 0, -2.5f, 0.0f, -2.5f, 5, 2, 5);
    private static readonly PieceBox s_toe = new(26, 0, -2.0f, 0.0f, -1.0f, 4, 2, 1);

    internal YetiArmourModel(float grow) : base(grow)
    {
        Reshape(Head, -4.5f, -8.0f, -4.0f, 9, 8, 8, grow);
        Hat.Cubes.Clear();
        Reshape(Body, -4.0f, 0.0f, -2.0f, 8, 11, 4, grow);
        Reshape(RightArm, -3.0f, -2.0f, -2.0f, 4, 10, 4, grow);
        Reshape(LeftArm, -1.0f, -2.0f, -2.0f, 4, 10, 4, grow);
        AddHorns(-8.0f, 35.0f);
        AddHorns(-6.0f, 15.0f);
        AddHorns(-4.0f, -5.0f);
        AddShoe(RightLeg, grow);
        AddShoe(LeftLeg, grow);
        CompileSkinnedDrawlist();
    }

    private void AddHorns(float height, float lift)
    {
        ModelPart left = AddPiece(Head, s_leftBase, 0.0f,
            new PiecePose(-4.5f, height, -1.0f, 0.0f, -BaseSweep, lift));
        AddPiece(left, s_leftTip, 0.0f, new PiecePose(-3.0f, 0.0f, 0.0f, 0.0f, -TipSweep, lift));
        ModelPart right = AddPiece(Head, s_rightBase, 0.0f,
            new PiecePose(4.5f, height, -1.0f, 0.0f, BaseSweep, -lift));
        AddPiece(right, s_rightTip, 0.0f, new PiecePose(3.0f, 0.0f, 0.0f, 0.0f, TipSweep, -lift));
    }

    private void AddShoe(ModelPart leg, float grow)
    {
        AddPiece(leg, s_ruff, grow, new PiecePose(0.0f, 6.0f, 0.0f));
        AddPiece(leg, s_toe, grow - ToeShrink, new PiecePose(0.0f, 10.0f, -2.0f));
    }
}
