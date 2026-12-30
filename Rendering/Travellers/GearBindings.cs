using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.KeyBindings;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcTwilightForest.Rendering.Threads;
using ArcTwilightForest.Travellers;
using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Entities;
using ConsolesForever.Platform;

namespace ArcTwilightForest.Rendering.Travellers;

internal static class GearBindings
{
    private const string Category = "key.twilightforest.categories.travellers_gear";
    private const string ArtFolder = "twilightforest_arc:textures/gui/";
    private const int ScancodeV = 25;
    private const int ScancodeZ = 29;
    private const int ScancodeX = 27;
    private const int NoButton = 0;
    private const int DPadRight = 6;
    private const int DPadUp = 7;
    private const int DPadDown = 8;

    private static KeyBinding s_swapHotbar;
    private static KeyBinding s_zoom;
    private static KeyBinding s_cycleMap;
    private static KeyBinding s_redThread;

    internal static void Register()
    {
        s_swapHotbar = Add("swap_hotbar", ScancodeV, DPadRight);
        AddTouch(s_swapHotbar, "swap_hotbar", player => Send(player, GearButton.SwapHotbar), HasPocket);
        s_zoom = Add("zoom", ScancodeZ, DPadUp);
        AddTouch(s_zoom, "zoom", GoggleZoom.Latch, GoggleZoom.IsPossible);
        s_cycleMap = Add("item_display_map_cycle", ScancodeX, DPadDown);
        AddTouch(s_cycleMap, "cycle_map", player => Send(player, GearButton.CycleMap), HasMaps);
        s_redThread = Add("red_thread_vision", KeyBinding.Unbound, NoButton);
        AddTouch(s_redThread, "red_thread_vision", ThreadSight.Toggle, ThreadSight.CanToggle);
        ClientTickEvents.EndClientTick.Register(Tick);
    }

    internal static void Send(LocalPlayer player, GearButton button) =>
        ClientPlayNetworking.Send(player.PacketListener, GearButtons.Channel,
            PacketByteBufs.Create().WriteByte((byte)button));

    private static KeyBinding Add(string name, int key, int button) =>
        KeyBindingHelper.RegisterKeyBinding(new KeyBinding("key.twilightforest." + name, key, button, Category));

    private static void AddTouch(KeyBinding binding, string name, Action<LocalPlayer> pressed,
        Predicate<LocalPlayer> isUsable) =>
        TouchButtonRegistry.Register(new TouchButton(new Identifier(ArtFolder + name + ".png"), pressed)
        {
            Id = TwilightRegistry.Id(name),
            TranslationKey = binding.GetTranslationKey(),
            IsShown = isUsable
        });

    private static void Tick(Minecraft game)
    {
        for (int pad = 0; pad < game.LocalPlayers.Length; ++pad)
        {
            LocalPlayer player = game.LocalPlayers[pad];
            bool isSwapping = WasPressed(s_swapHotbar, pad);
            bool isCycling = WasPressed(s_cycleMap, pad);
            bool isToggling = WasPressed(s_redThread, pad);
            if (player == null || player.UserIndex != pad)
                continue;
            bool canAct = CanAct(game, player);
            if (isSwapping && canAct && HasPocket(player))
                Send(player, GearButton.SwapHotbar);
            if (isCycling && canAct && HasMaps(player))
                Send(player, GearButton.CycleMap);
            if (isToggling && canAct && ThreadSight.CanToggle(player))
                ThreadSight.Toggle(player);
            GoggleZoom.Tick(player, canAct && s_zoom.IsPressed(pad));
        }
    }

    private static bool WasPressed(KeyBinding binding, int pad)
    {
        bool isPressed = false;
        while (binding.WasPressed(pad))
            isPressed = true;
        return isPressed;
    }

    private static bool CanAct(Minecraft game, LocalPlayer player) =>
        game.Screen == null && player.IsAlive() &&
        !ConsoleUIController.Instance.GetMenuDisplayed(player.UserIndex) &&
        (!player.Abilities.Flying || C4JInput.Instance.UsesKeyboard(player.UserIndex) ||
            C4JInput.Instance.UsesTouch(player.UserIndex));

    private static bool HasMaps(LocalPlayer player) => DisplayContents.Find(player) is { HasMaps: true };

    private static bool HasPocket(LocalPlayer player) => BeltPocket.IsOn(player.GetItemSlot(EquipmentSlot.Legs));
}
