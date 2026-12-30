using System.Globalization;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Progression;

internal sealed class HintScout
{
    private const string BookPrefix = "twilightforest.book.";
    private const string Author = BookPrefix + "author";
    private const int RestTicks = 1200;
    private const int Tries = 20;
    private const int Spread = 16;
    private const int Rise = 4;
    private const int ThirdCopy = 3;

    private readonly string _book;
    private readonly int _pages;
    private long _lastSent;

    internal HintScout(string book, int pages)
    {
        _book = BookPrefix + book;
        _pages = pages;
    }

    internal void TrySend(ServerLevel level, Player player, BlockPos pos)
    {
        long now = level.GetGameTime();
        if (now < _lastSent)
            _lastSent = 0;
        if (now - _lastSent <= RestTicks)
            return;
        var kobold = (Kobold)EntityIO.NewEntity(TwilightMonsters.Kobold.GameType, level);
        for (int i = 0; i < Tries; ++i)
        {
            BlockPos spot = pos.Offset(Scatter(level.Random, Spread), Scatter(level.Random, Rise),
                Scatter(level.Random, Spread));
            kobold.MoveTo(spot.X + 0.5, spot.Y, spot.Z + 0.5, 0.0f, 0.0f);
            if (!kobold.CheckSpawnObstruction() || !kobold.CanSee(player))
                continue;
            kobold.SetItemSlot(EquipmentSlot.Mainhand, MakeBook());
            kobold.SetGuaranteedDrop(EquipmentSlot.Mainhand);
            level.AddEntity(kobold);
            _lastSent = now;
            return;
        }
    }

    private static int Scatter(Random random, int reach) => random.NextInt(reach) - random.NextInt(reach);

    internal ItemInstance MakeBook()
    {
        var pages = new ListTag();
        for (int page = 1; page <= _pages; ++page)
            pages.Add(new StringTag(_book + "." + page.ToString(CultureInfo.InvariantCulture)));
        var tag = new CompoundTag();
        tag.PutString(WrittenBookItem.TagTitle, _book);
        tag.PutString(WrittenBookItem.TagAuthor, Author);
        tag.PutInt(WrittenBookItem.TagGeneration, ThirdCopy);
        tag.PutBoolean(WrittenBookItem.TagResolved, true);
        tag.Put(WrittenBookItem.TagPages, pages);
        ForeignBook.Mark(tag);
        return new ItemInstance(Items.WrittenBook) { Tag = tag };
    }
}
