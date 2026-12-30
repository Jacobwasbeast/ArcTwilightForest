using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Screen;
using ArcTwilightForest.Uncrafting;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Packs;
using ConsolesForever.Platform;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Screens;

internal sealed class UncraftingScreen : HandledScreen<UncraftingMenu>
{
    private const int ButtonCount = (int)UncraftingChoice.Count * 2;
    private const int HotbarStart = UncraftingMenu.InventoryStart + 27;
    private const int NoSlot = -1;
    private const float PanelX0 = 425.0f;
    private const float PanelX1 = 854.0f;
    private const float PanelY0 = 139.0f;
    private const float PanelY1 = 581.0f;
    private const float SlideRoom = 50.0f;
    private const float ListX = 451.0f;
    private const float ListRight = ListX + 9.0f * StageSlot;
    private const float ListY = 371.0f;
    private const float HotbarY = 510.0f;
    private const float TitleY = 157.0f;
    private const float InventoryLabelY = 341.0f;
    private const float BodyY = 193.0f;
    private const float BodyBottom = BodyY + 3.0f * StageSlot;
    private const float GridX = StageCentreX - 1.5f * StageSlot;
    private const float GridRight = GridX + 3.0f * StageSlot;
    private const float MiddleY = BodyY + StageSlot;
    private const float ResultX = ListRight - StageSlot;
    private const float ButtonHeight = 38.0f;
    private const float ArrowInset = 16.0f;
    private const float ArrowHalf = 13.0f;
    private const float ArtScale = 3.0f;
    private const float ArtWidth = 14.0f;
    private const float ArtHeight = 9.0f;
    private const float ArtU = 176.0f;
    private const float SheetSize = 256.0f;
    private const float EdgeInset = 0.05f;
    private const float IdleAlpha = 0.35f;
    private const float GlyphHeight = 8.0f;
    private const float CostScale = 3.0f;
    private const uint White = 0xFFFFFFFF;
    private const uint Affordable = 0xFF80FF20;
    private const uint TooMuch = 0xFFFF6060;
    private const string Sheet = "twilightforest:textures/gui/guigoblintinkering.png";

    private static readonly string[] s_hints =
    {
        "cycle_next_uncraft", "cycle_back_uncraft", "cycle_next_ingredient", "cycle_back_ingredient",
        "cycle_next_recipe", "cycle_back_recipe"
    };

    private static readonly float[] s_buttonX = { ListX + StageSlot, ListX, GridRight };

    internal UncraftingScreen(UncraftingMenu handler, Inventory inventory, string title) : base(handler, inventory,
        title)
    {
        Initialize(false, PlayerId, handler, true, UncraftingMenu.InventoryStart, UncraftingSections.Hotbar,
            UncraftingSections.End, false);
    }

    private bool OnTouch => C4JInput.Instance.UsesTouch(PlayerId);
    private MultiplayerLocalPlayer Player => Minecraft.GetInstance().LocalPlayers[PlayerId];

    public override int GetSectionStartOffset(SceneSection section) => section switch
    {
        UncraftingSections.Hotbar => HotbarStart,
        UncraftingSections.Inventory => UncraftingMenu.InventoryStart,
        UncraftingSections.Grid => UncraftingMenu.GridStart,
        UncraftingSections.Result => UncraftingMenu.ResultSlot,
        _ => UncraftingMenu.InputSlot
    };

    public override void Layout()
    {
        ArrangeInventory(PanelX0, PanelY0, PanelX1, PanelY1, ListY, HotbarY, SlideRoom);
        StageSlots(UncraftingSections.Input, ListX, MiddleY, 1, 1, StageSlot);
        StageSlots(UncraftingSections.Grid, GridX, BodyY, 3, 3, StageSlot);
        StageSlots(UncraftingSections.Result, ResultX, MiddleY, 1, 1, StageSlot);
        for (int button = 0; button < ButtonCount; ++button)
        {
            float x = s_buttonX[button / 2];
            float right = button / 2 == (int)UncraftingChoice.Ingredients ? x + StageSlot : GetGapEnd(x);
            float y = button % 2 == 0 ? BodyY : BodyBottom - ButtonHeight;
            StageButton(UncraftingSections.FirstButton + button, x, y, right, y + ButtonHeight);
        }

        StageInventory(UncraftingSections.Inventory, UncraftingSections.Hotbar, ListX, ListY, HotbarY);
    }

    public override void DrawScene(MenuPainter painter)
    {
        DrawInventoryPanel(painter);
        StageLabel(painter, title, ListX, TitleY, ListRight, false);
        DrawSection(painter, UncraftingSections.Input);
        DrawSection(painter, UncraftingSections.Grid);
        for (int slot = 0; slot < UncraftingParts.Slots; ++slot)
            DrawGhost(painter, UncraftingSections.Grid, slot, handler.GetGhost(slot), handler.IsLost(slot));
        DrawSection(painter, UncraftingSections.Result);
        DrawArrow(painter, ListX + StageSlot, handler.UncraftingCost);
        DrawArrow(painter, GridRight, handler.RecraftingCost);
        for (int button = 0; button < ButtonCount; ++button)
            DrawButton(painter, button);
        StageInventoryLabel(painter, ListX, InventoryLabelY, ListRight);
        DrawSection(painter, UncraftingSections.Inventory);
        DrawSection(painter, UncraftingSections.Hotbar);
    }

    public override ItemInstance GhostAt(Slot slot)
    {
        int index = slot.Index - UncraftingMenu.GridStart;
        return index >= 0 && index < UncraftingParts.Slots ? handler.GetGhost(index) : base.GhostAt(slot);
    }

    public override void HandleOtherClicked(int pad, SceneSection section, int buttonNum, bool quickKey)
    {
        int button = section - UncraftingSections.FirstButton;
        if (buttonNum == 0 && !quickKey && button >= 0 && button < ButtonCount)
            Press(button);
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        int button = section - UncraftingSections.FirstButton;
        if (button < 0 || button >= ButtonCount)
            return null;
        string text = L10N.GetString("container.twilightforest.uncrafting_table." + s_hints[button]);
        return new List<HtmlString> { new(text, MinecraftColour.HTMLColorWhite, false, false, 0) };
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        if (section >= UncraftingSections.FirstButton && section < UncraftingSections.End)
            buttonA = ToolTipItem.Select;
        return 0;
    }

    public override uint GetSectionAndSlotInDirection(SceneSection section, TapState direction, ref int slotX,
        ref int slotY)
    {
        if (FindSection(section) is not { } from)
            return base.GetSectionAndSlotInDirection(section, direction, ref slotX, ref slotY);
        var start = new MenuCell(from, CurrentSlotY * from.Columns + CurrentSlotX);
        SectionLayout target = null;
        int targetIndex = 0;
        float best = float.MaxValue;
        foreach (SectionLayout layout in Sections)
        {
            if (layout.Section < UncraftingSections.Hotbar || layout.Section >= UncraftingSections.End ||
                layout.Section == section)
                continue;
            int count = layout.SlotList ? layout.Columns * layout.Rows : 1;
            for (int index = 0; index < count; ++index)
            {
                if (!start.Reaches(new MenuCell(layout, index), direction, out float cost) || cost >= best)
                    continue;
                target = layout;
                targetIndex = index;
                best = cost;
            }
        }

        if (target == null && (from.SlotList || direction is TapState.Up or TapState.Down))
            return base.GetSectionAndSlotInDirection(section, direction, ref slotX, ref slotY);
        slotX = target is { SlotList: true } ? targetIndex % target.Columns : 0;
        slotY = target is { SlotList: true } ? targetIndex / target.Columns : 0;
        return (uint)(target?.Section ?? section);
    }

    public override void SetSectionFocus(SceneSection section, int pad)
    {
        base.SetSectionFocus(section, pad);
        if (IsSectionSlotList(section))
            return;
        HighlightSection = SceneSection.None;
        HighlightSlot = NoSlot;
    }

    public override bool InterceptPointer(float x, float y, bool moved, uint clicks, int wheel)
    {
        if (wheel != 0 && FindChoice(x, y) is { } choice)
        {
            Press((int)choice * 2 + (wheel > 0 ? 0 : 1));
            return true;
        }

        if (!OnTouch || (clicks & (uint)PcMenuClick.Primary) == 0 || !playerInventory.Carried.IsEmpty())
            return false;
        int part = FindGridSlot(x, y);
        if (part == NoSlot || !handler.CanTakePart(Player, part) || handler.GetGhost(part).IsEmpty())
            return false;
        SlotClicked(UncraftingMenu.GridStart + part, 0, ClickType.Pickup);
        return true;
    }

    private static float GetGapEnd(float x) => x < GridX ? GridX : ResultX;

    private void Press(int button)
    {
        if (!handler.HasChoices((UncraftingChoice)(button / 2)))
            return;
        handler.ClickMenuButton(Player, button);
        Minecraft.GetInstance().GameModes[PlayerId].HandleInventoryButtonClick(handler.ContainerId, button);
    }

    private UncraftingChoice? FindChoice(float x, float y)
    {
        for (int button = 0; button < ButtonCount; ++button)
            if (FindSection(UncraftingSections.FirstButton + button) is { } area && x >= area.X && y >= area.Y &&
                x < area.X + area.Width && y < area.Y + area.Height)
                return (UncraftingChoice)(button / 2);
        return null;
    }

    private int FindGridSlot(float x, float y)
    {
        if (FindSection(UncraftingSections.Grid) is not { } grid || x < grid.X || y < grid.Y)
            return NoSlot;
        int column = (int)((x - grid.X) / grid.Pitch);
        int row = (int)((y - grid.Y) / grid.Pitch);
        return column < grid.Columns && row < grid.Rows ? row * grid.Columns + column : NoSlot;
    }

    private void DrawArrow(MenuPainter painter, float x, int cost)
    {
        float middle = (BodyY + BodyBottom) * 0.5f;
        MenuLegacyArt.CraftArrow(painter, StageX(x + ArrowInset), StageY(middle - ArrowHalf),
            StageX(GetGapEnd(x) - ArrowInset), StageY(middle + ArrowHalf), 0.0f, 1.0f);
        if (cost <= 0)
            return;
        string text = cost.ToString(CultureInfo.InvariantCulture);
        float scale = CostScale * StageScale;
        painter.Scaled(text, StageX((x + GetGapEnd(x)) * 0.5f) - painter.Width(text) * scale * 0.5f,
            StageY(middle) - GlyphHeight * scale * 0.5f, scale,
            UncraftingMenu.CanPay(Player, cost) ? Affordable : TooMuch, true);
    }

    private void DrawButton(MenuPainter painter, int button)
    {
        SceneSection section = UncraftingSections.FirstButton + button;
        SectionLayout area = FindSection(section);
        if (area == null)
            return;
        bool isEnabled = handler.HasChoices((UncraftingChoice)(button / 2));
        bool isHovered = isEnabled && CurrentSection == section && !OnTouch;
        float width = ArtWidth * ArtScale * StageScale;
        float height = ArtHeight * ArtScale * StageScale;
        float x = Snap(area.X + (area.Width - width) * 0.5f);
        float y = Snap(area.Y + (area.Height - height) * 0.5f);
        float u = ArtU + (isHovered ? ArtWidth : 0.0f);
        float v = button % 2 == 0 ? 0.0f : ArtHeight;
        int texture = Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed, Sheet);
        painter.Image(texture, x, y, x + width, y + height, (u + EdgeInset) / SheetSize, (v + EdgeInset) / SheetSize,
            (u + ArtWidth - EdgeInset) / SheetSize, (v + ArtHeight - EdgeInset) / SheetSize,
            MenuPainter.WithAlpha(White, isEnabled ? 1.0f : IdleAlpha));
    }
}
