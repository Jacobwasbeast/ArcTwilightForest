using ArcTwilightForest.Candles;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;
using ConsolesForever.Entities.Ai.Selectors;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichLeap
{
    private const int Tries = 100;
    private const int PickyTries = 85;
    private const double Reach = 16.0;
    private const double Drop = 2.0;
    private const double ClosestSqr = 25.0;
    private const float QuickTurn = 100.0f;
    private const float Volume = 0.75f;
    private const int VanishClouds = 128;
    private const int AppearFlames = 64;
    private const double Drift = 0.02;

    private readonly Lich _lich;

    internal LichLeap(Lich lich) => _lich = lich;

    internal Vector3d? FindSpot(Entity target)
    {
        if (target == null)
            return null;
        Random random = _lich.GetRandom();
        for (int i = 0; i < Tries; ++i)
        {
            double x = target.X + random.NextGaussian() * Reach;
            double z = target.Z + random.NextGaussian() * Reach;
            if (FindFloor(x, target.Y + Drop, z) is not { } y || (i < PickyTries && y < target.Y))
                continue;
            if (IsRoomy(x, y, z) && IsInSight(x, y, z, target) && !_lich.IsAstray(x, y, z) &&
                target.DistanceToSqr(x, y, z) >= ClosestSqr)
                return new Vector3d(x, y, z);
        }

        return null;
    }

    internal bool ToNewTarget(double range)
    {
        LivingEntity target = PickPlayer(range) ?? _lich.GetTarget();
        if (target == null)
            return false;
        _lich.SetTarget(target);
        if (!ToSightOf(target))
            return false;
        foreach (Lich shadow in _lich.Shadows.All)
        {
            shadow.SetTarget(target);
            shadow.Leap.ToSightOf(target);
        }

        return true;
    }

    internal bool ToSightOf(Entity target)
    {
        if (FindSpot(target) is not { } spot)
            return false;
        Move(spot.X, spot.Y, spot.Z);
        _lich.GetLookControl().SetLookAt(target, QuickTurn, QuickTurn);
        _lich.YBodyRot = _lich.YRot;
        return true;
    }

    internal void Home()
    {
        if (!_lich.Home.IsIn(_lich.Level))
            return;
        BlockPos home = _lich.Home.Center.Value;
        BlockPos floor = home.Below(2);
        if (_lich.Level.IsEmptyBlock(floor))
            _lich.Level.SetBlockAndUpdate(floor, TwilightRegistry.FindBlock("bold_stone_pillar").DefaultBlockState);
        if (_lich.Level.IsEmptyBlock(home.Below()))
            home = home.Below();
        Move(home.X + 0.5, home.Y, home.Z + 0.5);
    }

    internal void ShowArrival()
    {
        Scatter(_lich.IsShadow ? ParticleType.ParticleSmoke : CandleFlames.Ominous, AppearFlames, Drift);
        _lich.PlaySound(TwilightLich.Teleport, 1.125f, 1.125f);
    }

    internal void ShowVanishing() =>
        Scatter(ParticleType.ParticleSmoke, _lich.IsShadow ? VanishClouds / 2 : VanishClouds, 0.0);

    private LivingEntity PickPlayer(double range)
    {
        Random random = _lich.GetRandom();
        LivingEntity pick = null;
        int count = 0;
        foreach (Player player in _lich.Level.Players)
            if (player.IsAlive() && player.Dimension == _lich.Dimension &&
                EntitySelector.NoCreativeOrSpectator.Apply(player) &&
                player.DistanceToSqr(_lich) < range * range && random.NextInt(++count) == 0)
                pick = player;
        return pick;
    }

    private double? FindFloor(double x, double y, double z)
    {
        var feet = new BlockPos(x, y, z);
        if (!_lich.Level.HasChunkAt(feet))
            return null;
        while (!_lich.Level.GetBlockState(feet.Below()).GetMaterial().BlocksMotion())
        {
            feet = feet.Below();
            y -= 1.0;
            if (feet.Y < 1)
                return null;
        }

        return y;
    }

    private bool IsRoomy(double x, double y, double z)
    {
        AABB box = _lich.BoundingBox.Move(x - _lich.X, y - _lich.Y, z - _lich.Z);
        return _lich.Level.GetCollisionAABBs(_lich, box, false, false, false).Count == 0 &&
               !_lich.Level.ContainsAnyLiquid(box);
    }

    private bool IsInSight(double x, double y, double z, Entity target)
    {
        return _lich.Level.Clip(Vec3.NewTemp(x, y + _lich.GetEyeHeight(), z),
            Vec3.NewTemp(target.X, target.Y + target.GetEyeHeight(), target.Z)) == null;
    }

    private void Move(double x, double y, double z)
    {
        ShowVanishing();
        _lich.TeleportTo(x, y, z);
        _lich.PlaySound(TwilightLich.Teleport, Volume, Volume);
        _lich.VanishBriefly();
    }

    private void Scatter(ParticleType particle, int count, double drift)
    {
        _lich.Level.SendParticles(particle, false, _lich.X, _lich.Y + _lich.BbHeight / 2.0f, _lich.Z, count,
            _lich.BbWidth / 2.0f, _lich.BbHeight / 4.0f, _lich.BbWidth / 2.0f, drift, null);
    }
}
