using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

public class HydraPart : MultiEntityMobPart
{
    private const int DoomTicks = 20;
    private const int Puffs = 10;
    private const int LargePuffChance = 5;
    private const double PuffDrift = 0.02;

    private readonly float _width;
    private readonly float _height;
    private bool _isDoomed;

    internal HydraPart(Hydra hydra, string name, float width, float height) : base(hydra, name, 0.0f, 0.0f)
    {
        _width = width;
        _height = height;
        SetPos(hydra.X, hydra.Y, hydra.Z);
    }

    internal bool IsActive { get; private set; }

    internal int DoomTime { get; private set; }

    public override bool IsPickable() => IsActive;

    public override bool DisplayFireAnimation() => false;

    internal void Activate()
    {
        IsActive = true;
        _isDoomed = false;
        DoomTime = 0;
        SetSize(_width, _height);
    }

    internal void Deactivate()
    {
        IsActive = false;
        SetSize(0.0f, 0.0f);
    }

    internal void Doom() => _isDoomed = true;

    internal void Advance()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        YRotO = YRot;
        XRotO = XRot;
        ++TickCount;
        ClearFire();
        if (!_isDoomed || !IsActive)
            return;
        if (Level.IsClientSide)
            Puff();
        if (++DoomTime >= DoomTicks)
            Deactivate();
    }

    internal void Point(float yaw, float pitch)
    {
        YRotO = yaw - Mth.WrapDegrees(yaw - YRotO);
        YRot = yaw;
        XRot = pitch;
    }

    private void Puff()
    {
        for (int i = 0; i < Puffs; ++i)
            Level.AddParticle(
                Random.NextInt(LargePuffChance) == 0
                    ? ParticleType.ParticleLargeExplode
                    : ParticleType.ParticleExplode, X + (Random.NextFloat() - 0.5f) * BbWidth,
                Y + Random.NextFloat() * BbHeight, Z + (Random.NextFloat() - 0.5f) * BbWidth,
                Random.NextGaussian() * PuffDrift, Random.NextGaussian() * PuffDrift,
                Random.NextGaussian() * PuffDrift, Array.Empty<int>());
    }
}
