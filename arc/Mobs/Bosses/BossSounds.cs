using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses;

internal static class BossSounds
{
    internal static SoundEvent ChestAppear { get; private set; }
    internal static SoundEvent NagaRattle { get; private set; }
    internal static SoundEvent LichAmbient { get; private set; }
    internal static SoundEvent HydraGrowl { get; private set; }
    internal static SoundEvent GhastAmbient { get; private set; }
    internal static SoundEvent QueenAmbient { get; private set; }
    internal static SoundEvent PhantomAmbient { get; private set; }
    internal static SoundEvent MinoshroomAmbient { get; private set; }
    internal static SoundEvent YetiGrowl { get; private set; }
    internal static SoundEvent YetiRoar { get; private set; }

    internal static void Register()
    {
        ChestAppear = TwilightRegistry.AddSound("block.twilightforest.boss_chest.appear");
        NagaRattle = MobVoice.Sound("naga", "rattle");
        LichAmbient = MobVoice.Sound("lich", "ambient");
        HydraGrowl = MobVoice.Sound("hydra", "growl");
        GhastAmbient = MobVoice.Sound("ur_ghast", "ambient");
        QueenAmbient = MobVoice.Sound("snow_queen", "ambient");
        PhantomAmbient = MobVoice.Sound("knight_phantom", "ambient");
        MinoshroomAmbient = MobVoice.Sound("minoshroom", "ambient");
        YetiGrowl = MobVoice.Sound("alpha_yeti", "growl");
        YetiRoar = MobVoice.Sound("alpha_yeti", "roar");
    }
}
