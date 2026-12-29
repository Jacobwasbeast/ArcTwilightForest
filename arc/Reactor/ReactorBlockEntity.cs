using Arc.Api.Util;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Tower;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Reactor;

public sealed class ReactorBlockEntity : BlockEntity, ITickable
{
    private const int WorkRate = 5;
    private const int LastTick = 350;
    private const int LastHumTick = 250;
    private const int DebrisStart = 80;
    private const int DebrisTicks = 200;
    private const int HollowTicks = 249;
    private const int FirstScorch = 120;
    private const int SecondScorch = 160;
    private const int ScorchTicks = 160;
    private const int ScorchHollowTicks = 129;
    private const int HollowDelay = 10;
    private const int TicksPerRing = 40;
    private const int ScorchDistance = 3;
    private const float BlastRadius = 4.0f;
    private const int GhastlingPairs = 3;
    private const double GhastlingSpread = 3.0;
    private const float FullTurn = 360.0f;

    private int _ticks;
    private BlockPos _first;
    private BlockPos _second;

    public override ulong GetType() => TwilightReactor.ReactorType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ReactorBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not ReactorBlock || !state.GetValue(VanishingBlock.Active))
            return;
        ++_ticks;
        if (Level.IsClientSide)
            Hum();
        else if (_ticks % WorkRate == 0)
            Work();
    }

    private void Hum()
    {
        if (_ticks % WorkRate == 0 && _ticks <= LastHumTick)
            Level.PlayLocalSound(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, TwilightSounds.ReactorAmbient,
                SoundSource.Blocks, _ticks / 100.0f, _ticks / 100.0f, false, TwilightSounds.Range);
    }

    private void Work()
    {
        if (_ticks == WorkRate)
        {
            PickSides();
            ReactorCore.Build(Level, Pos);
        }

        int ticks = _ticks - DebrisStart;
        if (ticks is >= HollowDelay and <= HollowTicks)
            Hollow(Pos, ticks);
        if (ticks is >= 0 and <= DebrisTicks)
            ReactorBlast.Fill(Level, Pos, ticks / TicksPerRing, TwilightReactor.Debris, _ticks);
        Scorch(_first, _ticks - FirstScorch);
        Scorch(_second, _ticks - SecondScorch);
        if (_ticks < LastTick)
            return;
        for (int i = 0; i < GhastlingPairs; ++i)
        {
            Release(_first);
            Release(_second);
        }

        Level.DestroyBlock(Pos, false);
        Level.Explode(null, Pos.X, Pos.Y, Pos.Z, BlastRadius, true, true, false, false, false, BlastRadius);
    }

    private void Scorch(BlockPos center, int ticks)
    {
        if (ticks is >= HollowDelay and <= ScorchHollowTicks)
            Hollow(center, ticks);
        if (ticks is >= 0 and <= ScorchTicks)
            ReactorBlast.Scorch(Level, center, ticks / TicksPerRing, ticks);
    }

    private void Hollow(BlockPos center, int ticks)
    {
        ReactorBlast.Fill(Level, center, (ticks - HollowDelay) / TicksPerRing, GameBlocks.Air, ticks - HollowDelay);
    }

    private void Release(BlockPos center)
    {
        var ghastling = new CarminiteGhastling(Level);
        ghastling.MoveTo(center.X + ScatterGhastling(), center.Y + ScatterGhastling(), center.Z + ScatterGhastling(),
            Level.Random.NextFloat() * FullTurn, 0.0f);
        Level.AddEntity(ghastling);
    }

    private double ScatterGhastling() => (Level.Random.NextFloat() - 0.5) * GhastlingSpread;

    private void PickSides()
    {
        Random random = Level.Random;
        int x = PickSide(random);
        int y = PickSide(random);
        int z = PickSide(random);
        _first = Pos.Offset(x, y, z);
        BlockPos other = Pos.Offset(PickSide(random), PickSide(random), PickSide(random));
        _second = other == _first ? Pos.Offset(-x, -y, -z) : other;
    }

    private static int PickSide(Random random) => random.NextBoolean() ? ScorchDistance : -ScorchDistance;
}
