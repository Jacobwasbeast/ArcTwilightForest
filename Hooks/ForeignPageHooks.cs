using Arc;
using ArcTwilightForest.Progression;
using ConsolesForever.Client.Gui.Scenes.Menus;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(WritableBookMenuScene))]
public static class ForeignPageHooks
{
    [Inject("LoadPages", At.Return)]
    public static void TranslatePages(WritableBookMenuScene self, ref CallbackInfo ci)
    {
        if (!ForeignBook.IsMarked(self.Book.Tag))
            return;
        for (int page = 0; page < self.Pages.Count; ++page)
            self.Pages[page] = L10N.GetString(self.Pages[page]);
    }
}
