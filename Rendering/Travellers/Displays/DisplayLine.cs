using Arc.Api.Client.Rendering;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Travellers.Displays;

internal abstract class DisplayLine
{
    internal const int Height = 9;
    private const int IconSize = 8;
    private const int IconRoom = 10;
    private const int White = 0xffffff;

    private readonly ResourceLocation _icons;
    private readonly int _columns;
    private readonly int _rows;
    private string _text = string.Empty;

    protected DisplayLine(string icons, int columns, int rows)
    {
        _icons = icons == null ? null : new ResourceLocation("twilightforest:textures/gui/" + icons + ".png");
        _columns = columns;
        _rows = rows;
    }

    protected abstract bool HasChanged(LocalPlayer player);

    protected abstract string Describe(LocalPlayer player);

    protected virtual bool HasIcon(LocalPlayer player) => false;

    protected virtual int GetIcon(LocalPlayer player) => 0;

    internal int Measure(HudDrawContext context, LocalPlayer player)
    {
        if (HasChanged(player))
            _text = Describe(player);
        return context.GetTextWidth(_text) + (HasIcon(player) ? IconRoom : 0);
    }

    internal void Draw(HudDrawContext context, LocalPlayer player, int middle, int top)
    {
        int left = middle - Measure(context, player) / 2;
        if (HasIcon(player))
        {
            int icon = GetIcon(player);
            context.DrawTexture(_icons, left, top, IconSize, IconSize, icon % _columns * IconSize,
                icon / _columns % _rows * IconSize, IconSize, IconSize, _columns * IconSize, _rows * IconSize);
            left += IconRoom;
        }

        context.DrawTextWithShadow(_text, left, top, White);
    }
}
