using System.Collections.Generic;
using ArcTwilightForest.Scepters;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichShadows
{
    private const int Most = 2;
    private const int FirstRest = 60;
    private const int RestSpread = 3;
    private const double Reach = 32.0;
    private const double Climb = 16.0;

    private readonly Lich _lich;
    private readonly List<Lich> _all = new();

    internal LichShadows(Lich lich) => _lich = lich;

    internal List<Lich> All
    {
        get
        {
            _all.RemoveAll(shadow => !shadow.IsAlive());
            return _all;
        }
    }

    internal void TryCast(LivingEntity target)
    {
        if (All.Count >= Most || _lich.Leap.FindSpot(target) is not { } spot)
            return;
        var shadow = new Lich(_lich.Level);
        shadow.Follow(_lich);
        shadow.SetPos(spot.X, spot.Y, spot.Z);
        shadow.SetItemInHand(InteractionHand.MainHand, new ItemInstance(TwilightScepters.TwilightScepter));
        shadow.VanishAlong(_lich);
        if (!_lich.Level.AddEntity(shadow))
            return;
        Random random = _lich.GetRandom();
        shadow.SetTarget(target);
        shadow.AttackRest = FirstRest + random.NextInt(RestSpread) - random.NextInt(RestSpread);
        _all.Add(shadow);
    }

    internal bool TryAdopt(Lich shadow)
    {
        if (All.Count >= Most)
            return false;
        shadow.Follow(_lich);
        shadow.SetTarget(_lich.GetTarget());
        _all.Add(shadow);
        return true;
    }

    internal void Dismiss()
    {
        foreach (Lich shadow in All)
        {
            shadow.Leap.ShowVanishing();
            shadow.Remove();
        }

        _all.Clear();
    }

    internal static Lich FindMaster(Lich shadow)
    {
        foreach (Entity entity in shadow.Level.GetEntitiesOfClass(typeof(Lich),
                     shadow.BoundingBox.Grow(Reach, Climb, Reach)))
            if (entity is Lich { IsShadow: false } lich && lich.IsAlive() && lich.Shadows.TryAdopt(shadow))
                return lich;
        return null;
    }
}
