using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Items;

namespace ArcTwilightForest.Woods;

internal sealed class WoodSet
{
    private const float LogStrength = 2.0f;
    private const float PlankResistance = 3.0f;
    private const float DoorStrength = 3.0f;
    private const float SwitchStrength = 0.5f;
    private const int PlankIgnition = 5;
    private const int PlankBurning = 20;
    private const int LogBurning = 5;

    private readonly WoodSpecies _species;

    internal WoodSet(WoodSpecies species) => _species = species;

    internal TimberBlock Log { get; private set; }
    internal TimberBlock StrippedLog { get; private set; }
    internal TimberBlock Wood { get; private set; }
    internal Block Planks { get; private set; }
    internal DoorBlock Door { get; private set; }
    internal TrapDoorBlock Trapdoor { get; private set; }

    internal void Register()
    {
        string name = _species.Name;
        Log = AddTimber(name + "_log", _species.Heart, _species.Bark);
        Wood = AddTimber(name + "_wood", _species.Bark, _species.Bark);
        StrippedLog = AddTimber("stripped_" + name + "_log", _species.Heart, _species.Heart);
        StrippableBlockRegistry.Register(Log, StrippedLog);
        StrippableBlockRegistry.Register(Wood, AddTimber("stripped_" + name + "_wood", _species.Heart,
            _species.Heart));
        ArcBlockSettings boards = MakeSettings(_species.Planks).Strength(LogStrength, PlankResistance);
        Planks = AddBoards(name + "_planks", new Block(Material.Wood), boards);
        BurnLikePlanks(BuildingBlocks.AddStairs(name + "_stairs", Planks, boards));
        SlabBlock slab = BuildingBlocks.AddSlab(name + "_slab", Material.Wood, _species.Planks, boards);
        BurnLikePlanks(slab);
        BurnLikePlanks(slab.Double);
        AddBoards(name + "_fence", new FenceBlock(name, Material.Wood, _species.Planks), boards);
        AddBoards(name + "_fence_gate", new FenceGateBlock(name, Material.Wood, _species.Planks), boards);
        ArcBlockSettings hung = MakeSettings(_species.Planks).Strength(DoorStrength).NonOpaque();
        var door = new DoorBlock(Material.Wood);
        Door = BuildingBlocks.Add(name + "_door", door, new DoorItem(door), hung);
        Trapdoor = BuildingBlocks.Add(name + "_trapdoor", new TrapDoorBlock(Material.Wood, _species.Planks), hung);
        ArcBlockSettings switches = MakeSettings(_species.Planks).Strength(SwitchStrength).NonOpaque();
        BuildingBlocks.Add(name + "_pressure_plate",
            new PressurePlateBlock(name, Material.Wood, PressurePlateBlockSensitivity.Everything), switches);
        BuildingBlocks.Add(name + "_button", new WoodButtonBlock(), switches);
    }

    private static TimberBlock AddTimber(string name, MaterialColor heart, MaterialColor bark)
    {
        TimberBlock block = BuildingBlocks.Add(name, new TimberBlock(heart, bark),
            MakeSettings(heart).Strength(LogStrength));
        FlammableBlockRegistry.GetDefaultInstance().Add(block, PlankIgnition, LogBurning);
        return block;
    }

    private static T AddBoards<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        BuildingBlocks.Add(name, block, settings);
        BurnLikePlanks(block);
        return block;
    }

    private static void BurnLikePlanks(Block block)
    {
        FlammableBlockRegistry.GetDefaultInstance().Add(block, PlankIgnition, PlankBurning);
    }

    private static ArcBlockSettings MakeSettings(MaterialColor color)
    {
        return ArcBlockSettings.Of(Material.Wood, color).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes);
    }
}
