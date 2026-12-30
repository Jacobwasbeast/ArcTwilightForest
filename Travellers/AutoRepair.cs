using System;
using Arc.Api.Attachments;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Travellers;

internal static class AutoRepair
{
    private const long RestTicks = 200;
    private const float Chance = 0.001f;
    private const double SunBoost = 3.0;
    private const double ForestBoost = 1.5;

    private static AttachmentType<long> s_restUntil;

    internal static void Register() =>
        s_restUntil = AttachmentRegistry.Create<long>(TwilightRegistry.Id("gear_repair_rest")).Register();

    internal static void Delay(LivingEntity wearer) =>
        wearer.Attachments().Set(s_restUntil, wearer.Level.GetGameTime() + RestTicks);

    internal static void Tick(Player player)
    {
        ItemInstance[] worn = player.GetArmorSlots().Items;
        foreach (ItemInstance stack in worn)
        {
            if (stack.AuxValue == 0 || stack.GetItem() is not TravellersItem ||
                !Upgrades.AutoRepair.IsWorking(player, stack))
                continue;
            if (player.Attachments().Get(s_restUntil) > player.Level.GetGameTime())
                return;
            if (player.Level.Random.NextFloat() < FindChance(player))
                stack.AuxValue -= 1;
        }
    }

    private static double FindChance(Player player)
    {
        Level level = player.Level;
        if (!level.CanSeeSky(new BlockPos(player)))
            return Chance;
        if (level.Dimension.GetDimensionType() == TwilightWorld.Forest)
            return Boost(ForestBoost);
        return level.IsDay() ? Boost(SunBoost) : Chance;
    }

    private static double Boost(double rolls) => 1.0 - Math.Pow(1.0 - Chance, rolls);
}
