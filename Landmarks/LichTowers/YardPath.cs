using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class YardPath : YardGround
{
    private const float Feather = 2.5f;
    private const float Scale = 0.35f;
    private const float Offset = -1.0f;
    private const float FenceScale = 0.15f;
    private const float FenceDrop = 1024.0f;
    private const float FenceGap = 0.15f;
    private const int OpenLength = 4;

    internal YardPath(BoundingBox box, Direction facing) : base(box, facing, Feather, Scale, Offset)
    {
    }

    internal override int Order => LaterYard;

    protected override void Pave(PieceCanvas canvas, BlockPos pos)
    {
        canvas.Put(GameBlocks.GrassPath.DefaultBlockState, pos);
        Clear(canvas, pos.Above());
        Clear(canvas, pos.Above(2));
    }

    protected override void Trim(PieceCanvas canvas, BlockPos pos)
    {
        if (IsAtDoor(pos))
            return;
        float noise = SimplexNoise.Sample(pos.X * FenceScale, pos.Y * FenceScale - FenceDrop, pos.Z * FenceScale) *
                      0.5f;
        if (MathF.Abs(noise) <= FenceGap)
            return;
        int inset = noise > 0.0f ? 1 : 0;
        bool isAlongZ = Facing.Axis == DirectionAxis.Z;
        int across = isAlongZ ? pos.X : pos.Z;
        if (across == (isAlongZ ? Box.X0 : Box.Z0) + inset || across == (isAlongZ ? Box.X1 : Box.Z1) - inset)
            canvas.Put(GameBlocks.SpruceFence.DefaultBlockState, pos.Above());
    }

    private bool IsAtDoor(BlockPos pos)
    {
        if (Facing == Direction.South)
            return pos.Z < Box.Z0 + OpenLength;
        if (Facing == Direction.North)
            return pos.Z > Box.Z1 - OpenLength;
        return Facing == Direction.East ? pos.X < Box.X0 + OpenLength : pos.X > Box.X1 - OpenLength;
    }
}
