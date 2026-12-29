using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcTwilightForest.Castle;

internal static class TwilightCastle
{
    private const float DoorStrength = 100.0f;
    private const float Unbreakable = -1.0f;
    private const float ShieldResistance = 6000000.0f;

    internal static ParticleType Annihilate { get; private set; }
    internal static Block YellowDoor { get; private set; }
    internal static Block VioletDoor { get; private set; }
    internal static Block PinkDoor { get; private set; }
    internal static Block BlueDoor { get; private set; }

    internal static void Register()
    {
        Annihilate = TwilightRegistry.AddParticle("annihilate");
        YellowDoor = AddDoor("yellow");
        VioletDoor = AddDoor("violet");
        PinkDoor = AddDoor("pink");
        BlueDoor = AddDoor("blue");
        BuildingBlocks.Add("stronghold_shield", new StrongholdShieldBlock(),
            ArcBlockSettings.Of(Material.Stone, MaterialColor.Stone).Strength(Unbreakable, ShieldResistance)
                .Sounds(SoundType.Metal));
    }

    private static Block AddDoor(string color)
    {
        return BuildingBlocks.Add(color + "_castle_door", new CastleDoorBlock(),
            ArcBlockSettings.Of(Material.Stone, MaterialColor.ColorLightBlue).Strength(DoorStrength)
                .Sounds(SoundType.NetherBricks).BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
    }
}
