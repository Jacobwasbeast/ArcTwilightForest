using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal sealed class LayeredItemIcons : ItemIcons
{
    private readonly string _upperName;
    private TextureAtlasSprite _upper;

    private LayeredItemIcons(string lowerName, string upperName) : base(lowerName) => _upperName = upperName;

    internal static void Register(Item item, string lowerTexture, string upperTexture)
    {
        Register(item, new LayeredItemIcons(TwilightForestMod.Id + ":" + lowerTexture,
            TwilightForestMod.Id + ":" + upperTexture));
    }

    public override bool HasMultipleSpriteLayers() => true;

    public override void RegisterIcons(IIconRegister iconRegister)
    {
        base.RegisterIcons(iconRegister);
        _upper = iconRegister.RegisterIcon(_upperName);
    }

    public override TextureAtlasSprite GetLayerIcon(int auxValue, int layer, ItemInstance itemInstance)
    {
        return layer == 0 ? Icon : _upper;
    }
}
