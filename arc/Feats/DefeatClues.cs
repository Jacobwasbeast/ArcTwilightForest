using System.Collections.Generic;
using Arc.Api.Entity.Event;
using ArcTwilightForest.Mobs;
using ArcTwilightForest.Mobs.Bosses;
using ArcTwilightForest.Terrain;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Feats;

internal static class DefeatClues
{
    private static readonly List<DefeatClue> s_clues = new();
    private static Item s_jerky;
    private static FeatClue s_jerkyClue;

    internal static void Register() => ServerLivingEntityEvents.AfterDeath.Register(Note);

    internal static void Add(FeatClue clue, MobKind kind, Landmark? place = null) =>
        s_clues.Add(new DefeatClue(clue, kind, place));

    internal static void SetJerky(FeatClue clue, Item jerky)
    {
        s_jerkyClue = clue;
        s_jerky = jerky;
    }

    private static void Note(LivingEntity victim, DamageSource source)
    {
        if (victim.Level is not ServerLevel level)
            return;
        Player killer = source.GetEntity() as Player ??
                        (victim.LastHurtByPlayerTime > 0 ? victim.LastHurtByPlayer : null);
        if (killer != null)
            Credit(killer, victim, source);
        if (victim is not ForestBoss boss)
            return;
        foreach (ServerPlayer player in level.Server.Players.Players)
        {
            if (player != killer && boss.WasFoughtBy(player))
                Credit(player, victim, source);
        }
    }

    private static void Credit(Player player, LivingEntity victim, DamageSource source)
    {
        ulong type = victim.GetType();
        foreach (DefeatClue clue in s_clues)
        {
            if (clue.Kind.GameType == type && clue.IsPlacedAt(victim))
                clue.Clue.Give(player);
        }

        if (victim.Level.Dimension.GetDimensionType() == TwilightWorld.Forest && MobTag.Hunted.Contains(victim))
            WanderFeats.Hunted.Give(player);
        if (source.GetDirectEntity() == player && player.GetMainHandItem().GetItem() == s_jerky &&
            victim is Zombie zombie && zombie.IsBaby() && zombie.GetVehicle() is Chicken)
            s_jerkyClue.Give(player);
    }
}
