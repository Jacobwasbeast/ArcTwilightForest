using ConsolesForever.Entities;

namespace ArcTwilightForest.Mobs.Goals;

internal interface IBreather
{
    bool IsBreathing { get; set; }

    void BreatheOn(Entity target);
}
