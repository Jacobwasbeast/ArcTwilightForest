using Arc.Api.BlockEntities;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Beanstalk;

internal static class TwilightBeanstalk
{
    private const float Unbreakable = -1.0f;
    private const float BeanCompost = 0.85f;
    private const float Resistance = 6000000.0f;

    internal static Block Sprout { get; private set; }
    internal static BlockEntityType<BeanstalkSproutEntity> SproutType { get; private set; }
    internal static Item Beans { get; private set; }

    internal static void Register()
    {
        Sprout = TwilightRegistry.AddBlock("beanstalk_grower", new BeanstalkSproutBlock(),
            ArcBlockSettings.Of(Material.Plant).Strength(Unbreakable, Resistance).NonOpaque());
        SproutType = TwilightRegistry.AddType("beanstalk_grower", () => new BeanstalkSproutEntity(), Sprout);
        Beans = TwilightRegistry.AddItem("magic_beans", new MagicBeansItem(), TwilightShelves.Items);
        CompostingChanceRegistry.Instance.Add(Beans, BeanCompost);
    }
}
