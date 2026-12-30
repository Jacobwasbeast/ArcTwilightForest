using System;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal abstract class YardGround : LandmarkPiece
{
    protected const int LaterYard = int.MinValue + 255;

    private static readonly Tag<Block> s_soil = TagRegistry.Block(new Identifier("minecraft:dirt"));

    private readonly float _feather;
    private readonly float _scale;
    private readonly float _offset;

    protected YardGround(BoundingBox box, Direction facing, float feather, float scale, float offset)
        : base(box, facing)
    {
        _feather = feather;
        _scale = scale;
        _offset = offset;
    }

    internal override int SpawnList => PartRole.YardSpawns;

    internal override void Build(PieceCanvas canvas)
    {
        BoundingBox clip = canvas.Clip;
        for (int z = Math.Max(Box.Z0, clip.Z0); z <= Math.Min(Box.Z1, clip.Z1); ++z)
        for (int x = Math.Max(Box.X0, clip.X0); x <= Math.Min(Box.X1, clip.X1); ++x)
        {
            var pos = new BlockPos(x, canvas.Level.GetHeightmapHeight(x, z) - 1, z);
            if (!s_soil.Contains(canvas.Level.GetBlockState(pos).GetBlock()))
                continue;
            int border = Math.Min(Math.Min(x - Box.X0, Box.X1 - x), Math.Min(z - Box.Z0, Box.Z1 - z));
            float share = Math.Clamp((border + _offset) / _feather, 0.0f, 1.0f);
            float noise = SimplexNoise.Sample(x * _scale, pos.Y * _scale, z * _scale) * 0.5f - 0.5f;
            if (noise + share < 0.0f)
                Trim(canvas, pos);
            else
                Pave(canvas, pos);
        }
    }

    protected abstract void Pave(PieceCanvas canvas, BlockPos pos);

    protected virtual void Trim(PieceCanvas canvas, BlockPos pos)
    {
    }

    protected static void Clear(PieceCanvas canvas, BlockPos pos) =>
        canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
}
