using Arc.Api.Resource;
using Arc.Api.Util;
using ArcTwilightForest.Feats;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Notices;

internal sealed class FeatTexts : ISimpleSynchronousResourceReloadListener
{
    public Identifier GetArcId() => TwilightRegistry.Id("feat_texts");

    public void Apply(IResourceManager manager)
    {
        foreach (Feat feat in Feat.All)
        {
            if (feat.Words.Count == 0)
                continue;
            var words = new string[feat.Words.Count];
            for (int i = 0; i < words.Length; ++i)
                words[i] = L10N.GetString(feat.Words[i]);
            feat.Achievement.Description = HoverLines.Fill(feat.DescriptionKey, words);
        }
    }
}
