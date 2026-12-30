using Arc.Api.Brigadier;
using Arc.Api.Brigadier.Arguments;

namespace ArcTwilightForest.Commands;

internal sealed class TargetArgument : ArgumentType<string>
{
    public override string Parse(StringReader reader)
    {
        int start = reader.GetCursor();
        int depth = 0;
        while (reader.CanRead() && (depth > 0 || reader.Peek() != ' '))
        {
            char next = reader.Read();
            depth += next == '[' ? 1 : next == ']' ? -1 : 0;
        }

        return reader.GetString().Substring(start, reader.GetCursor() - start);
    }
}
