using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Prospecting;
using ArcTwilightForest.Rendering.Drawing;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Rendering.Prospecting;

internal sealed class OreTable
{
    private const string Texts = "misc.twilightforest.ore_meter_";
    private const string RatioFormat = "0.000";
    private const float Percent = 100.0f;
    private const int Pad = 4;
    private const int Gap = 8;
    private const int LineHeight = 10;
    private const int Shade = unchecked((int)0x9b000000);
    private const int White = 0xffffff;
    private const int Gray = 0xaaaaaa;

    private readonly string[] _headers;
    private readonly List<string[]> _rows = new();

    internal OreTable(CompoundTag result)
    {
        Source = result;
        int total = result.GetInt(OreMeterData.TotalKey);
        _headers = new[]
        {
            HoverLines.Fill(Texts + "range", Number(result.GetInt(OreMeterData.RangeKey)),
                Number(result.GetInt(OreMeterData.ChunkXKey)), Number(result.GetInt(OreMeterData.ChunkZKey))),
            HoverLines.Fill(Texts + "total", Number(total))
        };
        var found = new List<CompoundTag>();
        ListTag ores = result.GetList(OreMeterData.OresKey, Tag.TagCompound);
        for (int i = 0; i < ores.Size(); ++i)
            found.Add(ores.GetCompound(i));
        found.Sort((first, second) =>
            first.GetInt(OreMeterData.CountKey).CompareTo(second.GetInt(OreMeterData.CountKey)));
        _rows.Add(found.Count == 0
            ? new[] { L10N.GetString(Texts + "no_blocks"), "", "" }
            : new[]
            {
                L10N.GetString(Texts + "header_block"), L10N.GetString(Texts + "header_count"),
                L10N.GetString(Texts + "header_ratio")
            });
        foreach (CompoundTag line in found)
        {
            int count = line.GetInt(OreMeterData.CountKey);
            Block block = Block.BlockRegistry.Get(new ResourceLocation(line.GetString(OreMeterData.BlockKey)));
            _rows.Add(new[]
            {
                HoverLines.NameOf(block), Number(count),
                "(" + (count * Percent / total).ToString(RatioFormat, CultureInfo.InvariantCulture) + "%)"
            });
        }
    }

    internal CompoundTag Source { get; }

    internal void Draw(HudDrawContext context, int left, int top)
    {
        int nameWidth = Measure(context, 0);
        int countWidth = Measure(context, 1);
        int width = nameWidth + Gap + countWidth + Gap + Measure(context, 2);
        foreach (string header in _headers)
            width = System.Math.Max(width, context.GetTextWidth(header));
        int right = left + width + Pad * 2;
        int bottom = top + (_headers.Length + _rows.Count) * LineHeight + Pad * 2;
        HudFit.Begin(context, right, bottom);
        context.Fill(left, top, right, bottom, Shade);
        int x = left + Pad;
        int y = top + Pad;
        foreach (string header in _headers)
        {
            context.DrawText(header, x, y, White, false);
            y += LineHeight;
        }

        for (int i = 0; i < _rows.Count; ++i)
        {
            string[] row = _rows[i];
            int colour = i == 0 ? Gray : White;
            context.DrawText(row[0], x, y, colour, false);
            context.DrawText(row[1], x + nameWidth + Gap + countWidth - context.GetTextWidth(row[1]), y, colour,
                false);
            context.DrawText(row[2], x + nameWidth + Gap + countWidth + Gap, y, colour, false);
            y += LineHeight;
        }

        HudFit.End();
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private int Measure(DrawContext context, int column)
    {
        int widest = 0;
        foreach (string[] row in _rows)
            widest = System.Math.Max(widest, context.GetTextWidth(row[column]));
        return widest;
    }
}
