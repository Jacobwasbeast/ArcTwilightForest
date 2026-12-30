using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class QueenTower : PalaceWing
{
    internal const int Breadth = 15;

    private const int Tall = 41;
    private const int Middle = Breadth / 2;
    private const int SpawnerDrop = 6;
    private const int DomeDrop = 3;
    private const int DomeRadius = 2;
    private const int SoftIceRarity = 4;
    private const int LightRarity = 10;
    private const int StairStep = 3;
    private const int StairFlights = 3;
    private const float RubbleChance = 0.5f;

    internal QueenTower(int depth, BlockPos corner, Direction facing) : base(depth, corner, facing, Breadth, Tall)
    {
    }

    internal override int SpawnList => -1;
    protected override bool CanBeGrounded => false;

    protected override void BuildInside(PieceCanvas canvas)
    {
        Random random = MakeRandom(canvas.Level);
        int floors = Height / FloorHeight;
        BuildCeiling(canvas, random, floors * FloorHeight);
        for (int floor = floors - 2; floor >= 0; --floor)
        {
            BuildFloor(canvas, random, (floor + 1) * FloorHeight);
            Rotation turn = Rotation.Values[random.NextInt(Rotation.Values.Length)];
            for (int flight = 0; flight < StairFlights; ++flight)
            {
                int y = floor * FloorHeight + flight * StairStep;
                BuildStairs(canvas.Turn(turn), y);
                BuildStairs(canvas.Turn(turn.GetRotated(Rotation.Clockwise180)), y);
                turn = turn.GetRotated(Rotation.Clockwise90);
            }
        }
    }

    private void BuildCeiling(PieceCanvas canvas, Random random, int top)
    {
        for (int x = 1; x < Size - 1; ++x)
        for (int z = 1; z < Size - 1; ++z)
        {
            BlockState ice = random.NextInt(LightRarity) == 0 ? PalaceBlocks.Glowstone : PalaceBlocks.PackedIce;
            int thickness = random.NextInt(2) + random.NextInt(2);
            canvas.Fill(ice, x, top - thickness, z, x, top - 1, z);
        }

        canvas.Set(TwilightBosses.SnowQueen.Spawner.DefaultBlockState, Middle, top - SpawnerDrop, Middle);
        canvas.Clear(Middle - DomeRadius, top - DomeDrop, Middle - DomeRadius,
            Middle + DomeRadius, top - 1, Middle + DomeRadius);
    }

    private void BuildFloor(PieceCanvas canvas, Random random, int y)
    {
        for (int x = 1; x < Size - 1; ++x)
        for (int z = 1; z < Size - 1; ++z)
        {
            BlockState ice = random.NextInt(SoftIceRarity) == 0 ? PalaceBlocks.Ice : PalaceBlocks.PackedIce;
            int thickness = 1 + random.NextInt(2) + random.NextInt(2) + random.NextInt(2);
            canvas.Fill(ice, x, y - thickness + 1, z, x, y, z);
        }
    }

    private static void BuildStairs(PieceCanvas canvas, int y)
    {
        BuildSlab(canvas, 8, y + 1, 1, y > 1);
        BuildSlab(canvas, 11, y + 2, 1, true);
        BuildSlab(canvas, 11, y + 3, 4, true);
    }

    private static void BuildSlab(PieceCanvas canvas, int x, int y, int z, bool hasRubble)
    {
        canvas.Fill(PalaceBlocks.PackedIce, x, y, z, x + 2, y, z + 2);
        if (hasRubble)
            canvas.Shell(PalaceBlocks.PackedIce, PalaceBlocks.PackedIce, x, y - 1, z, x + 2, y - 1, z + 2,
                false, RubbleChance);
    }
}
