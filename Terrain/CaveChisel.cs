using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain;

internal sealed class CaveChisel
{
    internal const int LowestFloor = 6;
    private const int Width = 16;
    private const int Height = 256;
    private const int WaterAbove = 2;
    private const int SoftPatchRarity = 8;

    private readonly Random _random = new(0L);
    private readonly BlockState _air = GameBlocks.Air.DefaultBlockState;
    private readonly BlockState _water = GameBlocks.Water.DefaultBlockState;
    private readonly BlockState _stone = GameBlocks.Stone.DefaultBlockState;
    private readonly BlockState _dirt = GameBlocks.Dirt.DefaultBlockState;
    private readonly BlockState _coarseDirt = Block.StateById(Block.GetStateIdForData(BlockId.Dirt, 1));
    private readonly BlockState _grass = GameBlocks.GrassBlock.DefaultBlockState;
    private readonly BlockState _trollsteinn = TwilightMasonry.Trollsteinn.DefaultBlockState;
    private ChunkPrimer _primer;
    private CaveStyle _style;

    internal void Begin(ChunkPrimer primer, CaveStyle style, long seed)
    {
        _primer = primer;
        _style = style;
        _random.SetSeed(seed);
    }

    internal void Carve(int x, int y, int z, ref bool isOpen)
    {
        if (y < LowestFloor || y >= Height)
            return;
        BlockState state = _primer.GetState(x, y, z);
        if (state == _grass || Block.GetId(state.GetBlock()) == BlockId.Podzol)
            isOpen = true;
        if (!IsSoft(state) || TouchesWater(x, y, z))
            return;
        bool isUnderWater = y + WaterAbove < Height && _primer.GetState(x, y + WaterAbove, z) == _water;
        _primer.SetState(x, y, z, isUnderWater ? _coarseDirt : _air);
        if (isOpen && _primer.GetState(x, y - 1, z) == _dirt)
            _primer.SetState(x, y - 1, z, _grass);
        foreach (Direction side in Direction.Values)
            Line(x + side.StepX, y + side.StepY, z + side.StepZ, side);
    }

    private void Line(int x, int y, int z, Direction side)
    {
        if (!IsInside(x, y, z))
            return;
        BlockState state = _primer.GetState(x, y, z);
        if (_style == CaveStyle.Highlands)
        {
            if (_random.NextInt(4) == 0 && IsSoft(state))
                _primer.SetState(x, y, z, _random.NextInt(4) == 0 ? _trollsteinn : _stone);
            return;
        }

        if (side == Direction.Down || state != _stone)
            return;
        if (side == Direction.UP || _primer.GetState(x, y + 1, z) == _air || _random.NextBoolean())
            _primer.SetState(x, y, z, _random.NextInt(SoftPatchRarity) == 0 ? _coarseDirt : _dirt);
    }

    private bool TouchesWater(int x, int y, int z)
    {
        foreach (Direction side in Direction.Values)
        {
            if (IsInside(x + side.StepX, y + side.StepY, z + side.StepZ)
                && _primer.GetState(x + side.StepX, y + side.StepY, z + side.StepZ) == _water)
                return true;
        }

        return false;
    }

    private bool IsSoft(BlockState state)
    {
        int id = Block.GetId(state.GetBlock());
        return state == _trollsteinn || BlockId.IsBaseStone(id) || BlockId.IsDirt(id) || BlockId.IsSand(id)
               || id == BlockId.GrassBlock || id == BlockId.Podzol || id == BlockId.Snow;
    }

    private static bool IsInside(int x, int y, int z)
    {
        return x >= 0 && x < Width && z >= 0 && z < Width && y >= 0 && y < Height;
    }
}
