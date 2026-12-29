using ConsolesForever.Items;

namespace ArcTwilightForest.Flasks;

internal static class TwilightFlasks
{
    internal static Item Brittle { get; private set; }
    internal static Item Greater { get; private set; }

    internal static void Register()
    {
        Brittle = TwilightRegistry.AddItem("brittle_potion_flask", new FlaskItem(true), TwilightShelves.Items);
        Greater = TwilightRegistry.AddItem("greater_potion_flask", new FlaskItem(false), TwilightShelves.Items);
    }
}
