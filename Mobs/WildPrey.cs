using System;
using Arc.Api.Event.Lifecycle;
using ArcTwilightForest.Mobs.Animals;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs;

internal static class WildPrey
{
    private const int CatPriority = 1;
    private const int FoxPriority = 6;
    private const int WolfPriority = 7;

    internal static void Register() => ServerEntityEvents.EntityLoad.Register((entity, world) => Tempt(entity));

    private static void Tempt(Entity entity)
    {
        switch (entity)
        {
            case Cat cat:
                AddTamable(cat, CatPriority, typeof(DwarfRabbit), typeof(Squirrel), typeof(TinyBird));
                break;
            case Ocelot ocelot:
                Add(ocelot, CatPriority, typeof(DwarfRabbit), typeof(Squirrel), typeof(TinyBird));
                break;
            case Fox fox:
                Add(fox, FoxPriority, typeof(DwarfRabbit), typeof(Squirrel));
                break;
            case Wolf wolf when wolf.GetType() == GameEntityType.Wolf:
                AddTamable(wolf, WolfPriority, typeof(DwarfRabbit), typeof(Squirrel), typeof(Bighorn));
                break;
        }
    }

    private static void AddTamable(TamableAnimal hunter, int priority, params Type[] prey)
    {
        foreach (Type kind in prey)
            hunter.TargetSelector.AddGoal(priority, new NonTameRandomTargetGoal(hunter, kind, true, null, false), true);
    }

    private static void Add(PathfinderMob hunter, int priority, params Type[] prey)
    {
        foreach (Type kind in prey)
        {
            hunter.TargetSelector.AddGoal(priority,
                new NearestAttackableTargetGoal(hunter, kind, true, false, false), true);
        }
    }
}
