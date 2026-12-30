using System;
using ArcTwilightForest.Mobs;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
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

    internal PieceCanvas(Level level, BoundingBox clip, Random random) : this(level, clip, clip, null, random)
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
    internal BoundingBox Reach => GetLocalClip();

    internal PieceCanvas Turn(Rotation rotation) =>
        new(Level, Clip, _box, _facing == null ? null : rotation.Rotate(_facing), Random);

    internal Direction Turn(Direction direction) => _rotation.Rotate(direction);

    internal BlockPos Find(int x, int y, int z) => Locate(_box, _facing, x, y, z);

    internal bool Contains(int x, int y, int z) => Clip.IsInside(Find(x, y, z));

    internal BlockState Get(int x, int y, int z)
    {
        BlockPos pos = Find(x, y, z);
        return Clip.IsInside(pos) ? Level.GetBlockState(pos) : GameBlocks.Air.DefaultBlockState;
    }

    internal void Set(BlockState state, int x, int y, int z) => Put(Turn(state), Find(x, y, z));

    internal void Put(BlockState state, BlockPos pos)
    {
        if (!Clip.IsInside(pos) || pos.Y < LowestBlock)
            return;
        Level.SetBlock(pos, state, Block.UpdateClients, false);
        if (state.GetMaterial() == Material.Water || state.GetMaterial() == Material.Lava)
            Level.AddToTickNextTick(pos, state.GetBlock(), 0);
    }

    internal void Fill(BlockState state, int x0, int y0, int z0, int x1, int y1, int z1) =>
        Shell(state, state, x0, y0, z0, x1, y1, z1);

    internal void Fill(Func<Random, BlockState> pick, int x0, int y0, int z0, int x1, int y1, int z1)
    {
        BoundingBox part = GetLocalClip();
        for (int y = y0; y <= y1; ++y)
        for (int x = Math.Max(x0, part.X0); x <= Math.Min(x1, part.X1); ++x)
        for (int z = Math.Max(z0, part.Z0); z <= Math.Min(z1, part.Z1); ++z)
            Set(pick(Random), x, y, z);
    }

    internal void Cover(BlockState state, int x0, int y0, int z0, int x1, int y1, int z1) =>
        Shell(state, state, x0, y0, z0, x1, y1, z1, true);

    internal void FillDown(BlockState state, int x, int y, int z)
    {
        BlockPos pos = Find(x, y, z);
        if (!Clip.IsInside(pos))
            return;
        for (; pos.Y >= LowestBlock && Level.GetBlockState(pos).GetMaterial().IsReplaceable(); pos = pos.Below())
            Level.SetBlock(pos, state, Block.UpdateClients, false);
    }

    internal void Shell(BlockState edge, BlockState inside, int x0, int y0, int z0, int x1, int y1, int z1,
        bool onlySolid = false, float chance = 1.0f)
    {
        BoundingBox part = GetLocalClip();
        for (int y = y0; y <= y1; ++y)
        for (int x = Math.Max(x0, part.X0); x <= Math.Min(x1, part.X1); ++x)
        for (int z = Math.Max(z0, part.Z0); z <= Math.Min(z1, part.Z1); ++z)
        {
            if (chance < 1.0f && Random.NextFloat() > chance ||
                onlySolid && Get(x, y, z).GetMaterial() == Material.Air)
                continue;
            bool isEdge = y == y0 || y == y1 || x == x0 || x == x1 || z == z0 || z == z1;
            Set(isEdge ? edge : inside, x, y, z);
        }
    }

    internal void Clear(int x0, int y0, int z0, int x1, int y1, int z1) =>
        Fill(GameBlocks.Air.DefaultBlockState, x0, y0, z0, x1, y1, z1);

    internal BaseMobSpawner SetSpawner(ulong mob, int x, int y, int z) => SetSpawner(mob, Find(x, y, z));

    internal BaseMobSpawner SetSpawner(ulong mob, BlockPos pos)
    {
        if (!Clip.IsInside(pos))
            return null;
        Level.SetBlock(pos, GameBlocks.Spawner.DefaultBlockState, Block.UpdateClients, false);
        if (Level.GetBlockEntity(pos) is not MobSpawnerBlockEntity spawner)
            return null;
        spawner.Spawner.SetEntityId(EntityIO.GetKey(mob));
        return spawner.Spawner;
    }

    internal void SetChest(string loot, int x, int y, int z, Direction facing = null, bool isTrapped = false) =>
        PlaceChest(loot, facing ?? _facing, Find(x, y, z), isTrapped);

    internal void PlaceChest(string loot, Direction facing, BlockPos pos, bool isTrapped = false)
    {
        PlaceChest(isTrapped ? GameBlocks.TrappedChest : GameBlocks.Chest, loot, facing, pos);
    }

    internal void PlaceChest(ChestBlock chest, string loot, Direction facing, BlockPos pos)
    {
        if (Clip.IsInside(pos) && Level.GetBlockState(pos).GetBlock() != chest)
            PlaceContainer(chest.DefaultBlockState.SetValue(ChestBlock.Facing, facing), loot, pos);
    }

    internal void PlaceContainer(BlockState container, string loot, BlockPos pos)
    {
        if (!Clip.IsInside(pos))
            return;
        Level.SetBlock(pos, container, Block.UpdateClients, false);
        FillChest(loot, pos);
    }

    internal void PlaceMob(ulong type, BlockPos pos)
    {
        if (!Clip.IsInside(pos) || EntityIO.NewEntity(type, Level) is not Mob mob)
            return;
        mob.SetPersistenceRequired(true);
        mob.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, 0.0f, 0.0f);
        mob.FinalizeMobSpawn(Level.GetCurrentDifficultyAt(pos), null, "structure");
        if (mob is IHomebound homebound)
            homebound.Home.Set(Level, pos);
        Level.AddEntity(mob);
    }

    internal void SetDoubleChest(ChestBlock chest, string loot, string otherLoot, Direction facing, int y,
        (int X, int Z) left, (int X, int Z) right)
    {
        BlockState state = chest.DefaultBlockState.SetValue(ChestBlock.Facing, facing);
        Set(state.SetValue(ChestBlock.Side, ChestBlock.Left), left.X, y, left.Z);
        Set(state.SetValue(ChestBlock.Side, ChestBlock.Right), right.X, y, right.Z);
        BlockPos leftPos = Find(left.X, y, left.Z);
        BlockPos rightPos = Find(right.X, y, right.Z);
        bool isSwapped = ((leftPos.X ^ leftPos.Z ^ rightPos.X) & 2) == 0;
        FillChest(isSwapped ? otherLoot : loot, leftPos);
        FillChest(isSwapped ? loot : otherLoot, rightPos);
    }

    internal PieceCanvas Within(BoundingBox box, Direction facing) => new(Level, Clip, box, facing, Random);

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

    internal static BlockPos Measure(BoundingBox box, Direction facing, BlockPos pos)
    {
        int y = pos.Y - box.Y0;
        if (facing == Direction.South)
            return new BlockPos(pos.X - box.X0, y, pos.Z - box.Z0);
        if (facing == Direction.West)
            return new BlockPos(pos.Z - box.Z0, y, box.X1 - pos.X);
        return facing == Direction.North
            ? new BlockPos(box.X1 - pos.X, y, box.Z1 - pos.Z)
            : new BlockPos(box.Z1 - pos.Z, y, pos.X - box.X0);
    }

    private void FillChest(string loot, BlockPos pos)
    {
        if (Clip.IsInside(pos) && Level.GetBlockEntity(pos) is RandomizableLockableContainerBlockEntity chest)
            chest.SetLootTable(new ResourceLocation(TwilightForestMod.Id, loot),
                Level.GetSeed() * pos.X + pos.Y ^ pos.Z);
    }

    private BoundingBox GetLocalClip()
    {
        if (_facing == null)
            return Clip;
        if (_facing == Direction.South)
            return new BoundingBox(Clip.X0 - _box.X0, 0, Clip.Z0 - _box.Z0, Clip.X1 - _box.X0, 0, Clip.Z1 - _box.Z0);
        if (_facing == Direction.West)
            return new BoundingBox(Clip.Z0 - _box.Z0, 0, _box.X1 - Clip.X1, Clip.Z1 - _box.Z0, 0, _box.X1 - Clip.X0);
        return _facing == Direction.North
            ? new BoundingBox(_box.X1 - Clip.X1, 0, _box.Z1 - Clip.Z1, _box.X1 - Clip.X0, 0, _box.Z1 - Clip.Z0)
            : new BoundingBox(_box.Z1 - Clip.Z1, 0, Clip.X0 - _box.X0, _box.Z1 - Clip.Z0, 0, Clip.X1 - _box.X0);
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
