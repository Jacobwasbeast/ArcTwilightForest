using System;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal sealed class HydraHead
{
    private const int Necks = 5;
    private const float SkullSize = 4.0f;
    private const float NeckSize = 2.0f;
    private const int FirstActive = 3;
    private const int MostDamage = 120;
    private const int RespawnTicks = 140;
    private const int NeckDoomGap = 10;
    private const float Turn = 5.0f;
    private const float RoarTurn = 10.0f;
    private const float BiteTurnMin = 60.0f;
    private const float BiteTurnMax = 90.0f;
    private const double BiteReach = 16.0;
    private const double FlameTracking = 0.04;
    private const double HardFlameTracking = 0.1;
    private const float ShoulderHeight = 3.0f;
    private const double SwayCycle = 100000.0;

    private static readonly float[] s_pitchPeriods = { 20.0f, 5.0f, 7.0f, 20.0f, 5.0f, 7.0f, 7.0f };
    private static readonly float[] s_turnPeriods = { 10.0f, 6.0f, 5.0f, 5.0f, 10.0f, 5.0f, 6.0f };

    private readonly Hydra _hydra;
    private readonly HydraFlesh[] _necks = new HydraFlesh[Necks];
    private readonly HydraNeckline _neckline;
    private readonly HeadAim _aim;
    private HeadState _previous;
    private HeadState? _next;
    private int _needed;
    private int _progress;
    private int _damage;
    private int _respawn = -1;
    private int _dyingTicks;

    internal HydraHead(Hydra hydra, int number)
    {
        _hydra = hydra;
        Number = number;
        Skull = new HydraFlesh(hydra, this, "head", SkullSize);
        for (int i = 0; i < Necks; ++i)
            _necks[i] = new HydraFlesh(hydra, this, "neck", NeckSize);
        _neckline = new HydraNeckline(hydra, number);
        _aim = new HeadAim(hydra, Skull);
        State = number < FirstActive ? HeadState.Idle : HeadState.Dead;
        _previous = State;
        _needed = HeadPoses.GetDuration(State);
        _progress = _needed;
    }

    internal int Number { get; }

    internal HydraFlesh Skull { get; }

    internal HydraFlesh[] Neck => _necks;

    internal HeadAim Aim => _aim;

    internal HeadState State { get; private set; }

    internal int Progress => _progress;

    internal Entity Target { get; set; }

    internal bool IsOpportunist { get; set; }

    internal float Mouth { get; private set; }

    internal float OldMouth { get; private set; }

    internal bool IsDead => State is HeadState.Dying or HeadState.Dead;

    internal bool IsActive => State != HeadState.Dead;

    internal bool IsIdle => State == HeadState.Idle && _next is null or HeadState.Idle;

    internal bool IsBiting => State is HeadState.BiteBeginning or HeadState.BiteReady or HeadState.Biting ||
                              _next == HeadState.BiteBeginning;

    internal bool IsAttacking => State is HeadState.BiteBeginning or HeadState.BiteReady or HeadState.Biting
        or HeadState.FlameBeginning or HeadState.Flaming or HeadState.MortarBeginning or HeadState.MortarShooting;

    internal bool CanRespawn => State == HeadState.Dead && _respawn == -1;

    internal bool IsWornOut => !IsDead && _damage > MostDamage;

    internal void AddDamage(float amount) => _damage += (int)amount;

    internal void ScheduleRespawn() => _respawn = RespawnTicks;

    internal void CancelRespawn() => _respawn = -1;

    internal void Begin(HeadState state) => _next = state;

    internal void SwitchTo(HeadState state)
    {
        _next = state;
        _progress = _needed;
    }

    internal void Tick()
    {
        Skull.Advance();
        foreach (HydraFlesh neck in _necks)
            neck.Advance();
        MatchParts();
        if (_hydra.Level.IsClientSide)
        {
            _progress = Math.Min(_progress + 1, _needed);
            PlaceSkull();
            HeadSparks.Show(this);
        }
        else
        {
            CountRespawn();
            AdvanceState();
            PlaceSkull();
            Face();
            HeadAttacks.Run(_hydra, this);
        }

        Wither();
        _neckline.Lay(Skull, _necks);
    }

    internal int Pack()
    {
        return (int)State | ((int)_previous << 5) | ((byte)(Skull.YRot * 256.0f / 360.0f) << 10) |
               ((byte)(Skull.XRot * 256.0f / 360.0f) << 18);
    }

    internal void Unpack(int data)
    {
        var state = (HeadState)(data & 0x1F);
        _previous = (HeadState)((data >> 5) & 0x1F);
        if (state != State)
        {
            State = state;
            _progress = 0;
            _needed = HeadPoses.GetDuration(state);
        }

        Skull.YRot = Mth.WrapDegrees(((data >> 10) & 0xFF) * 360.0f / 256.0f);
        Skull.XRot = (sbyte)((data >> 18) & 0xFF) * 360.0f / 256.0f;
        Skull.YRotO = Skull.YRot - Mth.WrapDegrees(Skull.YRot - Skull.YRotO);
    }

    private void MatchParts()
    {
        if (!IsDead && !Skull.IsActive)
        {
            Skull.Activate();
            foreach (HydraFlesh neck in _necks)
                neck.Activate();
        }
        else if (!IsActive && Skull.IsActive)
        {
            Skull.Deactivate();
            foreach (HydraFlesh neck in _necks)
                neck.Deactivate();
        }
    }

    private void CountRespawn()
    {
        if (State != HeadState.Dead || _respawn < 0 || --_respawn > 0)
            return;
        _damage = 0;
        _respawn = -1;
        SwitchTo(HeadState.Born);
    }

    private void AdvanceState()
    {
        if (++_progress < _needed)
            return;
        HeadState next = _next ?? HeadPoses.GetNext(State);
        if (_next == null && IsOpportunist && next == HeadState.Cooldown)
        {
            IsOpportunist = false;
            next = HeadState.Idle;
        }

        _next = null;
        _previous = State;
        State = next;
        _needed = HeadPoses.GetDuration(next);
        _progress = 0;
    }

    private void PlaceSkull()
    {
        float progress = (float)_progress / _needed;
        HeadPose pose = HeadPose.Blend(progress, HeadPoses.Get(Number, _previous), HeadPoses.Get(Number, State));
        float time = (float)(_hydra.Level.GetGameTime() % SwayCycle);
        float nod = IsDead ? 0.0f : Mth.Sin(time / s_pitchPeriods[Number]) * 3.0f / 180.0f;
        float sway = IsDead ? 0.0f : Mth.Sin(time / s_turnPeriods[Number]) * 5.0f;
        float pitch = pose.Pitch * Mth.DegToRad + nod;
        float yaw = (_hydra.YBodyRot + pose.Turn + sway) * Mth.DegToRad;
        float reach = pose.Length * Mth.Cos(pitch);
        Skull.SetPos(_hydra.X - Mth.Sin(yaw) * reach, _hydra.Y + pose.Length * Mth.Sin(pitch) + ShoulderHeight,
            _hydra.Z + Mth.Cos(yaw) * reach);
        OldMouth = Mouth;
        Mouth = Mth.Lerp(HeadPoses.GetMouth(_previous), HeadPoses.GetMouth(State), progress);
    }

    private void Face()
    {
        switch (State)
        {
            case HeadState.BiteReady:
                if (Target != null)
                    _aim.Face(Target, Turn);
                if (Number == 2)
                    _aim.LimitTurn(BiteTurnMin, BiteTurnMax);
                else
                    _aim.LimitTurn(-BiteTurnMax, -BiteTurnMin);
                _aim.MarkAhead(BiteReach);
                break;
            case HeadState.Roaring:
                _aim.FaceSpot(RoarTurn);
                break;
            case HeadState.Flaming:
            case HeadState.FlameBeginning:
                if (Target != null)
                    _aim.MoveSpotTowards(Target,
                        _hydra.Level.GetDifficulty() == Difficulty.Hard ? HardFlameTracking : FlameTracking);
                _aim.FaceSpot(Turn);
                break;
            case HeadState.Dead:
            case HeadState.Dying:
                break;
            default:
                if (Target != null)
                    _aim.Face(Target, Turn);
                else
                    _aim.FaceAhead();
                break;
        }
    }

    private void Wither()
    {
        if (State != HeadState.Dying)
        {
            _dyingTicks = 0;
            return;
        }

        if (++_dyingTicks == 1)
        {
            Skull.Doom();
            if (!_hydra.Level.IsClientSide)
                _hydra.NameHead(this, "");
        }
        else if (_dyingTicks % NeckDoomGap == 0 && _dyingTicks / NeckDoomGap <= Necks)
            _necks[_dyingTicks / NeckDoomGap - 1].Doom();
    }
}
