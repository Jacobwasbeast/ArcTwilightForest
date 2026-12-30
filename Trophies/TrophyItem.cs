using ArcTwilightForest.Building;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Trophies;

public sealed class TrophyItem : FloorOrWallItem
{
    private const float Volume = 1.0f;
    private const float Pitch = 0.8f;

    internal TrophyItem(TrophyKind kind) : base(kind.Floor, kind.Wall)
    {
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => ForestRarity.Twilight;

    private protected override void Finish(Level level, BlockPos pos, ItemInstance held) =>
        level.PlaySound(null, pos, SoundType.Stone.PlaceSound, SoundSource.Blocks, Volume, Pitch,
            TwilightSounds.Range);
}
