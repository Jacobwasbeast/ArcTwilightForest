using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.MagicWood;

public sealed class SortingCoreBlock : LogCoreBlock
{
    internal SortingCoreBlock(MaterialColor heart, MaterialColor bark) : base(heart, bark)
    {
    }

    protected override void Work(Level level, BlockPos pos, Random random)
    {
        var search = new StorageSearch(level, pos, Range);
        search.Run();
        if (search.Outputs.Count == 0)
            return;
        foreach (Storage input in search.Inputs)
        {
            Storage output = SortOne(input, search.Outputs);
            if (output != null)
                CoreSparks.ShowSorted(level, input, output, random);
        }
    }

    private static Storage SortOne(Storage input, List<Storage> outputs)
    {
        for (int slot = 0; slot < input.Slots; ++slot)
        {
            if (!input.CanTake(slot))
                continue;
            ItemInstance one = input.Look(slot).Copy();
            one.SetCount(1);
            foreach (Storage output in RankByCount(outputs, one.GetItem()))
            {
                if (!output.Add(one))
                    continue;
                input.TakeOne(slot);
                return output;
            }
        }

        return null;
    }

    private static List<Storage> RankByCount(List<Storage> outputs, Item item)
    {
        var ranked = new List<Storage>();
        var counts = new List<int>();
        foreach (Storage output in outputs)
        {
            int count = output.Count(item);
            if (count == 0)
                continue;
            int place = 0;
            while (place < counts.Count && counts[place] >= count)
                ++place;
            ranked.Insert(place, output);
            counts.Insert(place, count);
        }

        return ranked;
    }
}
