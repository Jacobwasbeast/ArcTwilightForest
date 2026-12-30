using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Flasks;

internal static class FlaskContents
{
    internal const int MostDoses = 3;
    private const string DosesKey = "Doses";
    private const string BreakageKey = "Breakage";

    internal static int GetDoses(ItemInstance flask) => flask.Tag?.GetInt(DosesKey) ?? 0;

    internal static int GetBreakage(ItemInstance flask) => flask.Tag?.GetInt(BreakageKey) ?? 0;

    internal static bool CanTake(ItemInstance flask, ItemInstance potion)
    {
        int doses = GetDoses(flask);
        return IsPotion(potion.GetItem()) && PotionUtils.GetPotion(potion) != Potions.Empty &&
               doses < MostDoses - GetBreakage(flask) && (doses == 0 || IsSameDrink(flask, potion));
    }

    internal static void AddDose(ItemInstance flask, ItemInstance potion)
    {
        if (GetDoses(flask) == 0)
            PotionUtils.SetPotionAndCustomEffects(flask, potion);
        flask.Tag.PutInt(DosesKey, GetDoses(flask) + 1);
    }

    internal static void RemoveDose(ItemInstance flask, int breakage)
    {
        int left = GetDoses(flask) - 1;
        if (left == 0)
            flask.Tag = null;
        else
            flask.Tag.PutInt(DosesKey, left);
        if (breakage == 0)
            return;
        flask.Tag ??= new CompoundTag();
        flask.Tag.PutInt(BreakageKey, breakage);
    }

    private static bool IsPotion(Item item) =>
        item == Items.Potion || item == Items.SplashPotion || item == Items.LingeringPotion;

    private static bool IsSameDrink(ItemInstance flask, ItemInstance potion)
    {
        return PotionUtils.GetPotion(flask) == PotionUtils.GetPotion(potion) &&
               PotionUtils.GetColor(flask) == PotionUtils.GetColor(potion) &&
               PotionUtils.GetCustomEffects(flask).Count == PotionUtils.GetCustomEffects(potion).Count;
    }
}
