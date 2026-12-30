using ArcTwilightForest.Clouds;
using ArcTwilightForest.Giants;
using ArcTwilightForest.Mobs;
using ArcTwilightForest.Mobs.Monsters.Giants;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.GiantHouses;

internal sealed class GiantHouse : LandmarkPiece
{
    internal const int Block = 4;
    internal const int CloudDepth = 4;

    private const int Shift = 8;
    private const int Width = 64;
    private const int Height = 16;
    private const int Near = Shift;
    private const int Far = Near + Block * 4 - 1;

    internal GiantHouse(int x, int z) : base(Measure(x & -Block, z & -Block), Direction.South)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Fill(TwilightClouds.Fluffy.DefaultBlockState, Near, 0, Near, Far, 3, Far);
        canvas.Fill(TwilightGiants.Cobblestone.DefaultBlockState, Near, 4, Near, Far, 15, Far);
        canvas.Fill(TwilightGiants.Log.DefaultBlockState, Near, 16, Near, Far, 19, Far);
        canvas.Clear(Near + Block, 4, Near + Block, Far - Block, 15, Far - Block);
        canvas.Clear(Near, 4, Near + Block, Near + Block, 11, Near + Block * 2 - 1);
        AddGiant(canvas, GiantMonsters.Miner, canvas.Find(14, 4, 14));
        AddGiant(canvas, GiantMonsters.Armored, canvas.Find(17, 4, 17));
    }

    private static void AddGiant(PieceCanvas canvas, MobKind kind, BlockPos pos)
    {
        Level level = canvas.Level;
        if (!canvas.Clip.IsInside(pos) || EntityIO.NewEntity(kind.GameType, level) is not Mob giant)
            return;
        giant.SetPos(pos.X, pos.Y, pos.Z);
        giant.SetPersistenceRequired(true);
        giant.FinalizeMobSpawn(level.GetCurrentDifficultyAt(pos), null, "");
        level.AddEntity(giant);
    }

    private static BoundingBox Measure(int x, int z) => new(x - Shift, GiantHouseStyle.Altitude - CloudDepth, z - Shift,
        x - Shift + Width, GiantHouseStyle.Altitude - CloudDepth + Height, z - Shift + Width);
}
