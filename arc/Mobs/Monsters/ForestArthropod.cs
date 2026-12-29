using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public abstract class ForestArthropod : ForestMonster
{
    protected ForestArthropod(Level level) : base(level) => Categories |= (int)EntityCategoryFlags.Arthropod;

    public override MobType GetMobType() => MobType.Arthropod;
}
