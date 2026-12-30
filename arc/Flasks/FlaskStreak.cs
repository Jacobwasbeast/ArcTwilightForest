using Arc.Api.Attachments;
using ArcTwilightForest.Feats;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items.Brewing;

namespace ArcTwilightForest.Flasks;

internal sealed class FlaskStreak
{
    private const int Doses = 3;
    private const int LongestTicks = 139;

    private static AttachmentType<FlaskStreak> s_type;

    private Potion _potion;
    private long _start;
    private int _doses;

    internal static void Register() =>
        s_type = AttachmentRegistry.Create<FlaskStreak>(TwilightRegistry.Id("flask_streak"))
            .InitialValue(() => new FlaskStreak()).Register();

    internal static void Count(Player player, Potion potion) =>
        player.Attachments().GetOrCreate(s_type).Add(player, potion);

    private void Add(Player player, Potion potion)
    {
        long now = player.Level.GetGameTime();
        if (_potion != potion || now - _start > LongestTicks)
        {
            _potion = potion;
            _start = now;
            _doses = 0;
        }

        ++_doses;
        if (_doses != Doses || potion != Potions.StrongHarming || player.GetHealth() <= 0.0f)
            return;
        GearFeats.DeadlyDoses.Give(player);
        _potion = null;
    }
}
