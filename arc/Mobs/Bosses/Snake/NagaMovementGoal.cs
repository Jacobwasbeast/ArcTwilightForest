using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses.Snake;

internal sealed class NagaMovementGoal : Goal
{
    private const int FirstCircle = 15;
    private const float LookSpeed = 30.0f;
    private const float CreepSpeed = 0.1f;
    private const double ChargeSpeed = 1.5;
    private const double ChargeDepth = 5.0;
    private const double WideCircle = 14.0;
    private const double TightCircle = 12.0;
    private const double RunUp = 16.0;
    private const float RattleVolume = 4.0f;
    private const float MostStunless = 0.5f;
    private const int CrumbleSparks = 20;

    private readonly Naga _naga;
    private int _ticks = FirstCircle;
    private bool _isClockwise;
    private bool _hasDecidedStun;

    internal NagaMovementGoal(Naga naga)
    {
        _naga = naga;
        SetRequiredControlFlags(1 | 2);
    }

    internal NagaMood Mood { get; private set; } = NagaMood.Circle;

    public override string GetName() => "NagaMovement";

    public override bool CanUse() => _naga.GetTarget() is { } target && _naga.IsHomeWith(target);

    public override void Stop()
    {
        Mood = NagaMood.Circle;
        _ticks = FirstCircle;
        _isClockwise = false;
    }

    public override void Tick()
    {
        PathNavigation navigation = _naga.GetNavigation();
        if (!navigation.IsDone())
        {
            if (navigation.IsStuck)
                navigation.Stop();
            return;
        }

        if (_naga.GetTarget() is not { } target)
            return;
        if (_ticks-- <= 0)
            Move(target);
        else
            Act(target);
    }

    internal void Daze()
    {
        Mood = NagaMood.Daze;
        _naga.GetNavigation().Stop();
        _ticks = 60 + _naga.GetRandom().NextInt(40);
    }

    internal void Circle()
    {
        Mood = NagaMood.Circle;
        _ticks += 10 + _naga.GetRandom().NextInt(10);
        _hasDecidedStun = false;
    }

    internal void CutStunShort()
    {
        _ticks = 0;
        Circle();
    }

    private void Move(LivingEntity target)
    {
        switch (Mood)
        {
            case NagaMood.Intimidate:
                _isClockwise = !_isClockwise;
                if (target.BoundingBox.MinY > _naga.BoundingBox.MaxY)
                    Crumble();
                else
                    Charge();
                break;
            case NagaMood.Crumble:
                Charge();
                break;
            case NagaMood.Circle:
                Mood = NagaMood.Intimidate;
                _naga.PlaySound(TwilightBosses.NagaRattle, RattleVolume, _naga.GetVoicePitch());
                _ticks += 15 + _naga.GetRandom().NextInt(10);
                break;
            default:
                Circle();
                break;
        }
    }

    private void Act(LivingEntity target)
    {
        switch (Mood)
        {
            case NagaMood.Intimidate:
                Threaten(target);
                break;
            case NagaMood.Crumble:
                _naga.GetNavigation().Stop();
                CrumbleBelow(target, 2);
                CrumbleBelow(target, 3);
                break;
            case NagaMood.Charge:
            case NagaMood.StunlessCharge:
                GoAround(target, ChargeDepth, Math.PI, ChargeSpeed);
                _naga.IsCharging = true;
                break;
            case NagaMood.Circle:
                _naga.IsCharging = false;
                _naga.IsDazed = false;
                double radius = _ticks == 2 ? RunUp : _ticks % 2 == 0 ? TightCircle : WideCircle;
                GoAround(target, radius, _ticks == 1 ? 0.1 : 1.0, 1.0);
                break;
            default:
                _naga.GetNavigation().Stop();
                _naga.IsDazed = true;
                _naga.IsCharging = false;
                break;
        }
    }

    private void Threaten(LivingEntity target)
    {
        _naga.GetNavigation().Stop();
        _naga.GetLookControl().SetLookAt(target, LookSpeed, LookSpeed);
        _naga.LookAt(target, LookSpeed, LookSpeed);
        _naga.Zza = CreepSpeed;
        if (_hasDecidedStun)
            return;
        _hasDecidedStun = true;
        float wear = 0.75f - _naga.GetHealth() / _naga.GetMaxHealth();
        float chance = Mth.Clamp(wear + _naga.Level.GetDifficulty().Id * 0.05f, 0.0f, MostStunless);
        _naga.IsStunless = _naga.GetRandom().NextFloat() * 0.75f < chance;
    }

    private void Crumble()
    {
        Mood = NagaMood.Crumble;
        _naga.GetNavigation().Stop();
        _ticks = 20 + _naga.GetRandom().NextInt(20);
    }

    private void Charge()
    {
        Mood = _naga.IsStunless ? NagaMood.StunlessCharge : NagaMood.Charge;
        _ticks = 2;
    }

    private void GoAround(LivingEntity target, double radius, double turn, double speed)
    {
        double angle = Math.Atan2(_naga.Z - target.Z, _naga.X - target.X) + (_isClockwise ? turn : -turn);
        var spot = new BlockPos(target.X + Math.Cos(angle) * radius, Math.Min(_naga.BoundingBox.MinY, target.Y),
            target.Z + Math.Sin(angle) * radius);
        _naga.GetNavigation().MoveTo(spot.X, spot.Y, spot.Z, speed);
    }

    private void CrumbleBelow(LivingEntity target, int range)
    {
        Level level = _naga.Level;
        int floor = (int)_naga.BoundingBox.MinY;
        int height = (int)target.BoundingBox.MinY;
        if (!Griefing.IsAllowed(level) || height <= floor)
            return;
        Random random = _naga.GetRandom();
        int y = height - random.NextInt(range) + random.NextInt(range - 1);
        var pos = new BlockPos((int)target.X + random.NextInt(range) - random.NextInt(range), y <= floor ? height : y,
            (int)target.Z + random.NextInt(range) - random.NextInt(range));
        if (!Griefing.CanBreak(level, pos, level.GetBlockState(pos)))
            return;
        level.DestroyBlock(pos, true);
        ((ServerLevel)level).SendParticles(ParticleType.ParticleCrit, false, _naga.X, _naga.Y + _naga.BbHeight * 0.5,
            _naga.Z, CrumbleSparks, _naga.BbWidth * 0.5, _naga.BbHeight * 0.25, _naga.BbWidth * 0.5, 0.0, null);
    }
}
