namespace ArcTwilightForest.Rendering.Armour;

internal sealed class ArcticArmourModel : ForestArmourModel
{
    private const float HoodGrow = 0.5f;

    internal ArcticArmourModel(float grow) : base(grow)
    {
        AddPiece(Head, new PieceBox(0, 0, -1.0f, -2.0f, -1.0f, 1, 4, 1), HoodGrow, new PiecePose(-2.5f, -3.0f, -5.0f));
        AddPiece(Head, new PieceBox(0, 0, 0.0f, -2.0f, -1.0f, 1, 4, 1), HoodGrow, new PiecePose(2.5f, -3.0f, -5.0f));
        AddPiece(Head, new PieceBox(24, 0, -2.0f, -1.0f, -1.0f, 4, 1, 1), HoodGrow,
            new PiecePose(0.0f, -5.5f, -5.0f));
        AddPiece(Head, new PieceBox(24, 0, -2.0f, -1.0f, -1.0f, 4, 1, 1), HoodGrow, new PiecePose(0.0f, 0.5f, -5.0f));
        CompileSkinnedDrawlist();
    }
}
