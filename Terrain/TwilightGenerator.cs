using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Generation;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain;

public sealed class TwilightGenerator : ChunkGenerator
{
    private const int Width = 16;
    private const int HalfWidth = Width / 2;
    private const int Height = 256;
    private const double GroundSlope = 1.0 / 6.0;

    private readonly Level _level;
    private readonly TwilightBiomeSource _biomes;
    private readonly TerrainHeights _terrain;
    private readonly TwilightSurface _surface = new();
    private readonly TwilightCaves _caves;
    private readonly ForestBlankets _blankets;
    private readonly ForestDecorator _decorator;
    private readonly ChunkEdits _edits;
    private readonly LandmarkAtlas _landmarks;
    private readonly List<LandmarkPlan> _plans = new();
    private readonly List<TerrainShape> _shapes = new();
    private readonly double[] _density = new double[Height];
    private readonly double[] _heights = new double[Width * Width];
    private readonly int[] _tops = new int[Width * Width];

    internal TwilightGenerator(Level level)
    {
        _level = level;
        level.SetSeaLevel(TerrainHeights.SeaLevel);
        long seed = level.GetSeed();
        _biomes = level.GetBiomeSource() as TwilightBiomeSource ?? new TwilightBiomeSource(seed);
        _terrain = new TerrainHeights(seed, _biomes);
        _caves = new TwilightCaves(seed, _biomes);
        _blankets = new ForestBlankets(_biomes);
        _edits = new ChunkEdits(level);
        _decorator = new ForestDecorator(level, _biomes, _edits);
        _landmarks = LandmarkAtlas.Of(level) ?? new LandmarkAtlas(level, _biomes);
        LevelSize = level.GetLevelData().GetXZSize();
        ConfigureStructures(level, level.GetLevelData().IsGenerateMapFeatures(), false);
    }

    public override LevelChunk CreateChunk(int chunkX, int chunkZ)
    {
        var primer = new ChunkPrimer(false, new ushort[Width * Width * Height]);
        _terrain.Fill(chunkX, chunkZ, _heights);
        FindShapes(chunkX, chunkZ);
        FillStone(primer, chunkX * Width, chunkZ * Width);
        BuildSurface(primer, chunkX, chunkZ);
        _caves.Carve(primer, chunkX, chunkZ);
        _blankets.Lay(primer, chunkX, chunkZ);
        if (AdditionalStructures != null)
            StructureStages.Prepare(AdditionalStructures, chunkX, chunkZ, primer, null);
        ForestEdits.Finish(_level, primer, chunkX, chunkZ);
        var chunk = new LevelChunk(_level, primer, chunkX, chunkZ);
        for (int i = 0; i < chunk.Biomes.Length; ++i)
        {
            ForestBiome biome = _biomes.GetKind(chunkX * Width + i % Width, chunkZ * Width + i / Width);
            chunk.Biomes[i] = (byte)TwilightBiomes.Get(biome).Id;
        }

        chunk.RecalcHeightmap();
        return chunk;
    }

    public override void PostProcess(int chunkX, int chunkZ)
    {
        FallingBlock.FallInstantly = true;
        if (AdditionalStructures != null)
            StructureStages.Place(AdditionalStructures, new ChunkPos(chunkX, chunkZ), null);
        _landmarks.Collect(chunkX, chunkZ, _plans);
        var clip = new BoundingBox(chunkX * Width + HalfWidth, 0, chunkZ * Width + HalfWidth,
            chunkX * Width + HalfWidth + Width - 1, Height - 1, chunkZ * Width + HalfWidth + Width - 1);
        if (_plans.Count > 0)
        {
            _edits.Open(chunkX, chunkZ);
            foreach (LandmarkPlan plan in _plans)
                plan.Build(_level, clip);
            _edits.Close();
        }

        _decorator.Decorate(chunkX, chunkZ, _plans);
        FallingBlock.FallInstantly = false;
    }

    public override bool PostProcessLoadedChunk(LevelChunk chunk, int chunkX, int chunkZ)
    {
        return ForestEdits.Finish(_level, chunkX, chunkZ);
    }

    public override List<MobSpawnerData> GetMobsAt(MobCategory category, BlockPos pos)
    {
        return _landmarks.FindMobs(category, pos, out List<MobSpawnerData> mobs)
            ? mobs
            : ForestSpawns.GetMobs(_level.GetBiome(pos), category, pos);
    }

    public override void RecreateLogicStructuresForChunk(LevelChunk chunk, int chunkX, int chunkZ)
    {
        if (AdditionalStructures != null)
            StructureStages.Restore(AdditionalStructures);
    }

    private void FindShapes(int chunkX, int chunkZ)
    {
        _shapes.Clear();
        _landmarks.Collect(chunkX, chunkZ, _plans);
        int x = chunkX * Width;
        int z = chunkZ * Width;
        foreach (LandmarkPlan plan in _plans)
        {
            foreach (TerrainShape shape in plan.Shapes)
            {
                if (shape.Area.Intersects(x, z, x + Width - 1, z + Width - 1))
                    _shapes.Add(shape);
            }
        }
    }

    private void FillStone(ChunkPrimer primer, int cornerX, int cornerZ)
    {
        BlockState stone = GameBlocks.Stone.DefaultBlockState;
        BlockState water = GameBlocks.Water.DefaultBlockState;
        for (int column = 0; column < _heights.Length; ++column)
        {
            int x = column % Width;
            int z = column / Width;
            int ground = Math.Clamp((int)Math.Ceiling(_heights[column]), 0, Height);
            bool isShaped = AddShapes(cornerX + x, cornerZ + z, out int roof);
            int top = Math.Max(Math.Max(ground, roof), TerrainHeights.SeaLevel);
            for (int y = 0; y < top; ++y)
            {
                if (isShaped ? (_heights[column] - y) * GroundSlope + _density[y] > 0.0 : y < ground)
                    primer.SetState(x, y, z, stone);
                else if (y < TerrainHeights.SeaLevel)
                    primer.SetState(x, y, z, water);
            }

            _tops[column] = Math.Min(top, Height - 1);
        }
    }

    private bool AddShapes(int x, int z, out int roof)
    {
        roof = 0;
        bool isShaped = false;
        foreach (TerrainShape shape in _shapes)
        {
            if (!shape.Covers(x, z))
                continue;
            if (!isShaped)
                Array.Clear(_density);
            isShaped = true;
            shape.Add(x, z, _density);
            roof = Math.Max(roof, Math.Min(shape.Area.Y1 + 1, Height));
        }

        return isShaped;
    }

    private void BuildSurface(ChunkPrimer primer, int chunkX, int chunkZ)
    {
        var random = new Random(_level.GetSeed() ^ chunkX * 341873128712L + chunkZ * 132897987541L);
        for (int column = 0; column < _heights.Length; ++column)
        {
            int x = column % Width;
            int z = column / Width;
            int worldX = chunkX * Width + x;
            int worldZ = chunkZ * Width + z;
            _surface.Build(primer, x, z, _tops[column], _biomes.GetKind(worldX, worldZ),
                _terrain.GetSurfaceNoise(worldX, worldZ), random);
        }
    }
}
