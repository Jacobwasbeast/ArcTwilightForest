using System;
using Arc.Api.Attachments;
using Arc.Api.Content;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.GameRules;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util;

namespace ArcTwilightForest.Woods.Boats;

internal static class WoodBoats
{
    private const int Fuel = 1200;
    private const int MostAtOnce = 40;
    private const int PlankScraps = 3;
    private const int StickScraps = 2;
    private const string WoodTag = "Wood";
    private const string ChestTag = "Chest";

    private static readonly Item[] s_boats = new Item[TwilightWoods.All.Length];
    private static readonly Item[] s_chestBoats = new Item[TwilightWoods.All.Length];

    private static AttachmentType<BoatBuild> s_build;
    private static AttachmentType<NonNullList<ItemInstance>> s_cargo;

    internal static void Register()
    {
        s_build = AttachmentRegistry.Create<BoatBuild>(TwilightRegistry.Id("boat_build"))
            .Persistent((tag, build) =>
            {
                tag.PutString(WoodTag, build.Wood.Species.Name);
                tag.PutBoolean(ChestTag, build.HasChest);
            }, tag => new BoatBuild(TwilightWoods.Get(tag.GetString(WoodTag)), tag.GetBoolean(ChestTag)))
            .Synced((buffer, build) =>
            {
                buffer.WriteString(build.Wood.Species.Name);
                buffer.WriteBoolean(build.HasChest);
            }, buffer => new BoatBuild(TwilightWoods.Get(buffer.ReadString()), buffer.ReadBoolean())).Register();
        s_cargo = AttachmentRegistry.Create<NonNullList<ItemInstance>>(TwilightRegistry.Id("boat_cargo"))
            .InitialValue(BoatChest.MakeItems)
            .Persistent((tag, items) => ContainerHelper.SaveAllItems(tag, items), BoatChest.Load).Register();
        for (int i = 0; i < s_boats.Length; ++i)
        {
            WoodSet wood = TwilightWoods.All[i];
            s_boats[i] = AddItem(wood.Species.Name + "_boat", new WoodBoatItem(new BoatBuild(wood, false)));
            s_chestBoats[i] = AddItem(wood.Species.Name + "_chest_boat",
                new WoodBoatItem(new BoatBuild(wood, true)));
        }
    }

    internal static BoatBuild Of(Boat boat) => boat.Attachments().Get(s_build);

    internal static bool HasChest(Entity entity) => entity is Boat boat && Of(boat) is { HasChest: true };

    internal static Item GetItem(BoatBuild build) =>
        (build.HasChest ? s_chestBoats : s_boats)[Array.IndexOf(TwilightWoods.All, build.Wood)];

    internal static Boat Make(Level level, BoatBuild build)
    {
        var boat = new Boat(level);
        boat.Attachments().Set(s_build, build);
        return boat;
    }

    internal static BoatChest GetChest(Boat boat) => new(boat, boat.Attachments().GetOrCreate(s_cargo));

    internal static void SpillCargo(Boat boat)
    {
        if (boat.Attachments().Has(s_cargo))
            Containers.DropContents(boat.Level, boat, GetChest(boat));
    }

    internal static void Smash(Boat boat, BoatBuild build)
    {
        boat.CauseFallDamage(boat.FallDistance, 1.0f);
        boat.FallDistance = 0.0f;
        SpillCargo(boat);
        boat.Remove();
        if (!boat.Level.GetGameRules().GetBoolean((int)GameRulesRule.Doentitydrops))
            return;
        boat.SpawnAtLocation(new ItemInstance(build.Wood.Planks, PlankScraps), 0.0f);
        boat.SpawnAtLocation(Items.Stick, StickScraps, 0.0f);
        if (build.HasChest)
            boat.SpawnAtLocation(new ItemInstance(Blocks.Chest), 0.0f);
    }

    internal static bool HasTooMany(Level level) =>
        level.CountInstanceOf(EntityType.Boat, true, null, null) >= MostAtOnce;

    private static Item AddItem(string name, Item item)
    {
        TwilightRegistry.AddItem(name, item, TwilightShelves.Items);
        FuelRegistry.Instance.Add(item, Fuel);
        DispenserBlock.DispenserRegistry.Add(item, new WoodBoatDispensing());
        return item;
    }
}
