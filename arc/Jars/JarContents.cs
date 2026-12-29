using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Jars;

internal static class JarContents
{
    private const string LidTag = "lid";
    private const string ItemTag = "item";

    internal static ItemInstance MakeJar(JarBlock jar, Item lid) => MakeJar(jar, lid, ItemInstance.Empty);

    internal static ItemInstance MakeJar(JarBlock jar, Item lid, ItemInstance stored)
    {
        var made = new ItemInstance(jar);
        var tag = new CompoundTag();
        if (lid != jar.DefaultLid)
            WriteLid(tag, lid);
        if (!stored.IsEmpty())
            WriteStored(tag, stored);
        if (!tag.IsEmpty())
            made.AddTagElement(BlockItem.BlockEntityTag, tag);
        return made;
    }

    internal static Item GetLid(ItemInstance jar)
    {
        return ReadLid(TagOf(jar)) ?? ((JarBlock)((BlockItem)jar.GetItem()).Block).DefaultLid;
    }

    internal static ItemInstance GetStored(ItemInstance jar) => ReadStored(TagOf(jar));

    internal static Item ReadLid(CompoundTag tag)
    {
        return tag != null && tag.Contains(LidTag) ? Item.ByRegistryName(tag.GetString(LidTag)) : null;
    }

    internal static void WriteLid(CompoundTag tag, Item lid)
    {
        tag.PutString(LidTag, Item.ItemRegistry.GetKey(lid).ToString());
    }

    internal static ItemInstance ReadStored(CompoundTag tag)
    {
        return tag != null && tag.Contains(ItemTag)
            ? new ItemInstance(tag.GetCompound(ItemTag))
            : ItemInstance.Empty;
    }

    internal static void WriteStored(CompoundTag tag, ItemInstance stored)
    {
        tag.Put(ItemTag, stored.Save(new CompoundTag()));
    }

    private static CompoundTag TagOf(ItemInstance jar) => (CompoundTag)jar.GetTagElement(BlockItem.BlockEntityTag);
}
