using System;
using ArcTwilightForest.Building;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal class DamagedTower : MazeTower
{
    private const int LowestDamage = 97;
    private const int Overhang = 2;

    internal DamagedTower(int depth, BlockPos pos, Direction facing, Random random)
        : base(depth, pos, facing, CastleColour.Yellow, TowerFloors.Roll(random, pos.Y))
    {
    }

    protected virtual int Bites => 3;

    internal override void Dress(LandmarkLayout layout)
    {
        layout.Add(new TowerFooting(Depth, Box, Facing, layout.Ground));
        layout.Add(new ThornVines(Depth, Box, Facing));
        AddRuin(layout);
    }

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        Destroy(canvas, MakeRandom(canvas.Level));
    }

    protected override MazeTower MakeRuin(BlockPos pos, Direction facing, Random random) =>
        new WreckedTower(Depth + 1, pos, facing, random);

    protected virtual bool IsDestroyed(bool isBitten) => isBitten;

    private void Destroy(PieceCanvas canvas, Random random)
    {
        var bites = new BoundingBox[Bites];
        for (int i = 0; i < bites.Length; ++i)
            bites[i] = MakeBite(random, Box.Y1 - 1);
        bool hasHitRock = false;
        for (int y = Box.Y1; !hasHitRock && y >= LowestDamage; --y)
        {
            hasHitRock = DestroyLayer(canvas, bites, y);
            int passed = Array.FindIndex(bites, bite => bite.Y0 > y);
            if (passed >= 0)
                bites[passed] = MakeBite(random, y);
        }
    }

    private bool DestroyLayer(PieceCanvas canvas, BoundingBox[] bites, int y)
    {
        bool hasHitRock = false;
        BoundingBox clip = canvas.Clip;
        for (int x = Math.Max(Box.X0 - Overhang, clip.X0); x <= Math.Min(Box.X1 + Overhang, clip.X1); ++x)
        for (int z = Math.Max(Box.Z0 - Overhang, clip.Z0); z <= Math.Min(Box.Z1 + Overhang, clip.Z1); ++z)
        {
            var pos = new BlockPos(x, y, z);
            hasHitRock |= canvas.Level.GetBlockState(pos).GetBlock() == TwilightMasonry.Deadrock;
            if (IsDestroyed(Array.Exists(bites, bite => bite.IsInside(pos))))
                canvas.Put(CastleBlocks.Air, pos);
        }

        return hasHitRock;
    }

    private BoundingBox MakeBite(Random random, int y)
    {
        int x = Box.X0 - Overhang + random.NextInt(Size);
        int z = Box.Z0 - Overhang + random.NextInt(Size);
        return new BoundingBox(x, y - 10, z, x + 4, y, z + 4);
    }
}
