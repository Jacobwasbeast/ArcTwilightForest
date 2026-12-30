using System;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Trinkets;

internal static class EntityChange
{
    private static readonly string[] s_ownTraits =
        { "Attributes", "DeathTime", "Health", "HurtTime", "Passengers", "id" };

    internal static bool TryChange(LivingEntity old, ResourceLocation type)
    {
        Level level = old.Level;
        if (level.IsClientSide || EntityIO.NewEntity(type, level) is not LivingEntity changed)
            return false;
        string id = changed.GetStringUUID();
        changed.Load(Merge(old, changed));
        changed.SetUUID(id);
        changed.CopyPosition(old);
        changed.SetHealth(changed.GetMaxHealth());
        if (old is ISaddleable saddled && saddled.IsSaddled() && changed is not ISaddleable)
            old.SpawnAtLocation(new ItemInstance(Items.Saddle), 0.0f);
        level.AddEntity(changed);
        foreach (WeakReference<Entity> rider in old.GetPassengers().ToArray())
            if (rider.TryGetTarget(out Entity passenger))
                passenger.StartRiding(changed, true);
        old.Remove();
        (changed as Mob)?.SpawnAnim();
        level.PlaySound(null, changed.X, changed.Y, changed.Z, TwilightSounds.PowderUse, changed.GetSoundSource(),
            1.0f, 1.0f, TwilightSounds.Range);
        return true;
    }

    private static CompoundTag Merge(LivingEntity old, LivingEntity changed)
    {
        var merged = new CompoundTag();
        EntitySaveData.SaveWithoutId(changed, merged);
        var kept = new CompoundTag();
        EntitySaveData.SaveWithoutId(old, kept);
        foreach (string trait in s_ownTraits)
            kept.Remove(trait);
        merged.Merge(kept);
        return merged;
    }
}
