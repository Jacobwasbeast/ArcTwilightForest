using Arc.Api.Util;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Tower;

public sealed class BuilderBlockEntity : BlockEntity, ITickable
{
    private const int MostBlocks = 16;
    private const int TicksPerBlock = 10;
    private const int TimeoutTicks = 60;
    private const int DissolveTicks = 4;
    private const double PlayerRange = 16.0;
    private const float Volume = 0.75f;
    private const float Pitch = 1.2f;
    private const float QuarterTurn = 90.0f;

    private bool _isBuilding;
    private int _ticksBuilding;
    private int _ticksStopped;
    private int _blocksBuilt;
    private BlockPos _last;
    private Player _guide;

    public override ulong GetType() => TwilightDevices.BuilderType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BuilderBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            return;
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not BuilderBlock || state.GetValue(BuilderBlock.Phase) != BuilderPhase.Active)
            return;
        if (_isBuilding)
            Build();
        else if (++_ticksStopped == TimeoutTicks)
        {
            Level.SetBlockAndUpdate(Pos, state.SetValue(BuilderBlock.Phase, BuilderPhase.Timeout));
            Level.AddToTickNextTick(Pos, state.GetBlock(), DissolveTicks);
        }
    }

    internal void Start()
    {
        if (_isBuilding)
            return;
        _isBuilding = true;
        Reset();
    }

    internal void Reset()
    {
        _blocksBuilt = 0;
        _last = Pos;
        _ticksStopped = 0;
    }

    private void Build()
    {
        _guide ??= Level.GetNearestPlayer(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, PlayerRange, false, PlayerRange);
        if (++_ticksBuilding % TicksPerBlock != 0 || _guide == null)
            return;
        BlockPos next = _last.Relative(GetFacing(_guide));
        if (_blocksBuilt > MostBlocks || !Level.IsEmptyBlock(next))
        {
            _isBuilding = false;
            _guide = null;
            _ticksStopped = 0;
            return;
        }

        Level.SetBlockAndUpdate(next, TwilightDevices.Built.DefaultBlockState);
        Level.PlaySound(null, Pos, TwilightSounds.BuilderCreate, SoundSource.Blocks, Volume, Pitch,
            TwilightSounds.Range);
        _last = next;
        ++_blocksBuilt;
    }

    private static Direction GetFacing(Player player)
    {
        return (Mth.Floor(player.XRot / QuarterTurn + 1.5) & 3) switch
        {
            0 => Direction.UP,
            2 => Direction.Down,
            _ => player.GetDirection()
        };
    }
}
