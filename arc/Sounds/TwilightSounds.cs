using ConsolesForever.Blocks;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Sounds;

internal static class TwilightSounds
{
    internal const float Range = 16.0f;

    internal static SoundEvent BugSquish { get; private set; }
    internal static SoundEvent CicadaSong { get; private set; }
    internal static SoundEvent JarInsert { get; private set; }
    internal static SoundEvent JarRemove { get; private set; }
    internal static SoundEvent JarLidSwap { get; private set; }
    internal static SoundEvent JarWiggle { get; private set; }
    internal static SoundEvent TimeCore { get; private set; }
    internal static SoundEvent MagnetGrab { get; private set; }
    internal static SoundEvent FenceCap { get; private set; }
    internal static SoundType Jar { get; private set; }

    internal static void Register()
    {
        BugSquish = Add("block.twilightforest.bug.squish");
        CicadaSong = Add("block.twilightforest.cicada");
        JarInsert = Add("block.twilightforest.jar.insert");
        JarRemove = Add("block.twilightforest.jar.remove");
        JarLidSwap = Add("block.twilightforest.jar.lid_swap");
        JarWiggle = Add("block.twilightforest.jar.wiggle");
        TimeCore = Add("block.twilightforest.core.time");
        MagnetGrab = Add("item.twilightforest.magnet.grab");
        FenceCap = Add("block.twilightforest.wrought_iron_fence.extend");
        Jar = new SoundType(1.0f, 1.0f, Add("block.twilightforest.jar.break"), Add("block.twilightforest.jar.step"),
            Add("block.twilightforest.jar.place"), Add("block.twilightforest.jar.hit"),
            Add("block.twilightforest.jar.fall"));
    }

    private static SoundEvent Add(string name) => TwilightRegistry.AddSound(name);
}
