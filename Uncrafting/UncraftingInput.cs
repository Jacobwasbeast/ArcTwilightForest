using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Uncrafting;

internal sealed class UncraftingInput : SimpleContainer
{
    private readonly UncraftingMenu _menu;

    internal UncraftingInput(UncraftingMenu menu) : base("", 1) => _menu = menu;

    public override void SetChanged()
    {
        base.SetChanged();
        _menu.ReadInput();
    }
}
