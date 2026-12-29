using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Particles;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcTwilightForest;

internal static class TwilightRegistry
{
    internal static Identifier Id(string name) => new(TwilightForestMod.Id, name);

    internal static Block FindBlock(string name) => Registry.Blocks.Get(Id(name));

    internal static Item FindItem(string name) => Registry.Items.Get(Id(name));

    internal static T AddBlock<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        return Registry.Register(Registry.Blocks, TwilightForestMod.Id + ":" + name, settings.Apply(block));
    }

    internal static SoundEvent AddSound(string name)
    {
        string id = TwilightForestMod.Id + ":" + name;
        return Registry.Register(Registry.SoundEvents, id, new SoundEvent(id));
    }

    internal static ParticleType AddParticle(string name)
    {
        return Registry.Register(Registry.ParticleTypes, TwilightForestMod.Id + ":" + name,
            ArcParticleTypes.Simple());
    }

    internal static BlockEntityType<T> AddType<T>(string name, BlockEntityType<T>.Factory create,
        params Block[] blocks) where T : BlockEntity
    {
        return Registry.Register(Registry.BlockEntityTypes, TwilightForestMod.Id + ":" + name,
            ArcBlockEntityTypeBuilder.Create(create, blocks).Build());
    }

    internal static Item AddItem(string name, Item item, TwilightShelf shelf)
    {
        shelf.Add(item);
        return Registry.Register(Registry.Items, TwilightForestMod.Id + ":" + name, item);
    }
}
