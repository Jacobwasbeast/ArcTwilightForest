using System;
using System.Collections.Generic;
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
    private const int Height = 256;

    private readonly Level _level;
    private readonly TwilightBiomeSource _biomes;
    private readonly TerrainHeights _terrain;
    private readonly TwilightSurface _surface = new();
    private readonly TwilightCaves _caves;
    private readonly ForestBlankets _blankets;
    private readonly ForestDecorator _decorator;
    private readonly double[] _heights = new double[Width * Width];

    internal TwilightGenerator(Level level)
    {
        _level = level;
        level.SetSeaLevel(TerrainHeights.SeaLevel);
        long seed = level.GetSeed();
        _biomes = level.GetBiomeSource() as TwilightBiomeSource ?? new TwilightBiomeSource(seed);
        _terrain = new TerrainHeights(seed, _biomes);
        _caves = new TwilightCaves(seed, _biomes);
        _blankets = new ForestBlankets(_biomes);
        _decorator = new ForestDecorator(level, _biomes);
        LevelSize = level.GetLevelData().GetXZSize();
        ConfigureStructures(level, level.GetLevelData().IsGenerateMapFeatures(), false);
    }

    public override LevelChunk CreateChunk(int chunkX, int chunkZ)
    {
        var primer = new ChunkPrimer(false, new ushort[Width * Width * Height]);
        _terrain.Fill(chunkX, chunkZ, _heights);
        FillStone(primer);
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
        _decorator.Decorate(chunkX, chunkZ);
        FallingBlock.FallInstantly = false;
    }

    public override bool PostProcessLoadedChunk(LevelChunk chunk, int chunkX, int chunkZ)
    {
        return ForestEdits.Finish(_level, chunkX, chunkZ);
    }

    public override List<MobSpawnerData> GetMobsAt(MobCategory category, BlockPos pos)
    {
        return ForestSpawns.GetMobs(_level.GetBiome(pos), category, pos);
    }

    public override void RecreateLogicStructuresForChunk(LevelChunk chunk, int chunkX, int chunkZ)
    {
        if (AdditionalStructures != null)
            StructureStages.Restore(AdditionalStructures);
    }

    private void FillStone(ChunkPrimer primer)
    {
        BlockState stone = GameBlocks.Stone.DefaultBlockState;
        BlockState water = GameBlocks.Water.DefaultBlockState;
        for (int column = 0; column < _heights.Length; ++column)
        {
            int ground = Math.Min((int)Math.Ceiling(_heights[column]), Height);
            for (int y = 0; y < ground; ++y)
                primer.SetState(column % Width, y, column / Width, stone);
            for (int y = Math.Max(ground, 0); y < TerrainHeights.SeaLevel; ++y)
                primer.SetState(column % Width, y, column / Width, water);
        }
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
            int top = Math.Clamp((int)Math.Ceiling(_heights[column]), TerrainHeights.SeaLevel, Height - 1);
            _surface.Build(primer, x, z, top, _biomes.GetKind(worldX, worldZ),
                _terrain.GetSurfaceNoise(worldX, worldZ), random);
        }
    }
}
