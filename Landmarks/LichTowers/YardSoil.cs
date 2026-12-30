using ArcTwilightForest.Geometry;
using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class YardSoil : YardGround
{
    private const float Feather = 8.0f;
    private const float Scale = 0.1f;
    private const float PatchScale = Scale * 2.5f;
    private const float PatchLift = 1024.0f;
    private const float SpeckChance = 0.25f;
    private const float CoarseShare = 0.6f;
    private const float PlainShare = 0.4f;
    private const float BushChance = 0.0125f;

    internal YardSoil(BoundingBox box, Direction facing) : base(box, facing, Feather, Scale, 0.0f)
    {
    }

    internal override BeardKind Beard => BeardKind.Box;
    internal override int Order => int.MinValue;

    protected override void Pave(PieceCanvas canvas, BlockPos pos)
    {
        Random random = canvas.Random;
        canvas.Put(PickSoil(pos, random).DefaultBlockState, pos);
        if (random.NextFloat() < BushChance)
            canvas.Put(GameBlocks.DeadBush.DefaultBlockState, pos.Above());
        else
            Clear(canvas, pos.Above());
        Clear(canvas, pos.Above(2));
    }

    private static Block PickSoil(BlockPos pos, Random random)
    {
        float roll = random.NextFloat();
        float share = roll < SpeckChance
            ? roll / SpeckChance
            : SimplexNoise.Sample(pos.X * PatchScale, pos.Y * PatchScale + PatchLift, pos.Z * PatchScale) * 0.5f + 0.5f;
        return share is > PlainShare and <= CoarseShare ? GameBlocks.Dirt : GameBlocks.CoarseDirt;
    }
}
