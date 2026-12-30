using System;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Critters;

public sealed class CicadaBlockEntity : CritterBlockEntity
{
    private const int ShortestSilence = 100;
    private const int ExtraSilence = 100;
    private const int SongTicks = 100;
    private const int NoteOdds = 5;

    private int _silence;
    private int _song;
    private bool _isSinging;

    internal BugTurn Turn { get; } = new();

    public override ulong GetType() => TwilightCritters.CicadaType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CicadaBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override void Animate(Random random)
    {
        Turn.Tick(random);
        if (_silence > 0)
        {
            --_silence;
            return;
        }

        if (!_isSinging)
        {
            _isSinging = true;
            _silence = ShortestSilence + random.NextInt(ExtraSilence);
            return;
        }

        if (_song == 0)
            Level.PlayLocalSound(Pos.X, Pos.Y, Pos.Z, TwilightSounds.CicadaSong, SoundSource.Neutral, 1.0f,
                (random.NextFloat() - random.NextFloat()) * 0.2f + 1.0f, false, TwilightSounds.Range);
        if (random.NextInt(NoteOdds) == 0)
            Level.AddParticle(ParticleType.ParticleNote, Pos.X + random.NextFloat(), Pos.Y + random.NextFloat(),
                Pos.Z + random.NextFloat(), 0.0, 0.0, 0.0, Array.Empty<int>());
        if (++_song <= SongTicks)
            return;
        _song = 0;
        _isSinging = false;
    }
}
