using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Ruins;

internal sealed class DruidHut : TemplateRuin
{
    private const string Huts = Folder + "druid_hut/";
    private const string Loot = "loot";
    private const string Picture = "painting";
    private const string Trap = "_trap";
    private const int BasementDepth = 12;
    private const int LargePicture = 4;

    private static readonly string[] s_huts = { "druid_hut", "druid_sideways", "druid_doubledeck" };
    private static readonly string[] s_basements = { "basement_study", "basement_shelves", "basement_gallery" };

    protected override string PickName(Random random) => Huts + s_huts[random.NextInt(s_huts.Length)];

    protected override void Build(PieceCanvas canvas, TemplateSpot spot)
    {
        Random random = canvas.Random;
        Lay(canvas, spot, PickLook(random));
        if (random.NextBoolean())
            return;
        string name = Huts + s_basements[random.NextInt(s_basements.Length)] + (random.NextBoolean() ? Trap : "");
        BlockPos corner = spot.Corner.Below(BasementDepth).Relative(spot.Turn(Direction.North))
            .Relative(spot.Turn(Direction.East));
        Lay(canvas, spot.Join(ForestTemplates.Get(name), corner), PickLook(random));
    }

    protected override void Furnish(PieceCanvas canvas, TemplateSpot spot, string marker, BlockPos pos)
    {
        canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
        if (marker.StartsWith(Loot, StringComparison.Ordinal))
            canvas.PlaceChest("chests/basement", spot.Turn(ReadSide(marker[Loot.Length])), pos);
        else if (marker.StartsWith(Picture, StringComparison.Ordinal))
            HangPicture(canvas, spot, marker, pos);
        else
            canvas.SetSpawner(TwilightMonsters.SkeletonDruid.GameType, pos);
    }

    private static void HangPicture(PieceCanvas canvas, TemplateSpot spot, string marker, BlockPos pos)
    {
        Direction facing = spot.Turn(ReadSide(marker[Picture.Length]));
        int width = marker[^1] - '0';
        BlockPos place = spot.IsMirrored ? pos.Relative(facing.GetClockWise()) : pos;
        WallPaintings.HangExact(canvas, place, facing, width, width is 2 or LargePicture ? 2 : 1);
    }

    private static BlockChange[] PickLook(Random random)
    {
        var changes = new List<BlockChange> { AgedMasonry.Cobblestone, AgedMasonry.StoneBricks };
        WoodPalettes.AddSwap(changes, "oak", random);
        WoodPalettes.AddSwap(changes, "spruce", random);
        WoodPalettes.AddSwap(changes, "birch", random);
        return changes.ToArray();
    }
}
