using System;
using System.Collections.Generic;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FallenTrunks;

internal sealed class FallenTrunk : LandmarkPiece
{
    internal const int WornLength = 2;
    internal const int BigRadius = 4;

    private const float MossChance = 0.44f;
    private const string Loot = "fallen_trunk_loot";

    private static readonly BlockPos[] s_chests =
    {
        new(2, 1, -3), new(2, 1, -2), new(2, 1, -1), new(2, 1, 0), new(2, 1, 1), new(2, 1, 2), new(2, 1, 3),
        new(1, 0, -3), new(1, 0, 2)
    };

    private readonly int _length;
    private readonly long _seed;
    private readonly TrunkHole _hole;
    private readonly bool _hasLair;

    internal FallenTrunk(BoundingBox box, Direction facing, TrunkProfile profile, int length, Random random)
        : base(box, facing)
    {
        Profile = profile;
        _length = length;
        _seed = random.NextLong();
        bool isSpecial = random.NextBoolean();
        _hasLair = isSpecial && IsBig;
        _hole = isSpecial && !IsBig ? new TrunkHole(profile, length, random) : null;
        Mounds = MakeMounds(random);
    }

    internal TrunkProfile Profile { get; }
    internal TrunkMound[] Mounds { get; }
    internal bool IsBig => Profile.Radius == BigRadius;
    internal bool IsAlongX => Facing.Axis == DirectionAxis.X;
    internal override int GrowthGap => 3;

    internal static BoundingBox Frame(BlockPos corner, Direction facing, TrunkProfile profile, int length)
    {
        int width = profile.Width - 1;
        int reach = length - 2;
        int alongX = facing.Axis == DirectionAxis.X ? reach : width;
        int alongZ = facing.Axis == DirectionAxis.Z ? reach : width;
        int x = facing == Direction.West ? corner.X - reach : corner.X;
        int z = facing == Direction.North ? corner.Z - reach : corner.Z;
        return new BoundingBox(x, corner.Y, z, x + alongX, corner.Y + width, z + alongZ);
    }

    internal override void Build(PieceCanvas canvas)
    {
        var random = new Random(_seed);
        for (int x = 0; x < Profile.Width; ++x)
        {
            for (int y = 0; y < Profile.Width; ++y)
            {
                if (Profile.IsBark(x, y))
                    PlaceRow(canvas, random, x, y);
            }
        }

        if (_hasLair)
            PlaceLair(canvas, random);
    }

    private void PlaceRow(PieceCanvas canvas, Random random, int x, int y)
    {
        int end = _length - 1;
        for (int z = WornLength; z < end - WornLength; ++z)
            PlaceLog(canvas, random, x, y, z);
        for (int z = WornLength - 1; z >= 0 && random.NextBoolean(); --z)
            PlaceLog(canvas, random, x, y, z);
        for (int z = end - WornLength; z < end && random.NextBoolean(); ++z)
            PlaceLog(canvas, random, x, y, z);
    }

    private void PlaceLog(PieceCanvas canvas, Random random, int x, int y, int z)
    {
        bool cutsGround = random.NextBoolean();
        bool hasMoss = random.NextFloat() <= MossChance;
        if (!canvas.Contains(x, y, z) || _hole != null && _hole.Contains(x, y, z) ||
            !cutsGround && !TreeSpace.IsFree(canvas.Get(x, y, z)))
            return;
        canvas.Set(TwilightWoods.TwilightOak.Log.DefaultBlockState
            .SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, DirectionAxis.Z), x, y, z);
        if (hasMoss && TreeSpace.IsOpen(canvas.Get(x, y + 1, z)))
            canvas.Set(TwilightPlants.MossPatch.DefaultBlockState, x, y + 1, z);
    }

    private void PlaceLair(PieceCanvas canvas, Random random)
    {
        int middle = (_length - 1) / 2;
        ulong mob = random.NextInt(3) switch
        {
            0 => TwilightMonsters.SwarmSpider.GameType,
            1 => TwilightMonsters.HostileWolf.GameType,
            _ => EntityType.CaveSpider
        };
        canvas.SetSpawner(mob, Profile.Radius, 2, middle);
        BlockPos chest = s_chests[random.NextInt(s_chests.Length)];
        bool isLeft = random.NextBoolean();
        Direction inward = isLeft ? Facing.GetCounterClockWise() : Facing.GetClockWise();
        canvas.PlaceChest((ChestBlock)TwilightRegistry.FindBlock("twilight_oak_chest"), Loot, inward,
            canvas.Find(Profile.Radius + (isLeft ? -chest.X : chest.X), 2 + chest.Y, middle + chest.Z));
    }

    private TrunkMound[] MakeMounds(Random random)
    {
        var mounds = new List<TrunkMound>();
        int count = 1 + random.NextInt(2);
        int margin = (_length + 3) / 4 + WornLength;
        for (int i = 0; i < count; ++i)
        {
            int x = i % 2 == 0 ? Profile.Width - 1 : 0;
            var spots = new List<int>();
            for (int z = margin; z <= _length - margin; ++z)
            {
                if (_hole == null || !_hole.IsNear(x, z))
                    spots.Add(z);
            }

            if (spots.Count == 0)
                continue;
            BlockPos foot = PieceCanvas.Locate(Box, Facing, x, 0, spots[random.NextInt(spots.Count)]);
            mounds.Add(MakeMound(foot, random));
        }

        return mounds.ToArray();
    }

    private TrunkMound MakeMound(BlockPos foot, Random random)
    {
        bool isHighSide = IsAlongX ? foot.Z == Box.Z1 : foot.X == Box.X1;
        double radius = 3.0 + random.NextInt(IsBig ? 4 : 2);
        return new TrunkMound(foot, IsAlongX, isHighSide, radius, IsBig ? 3.0 : 1.5,
            random.NextDouble() * 2.0 * Math.PI);
    }
}
