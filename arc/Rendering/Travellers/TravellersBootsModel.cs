using ArcTwilightForest.Rendering.Armour;

namespace ArcTwilightForest.Rendering.Travellers;

internal sealed class TravellersBootsModel : ForestArmourModel
{
    private const float Grow = 0.5f;

    private static readonly PieceBox s_bump = new(24, 0, -0.5f, -1.0f, 0.0f, 4, 3, 1);
    private static readonly PiecePose s_toe = new(-1.5f, 10.0f, -4.0f);

    internal TravellersBootsModel() : base(Grow)
    {
        AddPiece(RightLeg, s_bump, Grow, s_toe);
        AddPiece(LeftLeg, s_bump with { IsMirrored = true }, Grow, s_toe);
        CompileSkinnedDrawlist();
    }
}
