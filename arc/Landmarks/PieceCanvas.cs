using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks;

internal sealed class PieceCanvas
{
    private const int LowestBlock = 1;

    private readonly BoundingBox _box;
    private readonly Direction _facing;
    private readonly Rotation _rotation;

    internal PieceCanvas(Level level, BoundingBox clip, LandmarkPiece piece, Random random)
        : this(level, clip, piece.Box, piece.Facing, random)
    {
    }

    private PieceCanvas(Level level, BoundingBox clip, BoundingBox box, Direction facing, Random random)
    {
        Level = level;
        Clip = clip;
        Random = random;
        _box = box;
        _facing = facing;
        _rotation = GetRotation(facing);
    }

    internal Level Level { get; }
    internal BoundingBox Clip { get; }
    internal Random Random { get; }

    internal PieceCanvas Turn(Rotation rotation) =>
        new(Level, Clip, _box, _facing == null ? null : rotation.Rotate(_facing), Random);

    internal BlockPos Find(int x, int y, int z) => Locate(_box, _facing, x, y, z);

    internal bool Contains(int x, int y, int z) => Clip.IsInside(Find(x, y, z));

    internal BlockState Get(int x, int y, int z)
    {
        BlockPos pos = Find(x, y, z);
        return Clip.IsInside(pos) ? Level.GetBlockState(pos) : GameBlocks.Air.DefaultBlockState;
    }

    internal void Set(BlockState state, int x, int y, int z)
    {
        BlockPos pos = Find(x, y, z);
        if (Clip.IsInside(pos) && pos.Y >= LowestBlock)
            Level.SetBlock(pos, Turn(state), Block.UpdateClients, false);
    }

    internal void Fill(BlockState state, int x0, int y0, int z0, int x1, int y1, int z1)
    {
        for (int y = y0; y <= y1; ++y)
        for (int x = x0; x <= x1; ++x)
        for (int z = z0; z <= z1; ++z)
            Set(state, x, y, z);
    }

    internal void Clear(int x0, int y0, int z0, int x1, int y1, int z1) =>
        Fill(GameBlocks.Air.DefaultBlockState, x0, y0, z0, x1, y1, z1);

    internal void SetSpawner(ulong mob, int x, int y, int z) => SetSpawner(mob, Find(x, y, z));

    internal void SetSpawner(ulong mob, BlockPos pos)
    {
        if (!Clip.IsInside(pos))
            return;
        Level.SetBlock(pos, GameBlocks.Spawner.DefaultBlockState, Block.UpdateClients, false);
        if (Level.GetBlockEntity(pos) is MobSpawnerBlockEntity spawner)
            spawner.Spawner.SetEntityId(EntityIO.GetKey(mob));
    }

    internal void SetChest(string loot, Direction facing, int x, int y, int z) =>
        PlaceChest(loot, facing == null ? null : _rotation.Rotate(facing), Find(x, y, z));

    internal void PlaceChest(string loot, Direction facing, BlockPos pos)
    {
        if (!Clip.IsInside(pos) || Level.GetBlockState(pos).GetBlock() == GameBlocks.Chest)
            return;
        Level.SetBlock(pos, GameBlocks.Chest.DefaultBlockState.SetValue(ChestBlock.Facing, facing),
            Block.UpdateClients, false);
        if (Level.GetBlockEntity(pos) is RandomizableLockableContainerBlockEntity chest)
            chest.SetLootTable(new ResourceLocation(TwilightForestMod.Id, loot),
                Level.GetSeed() * pos.X + pos.Y ^ pos.Z);
    }

    internal static BlockPos Locate(BoundingBox box, Direction facing, int x, int y, int z)
    {
        if (facing == null)
            return new BlockPos(x, y, z);
        int worldY = box.Y0 + y;
        if (facing == Direction.South)
            return new BlockPos(box.X0 + x, worldY, box.Z0 + z);
        if (facing == Direction.West)
            return new BlockPos(box.X1 - z, worldY, box.Z0 + x);
        return facing == Direction.North
            ? new BlockPos(box.X1 - x, worldY, box.Z1 - z)
            : new BlockPos(box.X0 + z, worldY, box.Z1 - x);
    }

    private static Rotation GetRotation(Direction facing)
    {
        if (facing == Direction.South)
            return Rotation.Clockwise180;
        if (facing == Direction.West)
            return Rotation.Counterclockwise90;
        return facing == Direction.East ? Rotation.Clockwise90 : Rotation.None;
    }

    private BlockState Turn(BlockState state) =>
        _rotation == Rotation.None ? state : state.GetBlock().Rotate(state, _rotation);
}
