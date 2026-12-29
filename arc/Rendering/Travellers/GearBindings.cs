using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.KeyBindings;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using Arc.Api.Util;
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
    private const int DPadRight = 6;

    private static KeyBinding s_swapHotbar;

    internal static void Register()
    {
        s_swapHotbar = Add("swap_hotbar", ScancodeV, DPadRight, HasPocket);
        ClientTickEvents.EndClientTick.Register(Tick);
    }

    private static KeyBinding Add(string name, int key, int button, Predicate<LocalPlayer> isUsable)
    {
        KeyBinding binding = KeyBindingHelper.RegisterKeyBinding(
            new KeyBinding("key.twilightforest." + name, key, button, Category));
        TouchButtonRegistry.Register(new TouchButton(new Identifier(ArtFolder + name + ".png"), binding)
        {
            IsShown = isUsable
        });
        return binding;
    }

    private static void Tick(Minecraft game)
    {
        for (int pad = 0; pad < game.LocalPlayers.Length; ++pad)
        {
            LocalPlayer player = game.LocalPlayers[pad];
            if (IsPressed(s_swapHotbar, pad) && CanAct(game, player) && HasPocket(player))
                Send(player, GearButton.SwapHotbar);
        }
    }

    private static bool IsPressed(KeyBinding binding, int pad)
    {
        bool isPressed = false;
        while (binding.WasPressed(pad))
            isPressed = true;
        return isPressed;
    }

    private static bool CanAct(Minecraft game, LocalPlayer player) =>
        player != null && game.Screen == null && player.IsAlive() &&
        !ConsoleUIController.Instance.GetMenuDisplayed(player.UserIndex) &&
        (!player.Abilities.Flying || C4JInput.Instance.UsesKeyboard(player.UserIndex) ||
            C4JInput.Instance.UsesTouch(player.UserIndex));

    private static bool HasPocket(LocalPlayer player) => BeltPocket.IsOn(player.GetItemSlot(EquipmentSlot.Legs));

    private static void Send(LocalPlayer player, GearButton button) =>
        ClientPlayNetworking.Send(player.PacketListener, GearButtons.Channel,
            PacketByteBufs.Create().WriteByte((byte)button));
}
