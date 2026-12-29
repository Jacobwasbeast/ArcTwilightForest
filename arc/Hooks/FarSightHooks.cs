using System;
using Arc;
using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Client;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LevelRenderer))]
public static class FarSightHooks
{
    private const double GameRange = 16.0 * 16.0;
    private const double FullRange = 32.0 * 32.0;
    private const int FewestParticles = 2;

    [Inject("AddParticleInternal", At.Head)]
    public static void AddingFar(LevelRenderer self, Level level, ParticleTypeId type, bool overrideLimiter,
        bool force, double x, double y, double z, double xa, double ya, double za, int[] @params, ref CallbackInfo ci,
        ref Particle result)
    {
        if (!FarSight.IsOpen)
            return;
        Minecraft client = Minecraft.GetInstance();
        double distance = double.MaxValue;
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            if (player != null && player.Level == level)
                distance = Math.Min(distance, player.DistanceToSqr(x, y, z));
        if (distance is <= GameRange or > FullRange || client.Options.Particles >= FewestParticles)
            return;
        result = client.ParticleEngine.CreateParticle(type, x, y, z, xa, ya, za, @params, level);
        ci.Cancel();
    }
}
