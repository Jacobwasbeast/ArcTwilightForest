using ArcTwilightForest.Sounds;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Flasks;

internal static class FlaskPouring
{
    private const float VolumePerDose = 0.25f;
    private const float LowestPitch = 0.9f;
    private const float PitchRange = 0.1f;

    internal static bool TryPour(Slot slot, Player player)
    {
        ItemInstance carried = player.Inventory.Carried;
        ItemInstance resting = slot.GetItem();
        if (carried.IsEmpty() || resting.IsEmpty() || !slot.MayPickup(player))
            return false;
        bool isFlaskCarried = carried.GetItem() is FlaskItem;
        ItemInstance flask = isFlaskCarried ? carried : resting;
        ItemInstance potion = isFlaskCarried ? resting : carried;
        if (flask.GetItem() is not FlaskItem || !FlaskContents.CanTake(flask, potion))
            return false;
        ItemInstance filled = flask.GetCount() > 1 ? flask.Split(1) : flask;
        FlaskContents.AddDose(filled, potion);
        if (!player.Abilities.Instabuild)
        {
            potion.Shrink(1);
            if (potion.IsEmpty() && isFlaskCarried)
                slot.Set(ItemInstance.Empty);
            else if (potion.IsEmpty())
                player.Inventory.SetCarried(ItemInstance.Empty);
            FlaskItem.Give(player, new ItemInstance(Items.GlassBottle));
        }

        slot.SetChanged();
        if (filled != flask)
            FlaskItem.Give(player, filled);
        PlayFill(filled, player);
        return true;
    }

    private static void PlayFill(ItemInstance filled, Player player)
    {
        if (!player.Level.IsClientSide)
            player.Level.PlaySound(null, player.X, player.Y, player.Z, TwilightSounds.FlaskFill,
                SoundSource.Players, FlaskContents.GetDoses(filled) * VolumePerDose,
                player.Level.Random.NextFloat() * PitchRange + LowestPitch, TwilightSounds.Range);
    }
}
