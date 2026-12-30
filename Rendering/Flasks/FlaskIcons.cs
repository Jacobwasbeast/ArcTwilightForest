using ArcTwilightForest.Flasks;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Flasks;

internal sealed class FlaskIcons : ItemIcons
{
    private const string Blank = TwilightForestMod.Id + ":block/blank";

    private readonly string _name;
    private readonly string[] _bodyNames;
    private readonly TextureAtlasSprite[] _levels = new TextureAtlasSprite[FlaskContents.MostDoses + 1];
    private readonly TextureAtlasSprite[] _bodies;

    private FlaskIcons(string name, string[] bodyNames) : base(name)
    {
        _name = name;
        _bodyNames = bodyNames;
        _bodies = new TextureAtlasSprite[bodyNames.Length];
    }

    internal static void Register(Item item, string name, params string[] bodies) =>
        Register(item, new FlaskIcons(TwilightForestMod.Id + ":item/" + name, bodies));

    public override bool HasMultipleSpriteLayers() => true;

    public override void RegisterIcons(IIconRegister iconRegister)
    {
        base.RegisterIcons(iconRegister);
        _levels[0] = iconRegister.RegisterIcon(Blank);
        for (int dose = 1; dose < _levels.Length; ++dose)
            _levels[dose] = iconRegister.RegisterIcon(_name + "_" + dose);
        for (int i = 0; i < _bodies.Length; ++i)
            _bodies[i] = iconRegister.RegisterIcon(_name + _bodyNames[i]);
    }

    public override TextureAtlasSprite GetLayerIcon(int auxValue, int layer, ItemInstance itemInstance)
    {
        int doses = itemInstance == null ? 0 : FlaskContents.GetDoses(itemInstance);
        if (layer == 0)
            return _levels[doses];
        int breakage = itemInstance == null ? 0 : FlaskContents.GetBreakage(itemInstance);
        if (breakage > 0)
            return _bodies[breakage + 1];
        return _bodies[doses > 0 && _bodies.Length > 1 ? 1 : 0];
    }
}
