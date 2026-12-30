using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal sealed class PulledLayerIcons : ItemIcons
{
    private const int LayerCount = 2;
    private const float TicksPerPull = 20.0f;

    private static readonly float[] s_pulls = { 0.0f, 0.65f, 0.9f };

    private readonly string[] _layers;
    private readonly TextureAtlasSprite[,] _pulled = new TextureAtlasSprite[LayerCount, s_pulls.Length];
    private TextureAtlasSprite _upper;

    private PulledLayerIcons(string lower, string upper) : base(lower) => _layers = new[] { lower, upper };

    internal static void Register(Item item, string lowerTexture, string upperTexture) =>
        Register(item, new PulledLayerIcons(lowerTexture, upperTexture));

    public override bool HasMultipleSpriteLayers() => true;

    public override void RegisterIcons(IIconRegister iconRegister)
    {
        base.RegisterIcons(iconRegister);
        _upper = iconRegister.RegisterIcon(_layers[1]);
        for (int layer = 0; layer < LayerCount; ++layer)
        for (int stage = 0; stage < s_pulls.Length; ++stage)
            _pulled[layer, stage] = iconRegister.RegisterIcon(_layers[layer] + "_pulling_" + stage);
    }

    public override TextureAtlasSprite GetLayerIcon(int auxValue, int layer, ItemInstance itemInstance) =>
        layer == 0 ? Icon : _upper;

    public override TextureAtlasSprite GetInHandIcon(LivingEntity holder, ItemInstance itemInstance, int frame)
    {
        if (!holder.IsUsingItem() || holder.UseItem != itemInstance)
            return GetLayerIcon(itemInstance.AuxValue, frame, itemInstance);
        float pull = holder.GetTicksUsingItem() / TicksPerPull;
        int stage = s_pulls.Length - 1;
        while (stage > 0 && pull < s_pulls[stage])
            --stage;
        return _pulled[frame, stage];
    }
}
