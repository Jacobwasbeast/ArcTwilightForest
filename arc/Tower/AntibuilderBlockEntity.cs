using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Tower;

public sealed class AntibuilderBlockEntity : BlockEntity, ITickable
{
    internal const int Radius = 4;
    private const int Diameter = Radius * 2 + 1;
    private const int RevertChance = 10;
    private const int SlowScanTicks = 20;
    private const double PlayerRange = 16.0;

    private static readonly Tag<Block> s_ignored =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":antibuilder_ignores"));

    private BlockState[] _kept;
    private bool _scansSlowly;
    private int _ticks;
    private int _ticksUnchanged;

    public override ulong GetType() => TwilightDevices.AntibuilderType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new AntibuilderBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (Level.GetNearestPlayer(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, PlayerRange, false, PlayerRange) == null)
        {
            _kept = null;
            _ticks = 0;
            return;
        }

        ++_ticks;
        if (Level.IsClientSide)
            AntibuilderOutline.Draw(Level, Pos);
        else
            Watch();
    }

    private void Watch()
    {
        if (_kept == null)
        {
            if (!Level.HasChunksAt(Pos, Radius))
                return;
            Capture();
            _scansSlowly = true;
        }

        if (_scansSlowly && _ticks % SlowScanTicks != 0)
            return;
        if (Revert())
        {
            _scansSlowly = false;
            _ticksUnchanged = 0;
        }
        else if (++_ticksUnchanged > SlowScanTicks)
        {
            _scansSlowly = true;
        }
    }

    private void Capture()
    {
        _kept = new BlockState[Diameter * Diameter * Diameter];
        for (int i = 0; i < _kept.Length; ++i)
            _kept[i] = Level.GetBlockState(At(i));
    }

    private bool Revert()
    {
        bool isReverting = false;
        for (int i = 0; i < _kept.Length; ++i)
        {
            BlockPos pos = At(i);
            BlockState state = Level.GetBlockState(pos);
            if (_kept[i].GetBlock() == state.GetBlock())
                continue;
            if (Revert(pos, state, _kept[i]))
                isReverting = true;
            else
                _kept[i] = state;
        }

        return isReverting;
    }

    private bool Revert(BlockPos pos, BlockState state, BlockState kept)
    {
        bool isEmpty = state.GetMaterial() == Material.Air;
        if (isEmpty && !kept.GetMaterial().BlocksMotion() || state.GetDestroySpeed(Level, pos) < 0.0f
                                                         || s_ignored.Contains(state.GetBlock())
                                                         || s_ignored.Contains(kept.GetBlock()))
            return false;
        if (Level.Random.NextInt(RevertChance) != 0)
            return true;
        BlockState next = kept.GetMaterial() == Material.Air
            ? GameBlocks.Air.DefaultBlockState
            : TwilightDevices.Antibuilt.DefaultBlockState;
        if (isEmpty)
            Level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(next));
        Level.SetBlock(pos, next, Block.UpdateAll, false);
        return true;
    }

    private BlockPos At(int index)
    {
        return Pos.Offset(index / (Diameter * Diameter) - Radius, index / Diameter % Diameter - Radius,
            index % Diameter - Radius);
    }
}
