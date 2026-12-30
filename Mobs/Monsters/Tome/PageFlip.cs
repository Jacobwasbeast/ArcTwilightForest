using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Monsters.Tome;

internal sealed class PageFlip
{
    private const int CalmChance = 120;
    private const int RestlessChance = 30;
    private const int LongestFlip = 4;
    private const float Pull = 0.4f;
    private const float Fastest = 0.2f;
    private const float Response = 0.9f;

    private float _page;
    private float _lastPage;
    private float _wanted;
    private float _speed;

    internal void Tick(Random random, bool isCalm)
    {
        if (random.NextInt(isCalm ? CalmChance : RestlessChance) == 0)
        {
            float previous = _wanted;
            do
                _wanted += random.NextInt(LongestFlip) - random.NextInt(LongestFlip);
            while (_wanted == previous);
        }

        _lastPage = _page;
        _speed += (Mth.Clamp((_wanted - _page) * Pull, -Fastest, Fastest) - _speed) * Response;
        _page += _speed;
    }

    internal float Get(float partialTicks) => Mth.Lerp(_lastPage, _page, partialTicks);
}
