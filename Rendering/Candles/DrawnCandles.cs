using ArcTwilightForest.Candles;
using ArcTwilightForest.Rendering.Drawing;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcTwilightForest.Rendering.Candles;

internal static class DrawnCandles
{
    private const int LooksPerColour = CandleLayout.Most * 2;

    private static readonly DrawnModel[] s_models = MakeModels();

    internal static void Draw(CandleColour colour, int count, bool isLit, float x, float y, float z)
    {
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        s_models[colour.Index * LooksPerColour + (count - 1) * 2 + (isLit ? 1 : 0)].Draw();
        GlStateManager.PopMatrix();
    }

    private static DrawnModel[] MakeModels()
    {
        var models = new DrawnModel[CandleColour.All.Length * LooksPerColour];
        for (int i = 0; i < models.Length; ++i)
            models[i] = new DrawnModel(CandleColour.All[i / LooksPerColour].Candle.DefaultBlockState
                .SetValue(CandleStackBlock.Candles, i % LooksPerColour / 2 + 1).SetValue(CandleBlock.Lit, i % 2 == 1));
        return models;
    }
}
