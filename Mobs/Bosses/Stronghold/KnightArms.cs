using ArcTwilightForest.Gear;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

internal static class KnightArms
{
    internal const int Kinds = 3;
    private const int Pickaxes = 8;
    private const float AxeSpeed = 0.75f;
    private const float PickaxeSpeed = 0.5f;
    private const float HandHeight = 0.82f;

    private static readonly Item s_sword = TwilightRegistry.FindItem("knightmetal_sword");
    private static readonly Item s_axe = TwilightRegistry.FindItem("knightmetal_axe");
    private static readonly Item s_helmet = TwilightRegistry.FindItem("phantom_helmet");
    private static readonly Item s_plate = TwilightRegistry.FindItem("phantom_chestplate");

    internal static Item Axe => s_axe;

    internal static void Dress(KnightPhantom knight)
    {
        knight.SetItemSlot(EquipmentSlot.Mainhand, new ItemInstance(s_sword));
        knight.SetItemSlot(EquipmentSlot.Chest, new ItemInstance(s_plate));
        knight.SetItemSlot(EquipmentSlot.Head, new ItemInstance(s_helmet));
    }

    internal static void Hold(KnightPhantom knight, int kind) =>
        knight.SetItemSlot(EquipmentSlot.Mainhand,
            new ItemInstance(kind == 0 ? s_sword : kind == 1 ? s_axe : TwilightGear.KnightmetalPickaxe));

    internal static bool HasSword(KnightPhantom knight) => knight.GetMainHandItem().GetItem() == s_sword;

    internal static int PickShard(Random random) => Item.GetId(random.NextBoolean() ? s_helmet : s_sword);

    internal static void Throw(KnightPhantom knight, LivingEntity target)
    {
        Item held = knight.GetMainHandItem().GetItem();
        if (held == s_axe)
            ThrowAxe(knight, target);
        else if (held == TwilightGear.KnightmetalPickaxe)
            ThrowPickaxes(knight);
    }

    private static void ThrowAxe(KnightPhantom knight, LivingEntity target)
    {
        float yaw = knight.YBodyRot * Mth.DegToRad;
        double x = knight.X + Mth.Cos(yaw);
        double z = knight.Z + Mth.Sin(yaw);
        PlayThrow(knight, KnightSounds.Axe);
        Launch(knight, false, x, z, knight.YRot, target.X - x,
            target.BoundingBox.MinY + target.BbHeight / 2.0f - knight.Y - knight.BbHeight / 2.0f, target.Z - z,
            AxeSpeed);
    }

    private static void ThrowPickaxes(KnightPhantom knight)
    {
        PlayThrow(knight, KnightSounds.Pickaxe);
        for (int i = 0; i < Pickaxes; ++i)
        {
            float angle = i * 2.0f * Mth.PI / Pickaxes;
            float x = Mth.Cos(angle);
            float z = Mth.Sin(angle);
            Launch(knight, true, knight.X + x, knight.Z + z, angle * Mth.RadToDeg, x, 0.0, z, PickaxeSpeed);
        }
    }

    private static void Launch(KnightPhantom knight, bool isPickaxe, double x, double z, float yaw, double wayX,
        double wayY, double wayZ, float speed)
    {
        var weapon = new ThrownWeapon(knight.Level, knight, isPickaxe);
        weapon.MoveTo(x, knight.Y + knight.BbHeight * HandHeight, z, yaw, knight.XRot);
        weapon.Shoot(wayX, wayY, wayZ, speed, 1.0f);
        knight.Level.AddEntity(weapon);
    }

    private static void PlayThrow(KnightPhantom knight, SoundEvent sound)
    {
        Random random = knight.GetRandom();
        knight.PlaySound(sound, 1.0f, (random.NextFloat() - random.NextFloat()) * 0.2f + 0.4f);
    }
}
