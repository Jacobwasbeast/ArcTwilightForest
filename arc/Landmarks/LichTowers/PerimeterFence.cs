using System.Collections.Generic;
using ArcTwilightForest.Ironwork;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class PerimeterFence : TowerPart
{
    private const float GuardChance = 0.25f;
    private const int LadderHeight = 4;

    private readonly BlockPos? _guardPost;

    internal PerimeterFence(JoinedTemplate join, Random random)
        : base(join, new PartRole(join.Spot.Box.Y1, BeardKind.Box, 2)) => _guardPost = PickPost(join, random);

    internal bool IsEnd => Join.Spare.Count == 1;

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        PlaceGuard(canvas);
        if (!IsEnd)
            return;
        Direction outside = Join.Source.Top.GetOpposite();
        BlockPos foot = Join.Source.Pos.Relative(outside);
        BlockState ladder = GameBlocks.Ladder.DefaultBlockState.SetValue(LadderBlock.Facing, outside);
        for (int y = 1; y <= LadderHeight; ++y)
            canvas.Put(ladder, foot.Above(y));
    }

    private static BlockPos? PickPost(JoinedTemplate join, Random random)
    {
        if (random.NextFloat() > GuardChance)
            return null;
        List<BlockPos> posts = join.Spot.FindBlocks(state =>
            state.GetBlock() is WroughtIronFenceBlock && WroughtIronFenceBlock.IsPost(state));
        return posts.Count == 0 ? null : posts[random.NextInt(posts.Count)];
    }

    private void PlaceGuard(PieceCanvas canvas)
    {
        if (_guardPost is not { } post)
            return;
        BlockPos beside = post.Relative(Join.Source.Top);
        if (canvas.Clip.IsInside(post) && canvas.Clip.IsInside(beside))
            LeashedGuards.Place(canvas.Level, post, beside.Below());
    }
}
