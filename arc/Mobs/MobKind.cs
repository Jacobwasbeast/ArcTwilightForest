using Arc.Api.Entity;
using ConsolesForever.Core;

namespace ArcTwilightForest.Mobs;

internal sealed class MobKind
{
    internal MobKind(string name, EntityTypeBase type, MobVoice voice)
    {
        Type = type;
        Voice = voice;
        GameType = type.GetGameType();
        Width = type.GetWidth();
        Height = type.GetHeight();
        Loot = new ResourceLocation(TwilightForestMod.Id, "entities/" + name);
    }

    internal EntityTypeBase Type { get; }
    internal ulong GameType { get; }
    internal float Width { get; }
    internal float Height { get; }
    internal ResourceLocation Loot { get; }
    internal MobVoice Voice { get; }
    internal bool IsFallProof { get; private set; }

    internal MobKind MakeFallProof()
    {
        IsFallProof = true;
        return this;
    }
}
