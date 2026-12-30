using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class RoomDeck
{
    private const int Tries = 5;

    private static readonly RoomOffer s_phantoms =
        new((depth, facing, entry) => new PhantomRoom(depth, facing, entry), 15, 1, 4);

    private static readonly RoomOffer[] s_offers =
    {
        new((depth, facing, entry) => new Hallway(depth, facing, entry), 40),
        new((depth, facing, entry) => new CornerRoom(depth, facing, entry, true), 20),
        new((depth, facing, entry) => new CrossingRoom(depth, facing, entry), 10, 4),
        new((depth, facing, entry) => new CornerRoom(depth, facing, entry, false), 20),
        new((depth, facing, entry) => new CacheRoom(depth, facing, entry), 5),
        new((depth, facing, entry) => new BalconyRoom(depth, facing, entry), 10, 3, 2),
        new((depth, facing, entry) => new TrainingRoom(depth, facing, entry), 10, 2),
        new((depth, facing, entry) => new StairRoom(depth, facing, entry), 10),
        new((depth, facing, entry) => new TreasureHallway(depth, facing, entry), 5),
        new((depth, facing, entry) => new AtriumRoom(depth, facing, entry), 5, 2, 3),
        new((depth, facing, entry) => new FoundryRoom(depth, facing, entry), 5, 1, 4),
        new((depth, facing, entry) => new TreasureRoom(depth, facing, entry), 5, 1, 4),
        s_phantoms
    };

    private readonly LandmarkLayout _layout;
    private readonly List<RoomOffer> _offers = new();
    private readonly Dictionary<RoomOffer, int> _used = new();
    private RoomOffer _last;

    internal RoomDeck(LandmarkLayout layout) => _layout = layout;

    internal bool HasPhantoms { get; private set; }

    internal void Refill()
    {
        _used.Clear();
        _offers.Clear();
        _offers.AddRange(s_offers);
        if (HasPhantoms)
            _offers.Remove(s_phantoms);
    }

    internal StrongholdPiece Draw(int depth, Direction facing, BlockPos entry)
    {
        int total = 0;
        bool hasLimited = false;
        foreach (RoomOffer offer in _offers)
        {
            total += offer.Weight;
            hasLimited |= !offer.IsEndless;
        }

        if (!hasLimited)
            return null;
        for (int i = 0; i < Tries; ++i)
        {
            StrongholdPiece room = DrawOnce(_layout.Random.NextInt(total), depth, facing, entry);
            if (room != null)
                return room;
        }

        var end = new CacheRoom(depth, facing, entry);
        return _layout.FindCollision(end.Box) == null ? end : null;
    }

    private StrongholdPiece DrawOnce(int roll, int depth, Direction facing, BlockPos entry)
    {
        foreach (RoomOffer offer in _offers)
        {
            roll -= offer.Weight;
            if (roll >= 0)
                continue;
            if (depth < offer.LowestDepth || offer == _last)
                return null;
            StrongholdPiece room = offer.Make(depth, facing, entry);
            if (_layout.FindCollision(room.Box) != null)
                continue;
            Use(offer);
            return room;
        }

        return null;
    }

    private void Use(RoomOffer offer)
    {
        _last = offer;
        HasPhantoms |= offer == s_phantoms;
        int used = _used.GetValueOrDefault(offer) + 1;
        _used[offer] = used;
        if (!offer.IsEndless && used >= offer.Limit)
            _offers.Remove(offer);
    }
}
