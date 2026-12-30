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
    internal static SoundEvent TwilightCast { get; private set; }
    internal static SoundEvent TwilightHit { get; private set; }
    internal static SoundEvent LifeDrain { get; private set; }
    internal static SoundEvent ZombieCast { get; private set; }
    internal static SoundEvent ShieldRaise { get; private set; }
    internal static SoundEvent ShieldBreak { get; private set; }
    internal static SoundEvent ShieldBlock { get; private set; }
    internal static SoundEvent ShieldExpire { get; private set; }
    internal static SoundEvent WoodShieldShatters { get; private set; }
    internal static SoundEvent MetalShieldShatters { get; private set; }
    internal static SoundEvent LoyalZombieAmbient { get; private set; }
    internal static SoundEvent LoyalZombieHurt { get; private set; }
    internal static SoundEvent LoyalZombieDeath { get; private set; }
    internal static SoundEvent LoyalZombieStep { get; private set; }
    internal static SoundEvent AcidRain { get; private set; }
    internal static SoundEvent CandelabraDims { get; private set; }
    internal static SoundEvent CandelabraSparks { get; private set; }
    internal static SoundEvent OminousWhoosh { get; private set; }
    internal static SoundEvent CicadaSong { get; private set; }
    internal static SoundEvent DoubleJump { get; private set; }
    internal static SoundEvent SideStep { get; private set; }
    internal static SoundEvent SideStepReady { get; private set; }
    internal static SoundEvent SwapHotbar { get; private set; }
    internal static SoundEvent CycleMaps { get; private set; }
    internal static SoundEvent CycleMapsEmpty { get; private set; }
    internal static SoundEvent ZoomIn { get; private set; }
    internal static SoundEvent ZoomOut { get; private set; }
    internal static SoundEvent PerfectDodge { get; private set; }
    internal static SoundEvent RackFill { get; private set; }
    internal static SoundEvent RackEmpty { get; private set; }
    internal static SoundEvent JarInsert { get; private set; }
    internal static SoundEvent JarRemove { get; private set; }
    internal static SoundEvent JarLidSwap { get; private set; }
    internal static SoundEvent JarWiggle { get; private set; }
    internal static SoundEvent TimeCore { get; private set; }
    internal static SoundEvent TransformationCore { get; private set; }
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
    internal static SoundEvent BookshelfConvert { get; private set; }
    internal static SoundEvent GhastTrapAmbient { get; private set; }
    internal static SoundEvent GhastTrapOn { get; private set; }
    internal static SoundEvent GhastTrapSpindown { get; private set; }
    internal static SoundEvent GhastTrapWarmup { get; private set; }
    internal static SoundEvent JetStart { get; private set; }
    internal static SoundEvent SmokerStart { get; private set; }
    internal static SoundEvent DoorActivate { get; private set; }
    internal static SoundEvent DoorReappear { get; private set; }
    internal static SoundEvent DoorVanish { get; private set; }
    internal static SoundEvent BlockAnnihilated { get; private set; }
    internal static SoundEvent SliderMove { get; private set; }
    internal static SoundEvent BeanstalkGrow { get; private set; }
    internal static SoundEvent FanWhoosh { get; private set; }
    internal static SoundEvent LampBurn { get; private set; }
    internal static SoundEvent PowderUse { get; private set; }
    internal static SoundEvent FlaskFill { get; private set; }
    internal static SoundEvent FlaskCrack { get; private set; }
    internal static SoundEvent FlaskBreak { get; private set; }
    internal static SoundEvent OreMeterCrackle { get; private set; }
    internal static SoundEvent OreMeterTarget { get; private set; }
    internal static SoundEvent OreMeterClear { get; private set; }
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
        AcidRain = Add("environment.twilightforest.acid_rain");
        CandelabraDims = TwilightRegistry.AddSound("block.twilightforest.candelabra.light");
        CandelabraSparks = TwilightRegistry.AddSound("block.twilightforest.candelabra.ominous");
        OminousWhoosh = TwilightRegistry.AddSound("block.twilightforest.ominous_fire.light");
        CicadaSong = Add("block.twilightforest.cicada");
        JarInsert = Add("block.twilightforest.jar.insert");
        JarRemove = Add("block.twilightforest.jar.remove");
        JarLidSwap = Add("block.twilightforest.jar.lid_swap");
        JarWiggle = Add("block.twilightforest.jar.wiggle");
        TimeCore = Add("block.twilightforest.core.time");
        TransformationCore = Add("block.twilightforest.core.transformation");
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
        BookshelfConvert = Add("block.twilightforest.chiseled_bookshelf.convert");
        GhastTrapAmbient = Add("block.twilightforest.ghast_trap.ambient");
        GhastTrapOn = Add("block.twilightforest.ghast_trap.on");
        GhastTrapSpindown = Add("block.twilightforest.ghast_trap.spindown");
        GhastTrapWarmup = Add("block.twilightforest.ghast_trap.warmup");
        JetStart = Add("block.twilightforest.jet.start");
        SmokerStart = Add("block.twilightforest.smoker.start");
        DoorActivate = Add("block.twilightforest.door.activate");
        DoorReappear = Add("block.twilightforest.door.reappear");
        DoorVanish = Add("block.twilightforest.door.vanish");
        BlockAnnihilated = Add("block.twilightforest.generic.annihilation");
        SliderMove = Add("block.twilightforest.slider.move");
        BeanstalkGrow = Add("block.twilightforest.beanstalk.grow");
        TwilightCast = Add("item.twilightforest.twilight_scepter.use");
        TwilightHit = Add("item.twilightforest.twilight_scepter.pearl_hit");
        LifeDrain = Add("item.twilightforest.life_scepter.drain");
        ZombieCast = Add("item.twilightforest.zombie_scepter.use");
        ShieldRaise = Add("entity.twilightforest.fortification_shield.add");
        ShieldBreak = Add("entity.twilightforest.fortification_shield.break");
        ShieldBlock = Add("entity.twilightforest.fortification_shield.block");
        WoodShieldShatters = Add("item.twilightforest.shield.shatter");
        MetalShieldShatters = Add("item.twilightforest.knightmetal_shield.shatter");
        ShieldExpire = Add("entity.twilightforest.fortification_shield.expire");
        LoyalZombieAmbient = Add("entity.twilightforest.loyal_zombie.ambient");
        LoyalZombieHurt = Add("entity.twilightforest.loyal_zombie.hurt");
        LoyalZombieDeath = Add("entity.twilightforest.loyal_zombie.death");
        LoyalZombieStep = Add("entity.twilightforest.loyal_zombie.step");
        FanWhoosh = Add("item.twilightforest.fan.whoosh");
        LampBurn = Add("item.twilightforest.lamp.burn");
        PowderUse = Add("item.twilightforest.transformation_powder.use");
        FlaskFill = Add("item.twilightforest.flask.fill");
        FlaskCrack = Add("item.twilightforest.flask.crack");
        FlaskBreak = Add("item.twilightforest.flask.break");
        OreMeterCrackle = Add("item.twilightforest.ore_meter.crackle");
        OreMeterTarget = Add("item.twilightforest.ore_meter.target_block");
        OreMeterClear = Add("item.twilightforest.ore_meter.clear");
        DoubleJump = Add("item.twilightforest.travellers_gear.double_jump");
        SideStep = Add("item.twilightforest.travellers_gear.side_step");
        SideStepReady = Add("item.twilightforest.travellers_gear.side_step_ready");
        SwapHotbar = Add("item.twilightforest.travellers_gear.swap_hotbar");
        CycleMaps = Add("item.twilightforest.travellers_gear.cycle_maps");
        CycleMapsEmpty = Add("item.twilightforest.travellers_gear.cycle_maps_empty");
        ZoomIn = Add("item.twilightforest.travellers_goggles.zoom_in");
        ZoomOut = Add("item.twilightforest.travellers_goggles.zoom_out");
        PerfectDodge = Add("item.twilightforest.travellers_gear.perfect_dodge");
        RackFill = Add("block.twilightforest.drying_rack.add_item");
        RackEmpty = Add("block.twilightforest.drying_rack.remove_item");
        PortalWhoosh = Add("block.twilightforest.portal.whoosh");
        Jar = new SoundType(1.0f, 1.0f, Add("block.twilightforest.jar.break"), Add("block.twilightforest.jar.step"),
            Add("block.twilightforest.jar.place"), Add("block.twilightforest.jar.hit"),
            Add("block.twilightforest.jar.fall"));
    }

    private static SoundEvent Add(string name) => TwilightRegistry.AddSound(name);
}
