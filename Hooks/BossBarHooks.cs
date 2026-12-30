using Arc;
using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Entities.Mobs.Bosses;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(HudPainter))]
public static class BossBarHooks
{
    private const int RowHeight = 10;
    private const int FilledRow = 5;
    private const int FirstNotchRow = 80;
    private const int NotchRows = 40;

    private static uint s_tint;
    private static bool s_isTinted;

    [WrapCall("DrawBossBars", "HudPainter::Blit", ExpectedMatches = 4)]
    public static bool TintBar(HudPainter painter, ref MenuPainter target, ref MenuTexture texture, ref float x,
        ref float y, ref int u, ref int v, ref int width, ref int height, ref uint tint)
    {
        if (v is >= FirstNotchRow and < FirstNotchRow + NotchRows)
        {
            if (s_isTinted)
                tint = Blend(tint);
            return true;
        }

        s_isTinted = BossTints.TryGet(v / RowHeight, out s_tint);
        if (!s_isTinted)
            return true;
        v = (int)BossBarColor.White * RowHeight + v % RowHeight / FilledRow * FilledRow;
        tint = Blend(tint);
        return true;
    }

    private static uint Blend(uint tint) => tint & 0xFF000000 | s_tint;
}
