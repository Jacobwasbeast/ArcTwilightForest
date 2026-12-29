using Arc.Api.Entity;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Bows;

internal static class TwilightBows
{
    private const float ArrowWidth = 0.5f;
    private const int Range = 150;

    internal static EntityType<SeekerArrow> SeekerArrowType { get; private set; }
    internal static EntityType<IceArrow> IceArrowType { get; private set; }
    internal static Item Triple { get; private set; }
    internal static Item Seeker { get; private set; }
    internal static Item Ice { get; private set; }
    internal static Item Ender { get; private set; }

    internal static void Register()
    {
        ArrowOrigins.Register();
        SeekerArrowType = TwilightProjectiles.Add<SeekerArrow>("seeker_arrow", (type, level) => new SeekerArrow(level),
            ArrowWidth, Range, 1, EntityType.Arrow);
        SeekerArrow.DefineData();
        IceArrowType = TwilightProjectiles.Add<IceArrow>("ice_arrow", (type, level) => new IceArrow(level), ArrowWidth,
            Range, 1, EntityType.Arrow);
        Triple = Add("triple_bow", new TripleBowItem());
        Seeker = Add("seeker_bow", new SeekerBowItem());
        Ice = Add("ice_bow", new IceBowItem());
        Ender = Add("ender_bow", new EnderBowItem());
    }

    private static Item Add(string name, Item bow) => TwilightRegistry.AddItem(name, bow, TwilightShelves.Equipment);
}
