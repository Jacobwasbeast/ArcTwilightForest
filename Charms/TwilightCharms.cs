using Arc.Api.Attachments;
using Arc.Api.Entity.Event;
using Arc.Api.Util;
using ArcTwilightForest.Materials;
using ConsolesForever.Items;

namespace ArcTwilightForest.Charms;

internal static class TwilightCharms
{
    internal static Item LesserLife { get; private set; }
    internal static Item GreaterLife { get; private set; }
    internal static Item KeepHeld { get; private set; }
    internal static Item KeepHotbar { get; private set; }
    internal static Item KeepAll { get; private set; }
    internal static AttachmentType<KeptItems> Kept { get; private set; }

    internal static void Register()
    {
        LesserLife = Add("charm_of_life_1");
        GreaterLife = Add("charm_of_life_2");
        KeepHeld = Add("charm_of_keeping_1");
        KeepHotbar = Add("charm_of_keeping_2");
        KeepAll = Add("charm_of_keeping_3");
        Kept = AttachmentRegistry.Create<KeptItems>(new Identifier(TwilightForestMod.Id, "kept_items"))
            .Persistent(KeptItems.Save, KeptItems.Load).CopyOnDeath().Register();
        ServerLivingEntityEvents.AllowDeath.Register(LifeCharm.AllowDeath);
        ServerPlayerEvents.BeforeInventoryDrop.Register(KeepingCharm.Protect);
        ServerPlayerEvents.AfterRespawn.Register(KeepingCharm.Return);
    }

    private static Item Add(string name) =>
        TwilightRegistry.AddItem(name, new UncommonItem(), TwilightShelves.Items);
}
