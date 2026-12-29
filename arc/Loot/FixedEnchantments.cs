using System.Collections.Generic;
using Arc.Api.Loot;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Materials;
using ConsolesForever.Loot;
using ConsolesForever.Loot.Functions;
using ConsolesForever.Loot.Conditions;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Loot;

internal sealed class FixedEnchantments : LootItemFunction
{
    private readonly List<EnchantmentInstance> _enchantments;

    private FixedEnchantments(List<ILootItemCondition> conditions, List<EnchantmentInstance> enchantments)
        : base(conditions) => _enchantments = enchantments;

    internal static void Register() =>
        LootFunctionRegistry.Register(TwilightRegistry.Id("set_enchantments"), Read);

    public override ItemInstance Apply(ItemInstance item, Random random, LootTableContext context)
    {
        bool isBook = item.GetItem() == Items.Book || item.GetItem() == Items.EnchantedBook;
        ItemInstance result = item.GetItem() == Items.Book ? new ItemInstance(Items.EnchantedBook) : item;
        foreach (EnchantmentInstance enchantment in _enchantments)
        {
            if (isBook)
                EnchantedBookItem.AddEnchantment(result, enchantment);
            else
                result.Enchant(enchantment.Enchantment, enchantment.Level);
        }

        return result;
    }

    private static FixedEnchantments Read(LootFunctionData data)
    {
        var enchantments = new List<EnchantmentInstance>();
        JsonValue levels = JavaData.JsonMember(data.Fields, "enchantments");
        foreach (string name in levels.Members.Keys)
        {
            Enchantment enchantment = Enchantment.ByName(name);
            if (enchantment != null)
                enchantments.Add(new EnchantmentInstance(enchantment, (int)JavaData.JsonNumber(levels, name, 1.0)));
        }

        return new FixedEnchantments(data.Conditions, enchantments);
    }
}
