using ConsolesForever.Blocks;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Sounds;

internal static class TwilightSounds
{
    internal const float Range = 16.0f;

    internal static SoundEvent BugSquish { get; private set; }
    internal static SoundEvent MoonwormSquish { get; private set; }
    internal static SoundEvent IceBombFired { get; private set; }
    internal static SoundEvent ChainFired { get; private set; }
    internal static SoundEvent ChainHit { get; private set; }
    internal static SoundEvent ChainCollide { get; private set; }
    internal static SoundEvent CicadaSong { get; private set; }
    internal static SoundEvent JarInsert { get; private set; }
    internal static SoundEvent JarRemove { get; private set; }
    internal static SoundEvent JarLidSwap { get; private set; }
    internal static SoundEvent JarWiggle { get; private set; }
    internal static SoundEvent TimeCore { get; private set; }
    internal static SoundEvent MagnetGrab { get; private set; }
    internal static SoundEvent FenceCap { get; private set; }
    internal static SoundEvent VanishLocked { get; private set; }
    internal static SoundEvent VanishUnlock { get; private set; }
    internal static SoundEvent Vanish { get; private set; }
    internal static SoundEvent Reappear { get; private set; }
    internal static SoundEvent ReappearPoof { get; private set; }
    internal static SoundEvent BuilderOn { get; private set; }
    internal static SoundEvent BuilderOff { get; private set; }
    internal static SoundEvent BuilderCreate { get; private set; }
    internal static SoundEvent BuilderReplace { get; private set; }
    internal static SoundEvent ReactorAmbient { get; private set; }
    internal static SoundEvent JetActive { get; private set; }
    internal static SoundEvent JetPop { get; private set; }
    internal static SoundEvent JetStart { get; private set; }
    internal static SoundEvent SmokerStart { get; private set; }
    internal static SoundEvent DoorActivate { get; private set; }
    internal static SoundEvent DoorReappear { get; private set; }
    internal static SoundEvent DoorVanish { get; private set; }
    internal static SoundEvent BeanstalkGrow { get; private set; }
    internal static SoundEvent PortalWhoosh { get; private set; }
    internal static SoundEvent CharmKeep { get; private set; }
    internal static SoundEvent CharmLife { get; private set; }
    internal static SoundEvent CasketOpen { get; private set; }
    internal static SoundEvent CasketClose { get; private set; }
    internal static SoundEvent CasketRepair { get; private set; }
    internal static SoundEvent SkullChestOpen { get; private set; }
    internal static SoundEvent SkullChestClose { get; private set; }
    internal static SoundEvent GlassSwordBreak { get; private set; }
    internal static SoundEvent KnightmetalEquip { get; private set; }
    internal static SoundType Jar { get; private set; }

    internal static void Register()
    {
        BugSquish = Add("block.twilightforest.bug.squish");
        MoonwormSquish = Add("item.twilightforest.moonworm.squish");
        IceBombFired = Add("item.twilightforest.ice_bomb.fired");
        ChainFired = Add("item.twilightforest.block_and_chain.fire");
        ChainHit = Add("item.twilightforest.block_and_chain.hit");
        ChainCollide = Add("item.twilightforest.block_and_chain.collide");
        CicadaSong = Add("block.twilightforest.cicada");
        JarInsert = Add("block.twilightforest.jar.insert");
        JarRemove = Add("block.twilightforest.jar.remove");
        JarLidSwap = Add("block.twilightforest.jar.lid_swap");
        JarWiggle = Add("block.twilightforest.jar.wiggle");
        TimeCore = Add("block.twilightforest.core.time");
        MagnetGrab = Add("item.twilightforest.magnet.grab");
        CharmKeep = Add("item.twilightforest.charm.keep");
        CharmLife = Add("item.twilightforest.charm.life");
        CasketOpen = Add("block.twilightforest.casket.open");
        CasketClose = Add("block.twilightforest.casket.close");
        CasketRepair = Add("block.twilightforest.casket.repair");
        SkullChestOpen = Add("block.twilightforest.skull_chest.open");
        SkullChestClose = Add("block.twilightforest.skull_chest.close");
        GlassSwordBreak = Add("item.twilightforest.glass_sword.break");
        KnightmetalEquip = Add("item.twilightforest.knightmetal_armor.equip");
        FenceCap = Add("block.twilightforest.wrought_iron_fence.extend");
        VanishLocked = Add("block.twilightforest.vanish.locked");
        VanishUnlock = Add("block.twilightforest.vanish.unlock");
        Vanish = Add("block.twilightforest.vanish.vanish");
        Reappear = Add("block.twilightforest.reappearing_block.reappear");
        ReappearPoof = Add("block.twilightforest.reappearing_block.vanish");
        BuilderOn = Add("block.twilightforest.builder.on");
        BuilderOff = Add("block.twilightforest.builder.off");
        BuilderCreate = Add("block.twilightforest.builder.create");
        BuilderReplace = Add("block.twilightforest.builder.replace");
        ReactorAmbient = Add("block.twilightforest.reactor.ambient");
        JetActive = Add("block.twilightforest.jet.active");
        JetPop = Add("block.twilightforest.jet.pop");
        JetStart = Add("block.twilightforest.jet.start");
        SmokerStart = Add("block.twilightforest.smoker.start");
        DoorActivate = Add("block.twilightforest.door.activate");
        DoorReappear = Add("block.twilightforest.door.reappear");
        DoorVanish = Add("block.twilightforest.door.vanish");
        BeanstalkGrow = Add("block.twilightforest.beanstalk.grow");
        PortalWhoosh = Add("block.twilightforest.portal.whoosh");
        Jar = new SoundType(1.0f, 1.0f, Add("block.twilightforest.jar.break"), Add("block.twilightforest.jar.step"),
            Add("block.twilightforest.jar.place"), Add("block.twilightforest.jar.hit"),
            Add("block.twilightforest.jar.fall"));
    }

    private static SoundEvent Add(string name) => TwilightRegistry.AddSound(name);
}
