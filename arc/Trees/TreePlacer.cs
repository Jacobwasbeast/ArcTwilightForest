using System.Collections.Generic;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees;

internal sealed class TreePlacer
{
    private readonly TreePalette _palette;
    private readonly int _flags;
    private readonly BoundingBox _clip;
    private readonly List<BlockPos> _leaves = new();
    private readonly List<BlockPos> _trunk = new();

    internal TreePlacer(Level level, Random random, TreePalette palette, bool notifies,
        BoundingBox clip = null)
    {
        Level = level;
        Random = random;
        _palette = palette;
        _flags = notifies ? Block.UpdateAll : Block.UpdateClients;
        _clip = clip;
        Foot = new BlockPos(0, int.MaxValue, 0);
    }

    internal Level Level { get; }
    internal Random Random { get; }
    internal IReadOnlyList<BlockPos> Leaves => _leaves;
    internal IReadOnlyList<BlockPos> Trunk => _trunk;
    internal BlockPos Foot { get; private set; }

    internal bool Covers(BlockPos pos) => _clip == null || _clip.IsInside(pos);

    internal bool PlaceLog(BlockPos pos)
    {
        if (!Covers(pos) || !TreeSpace.IsFree(Level.GetBlockState(pos)))
            return false;
        ForceLog(pos);
        return true;
    }

    internal void PlaceWood(BlockPos pos)
    {
        if (PlaceIfFree(pos, _palette.Wood))
            _trunk.Add(pos);
    }

    internal void PlaceLeaf(BlockPos pos)
    {
        if (PlaceIfFree(pos, _palette.Leaves))
            _leaves.Add(pos);
    }

    internal void ForceLog(BlockPos pos)
    {
        if (pos.Y < Foot.Y)
            Foot = pos;
        Place(pos, _palette.Log);
        _trunk.Add(pos);
    }

    internal void PlaceCore(BlockPos pos, Block core) => Place(pos, core.DefaultBlockState);

    internal void DrawWood(BlockPos from, BlockPos to)
    {
        var line = new VoxelLine(from, to);
        while (line.MoveNext())
            PlaceWood(line.Current);
    }

    internal void PlaceWoodAround(BlockPos pos)
    {
        PlaceWood(pos.East());
        PlaceWood(pos.West());
        PlaceWood(pos.South());
        PlaceWood(pos.North());
    }

    internal void Place(BlockPos pos, BlockState state)
    {
        if (Covers(pos))
            ForestEdits.Set(Level, pos, state, _flags);
    }

    internal void ReplaceWithLog(BlockPos pos) => Replace(pos, _palette.Log);

    internal void ReplaceWithWood(BlockPos pos) => Replace(pos, _palette.Wood);

    internal void ReplaceWithLeaf(BlockPos pos) => Replace(pos, _palette.Leaves);

    internal void ReplaceWithRoot(BlockPos pos) => Replace(pos, TwilightWoods.Root.DefaultBlockState);

    private void Replace(BlockPos pos, BlockState state)
    {
        if (Covers(pos) && TreeSpace.IsGroundOrFlower(Level.GetBlockState(pos)))
            Place(pos, state);
    }

    private bool PlaceIfFree(BlockPos pos, BlockState state)
    {
        if (!Covers(pos) || !TreeSpace.IsFree(Level.GetBlockState(pos)))
            return false;
        Place(pos, state);
        return true;
    }
}
