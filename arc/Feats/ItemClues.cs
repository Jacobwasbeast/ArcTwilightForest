using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Feats;

internal sealed class ItemClues
{
    private readonly Dictionary<Item, List<FeatClue>> _clues = new();

    internal static ItemClues Found { get; } = new();
    internal static ItemClues Dyed { get; } = new();
    internal static ItemClues Crafted { get; } = new();
    internal static ItemClues Eaten { get; } = new();

    internal void Add(FeatClue clue, string item)
    {
        Item key = FeatPage.FindItem(item);
        if (!_clues.TryGetValue(key, out List<FeatClue> clues))
            _clues.Add(key, clues = new List<FeatClue>());
        clues.Add(clue);
    }

    internal void AddAll(FeatClue[] clues, string[] items)
    {
        for (int i = 0; i < items.Length; ++i)
            Add(clues[i], items[i]);
    }

    internal void Note(Player player, Item item)
    {
        if (!_clues.TryGetValue(item, out List<FeatClue> clues))
            return;
        foreach (FeatClue clue in clues)
            clue.Give(player);
    }
}
