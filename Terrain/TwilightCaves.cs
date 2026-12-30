using System;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Generation.Noise;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain;

internal sealed class TwilightCaves
{
    private const int Width = 16;
    private const int Reach = 8;
    private const int LongestTunnel = 112;
    private const int MostCaves = 4;
    private const float Chance = 0.1f;
    private const double RoomSquash = 0.6;
    private const int SlowDescent = 10;
    private const int GrandRoomFloor = 12;
    private const int GrandRoomRarity = 48;
    private const double WidestRoom = 10.0;
    private const double GrandRoomSquash = 0.65;
    private const int ForestFloor = 16;
    private const int ForestRoof = TerrainHeights.SeaLevel - 8;
    private const int HighlandFloor = TerrainHeights.SeaLevel + 8;
    private const int HighlandRoof = TerrainHeights.SeaLevel + 32;
    private const int HighlandBias = 16;
    private const float FullTurn = 6.2831855f;
    private const float QuarterTurn = 1.5707964f;
    private const float HalfTurn = 3.1415927f;

    private readonly long _seed;
    private readonly TwilightBiomeSource _biomes;
    private readonly CaveChisel _chisel = new();
    private ChunkPrimer _primer;
    private int _chunkX;
    private int _chunkZ;
    private double _wide;
    private double _tall;
    private double _floor;

    internal TwilightCaves(long seed, TwilightBiomeSource biomes)
    {
        _seed = seed;
        _biomes = biomes;
    }

    internal void Carve(ChunkPrimer primer, int chunkX, int chunkZ)
    {
        _primer = primer;
        _chunkX = chunkX;
        _chunkZ = chunkZ;
        var random = new WorldgenRandom();
        for (int startX = chunkX - Reach; startX <= chunkX + Reach; ++startX)
        {
            for (int startZ = chunkZ - Reach; startZ <= chunkZ + Reach; ++startZ)
            {
                random.SetLargeFeatureSeed(_seed, startX, startZ);
                CaveStyle style = GetStyle(startX, startZ);
                if (style == CaveStyle.Forest && random.NextFloat() <= Chance)
                    Start(random, startX, startZ, style, random.NextInt(MostCaves));
                else if (style == CaveStyle.Highlands)
                    Start(random, startX, startZ, style, random.NextInt(2));
            }
        }

        _primer = null;
    }

    private CaveStyle GetStyle(int chunkX, int chunkZ)
    {
        switch (_biomes.GetKind(chunkX * Width, chunkZ * Width))
        {
            case ForestBiome.Lake:
            case ForestBiome.Stream:
            case ForestBiome.Thornlands:
            case ForestBiome.FinalPlateau:
                return CaveStyle.None;
            case ForestBiome.Highlands:
                int distance = Math.Min(LandmarkGrid.CountChunksToCenter(chunkX, chunkZ), 3);
                return (distance & 1) == 0 ? CaveStyle.Highlands : CaveStyle.None;
            default:
                return CaveStyle.Forest;
        }
    }

    private void Start(Random random, int startX, int startZ, CaveStyle style, int caves)
    {
        bool isHighland = style == CaveStyle.Highlands;
        _chisel.Begin(_primer, style, random.NextLong());
        for (int cave = 0; cave < caves; ++cave)
        {
            double x = startX * Width + random.NextInt(Width);
            int y = isHighland
                ? PickHighlandHeight(random)
                : ForestFloor + random.NextInt(ForestRoof - ForestFloor + 1);
            double z = startZ * Width + random.NextInt(Width);
            _wide = isHighland ? 1.1 + random.NextFloat() * 0.2 : 1.05;
            _tall = isHighland ? 1.1 : 1.05;
            _floor = isHighland ? -0.9 + random.NextFloat() * 0.25 : -0.7;
            int tunnels = 1;
            if (isHighland || random.NextInt(4) == 0)
            {
                double radius = 2.5 + random.NextFloat() * 6.0;
                CarveRoom(x, y, z, radius, radius * RoomSquash);
                tunnels += random.NextInt(4);
            }

            for (int tunnel = 0; tunnel < tunnels; ++tunnel)
            {
                float yaw = random.NextFloat() * FullTurn;
                float pitch = (random.NextFloat() - 0.5f) / 4.0f;
                float width = PickWidth(random);
                int length = LongestTunnel - random.NextInt(LongestTunnel / 4);
                CarveTunnel(random.NextLong(), x, y, z, width, yaw, pitch, 0, length);
            }
        }
    }

    private void CarveTunnel(long seed, double x, double y, double z, float width, float yaw, float pitch, int start,
        int length)
    {
        var random = new Random(seed);
        int fork = random.NextInt(length / 2) + length / 4;
        float straightening = random.NextInt(6) == 0 ? 0.92f : 0.7f;
        float yawDrift = 0.0f;
        float pitchDrift = 0.0f;
        for (int step = start; step < length; ++step)
        {
            double radius = 1.5 + Mth.Sin(HalfTurn * step / length) * width;
            float level = Mth.Cos(pitch);
            float climb = Mth.Sin(pitch);
            x += Mth.Cos(yaw) * level;
            y += climb > 0.0f || y + climb > SlowDescent ? climb : climb * 0.25f;
            z += Mth.Sin(yaw) * level;
            pitch = pitch * straightening + pitchDrift * 0.1f;
            yaw += yawDrift * 0.1f;
            pitchDrift = pitchDrift * 0.9f + (random.NextFloat() - random.NextFloat()) * random.NextFloat() * 2.0f;
            yawDrift = yawDrift * 0.75f + (random.NextFloat() - random.NextFloat()) * random.NextFloat() * 4.0f;
            if (step == fork && width > 1.0f)
            {
                CarveTunnel(random.NextLong(), x, y, z, random.NextFloat() * 0.5f + 0.5f, yaw - QuarterTurn,
                    pitch / 3.0f, step, length);
                CarveTunnel(random.NextLong(), x, y, z, random.NextFloat() * 0.5f + 0.5f, yaw + QuarterTurn,
                    pitch / 3.0f, step, length);
                return;
            }

            if (random.NextInt(4) == 0)
                continue;
            if (!CanReach(x, z, length - step, width))
                return;
            bool isGrand = y > GrandRoomFloor && random.NextInt(GrandRoomRarity) == 0;
            double growth = isGrand ? random.NextFloat() * random.NextFloat() * 2.0 + 1.0 : 1.0;
            double wide = Math.Min(radius * _wide * growth, WidestRoom);
            double tall = radius * _tall * growth;
            CarveRoom(x, y, z, wide, isGrand ? Math.Min(tall, wide * GrandRoomSquash) : tall);
        }
    }

    private bool CanReach(double x, double z, int remaining, float width)
    {
        double byX = x - (_chunkX * Width + Width / 2);
        double byZ = z - (_chunkZ * Width + Width / 2);
        double reach = width + 2.0 + Width;
        return byX * byX + byZ * byZ - (double)remaining * remaining <= reach * reach;
    }

    private void CarveRoom(double x, double y, double z, double wide, double tall)
    {
        int originX = _chunkX * Width;
        int originZ = _chunkZ * Width;
        int left = Math.Max(Mth.Floor(x - wide) - originX - 1, 0);
        int right = Math.Min(Mth.Floor(x + wide) - originX, Width - 1);
        int near = Math.Max(Mth.Floor(z - wide) - originZ - 1, 0);
        int far = Math.Min(Mth.Floor(z + wide) - originZ, Width - 1);
        int bottom = Math.Max(Mth.Floor(y - tall) - 1, CaveChisel.LowestFloor - 1);
        int top = Mth.Floor(y + tall) + 1;
        for (int blockX = left; blockX <= right; ++blockX)
        {
            double byX = (originX + blockX + 0.5 - x) / wide;
            for (int blockZ = near; blockZ <= far; ++blockZ)
            {
                double byZ = (originZ + blockZ + 0.5 - z) / wide;
                double across = byX * byX + byZ * byZ;
                if (across < 1.0)
                    CarveColumn(blockX, blockZ, bottom, top, y, tall, across);
            }
        }
    }

    private void CarveColumn(int x, int z, int bottom, int top, double center, double tall, double across)
    {
        bool isOpen = false;
        for (int y = top; y > bottom; --y)
        {
            double byY = (y - 0.5 - center) / tall;
            if (byY > _floor && across + byY * byY < 1.0)
                _chisel.Carve(x, y, z, ref isOpen);
        }
    }

    private static int PickHighlandHeight(Random random)
    {
        int spread = random.NextInt(HighlandRoof - HighlandFloor - HighlandBias + 1);
        return HighlandFloor + random.NextInt(spread + HighlandBias);
    }

    private static float PickWidth(Random random)
    {
        float width = random.NextFloat() * 2.0f + random.NextFloat();
        return random.NextInt(10) == 0 ? width * (random.NextFloat() * random.NextFloat() * 3.0f + 1.0f) : width;
    }
}
