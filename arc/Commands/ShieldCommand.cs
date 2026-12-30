using System.Collections.Generic;
using Arc.Api.Brigadier.Arguments;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using ArcTwilightForest.Scepters;
using ConsolesForever.Entities;
using ConsolesForever.Server.Commands;

namespace ArcTwilightForest.Commands;

internal static class ShieldCommand
{
    private const string Target = "target";
    private const string Amount = "amount";
    private const string Temporary = "temp";

    internal static LiteralArgumentBuilder<CommandSource> Build() =>
        CommandManager.Literal("shield").Then(CommandManager.Argument(Target, new TargetArgument())
            .Then(BuildChange("set", false)).Then(BuildChange("add", true)));

    private static LiteralArgumentBuilder<CommandSource> BuildChange(string name, bool isAdded) =>
        CommandManager.Literal(name).Then(CommandManager.Argument(Amount, IntegerArgumentType.Integer(0))
            .Executes(context => Run(context, isAdded, true))
            .Then(CommandManager.Argument(Temporary, BoolArgumentType.Bool())
                .Executes(context => Run(context, isAdded, BoolArgumentType.GetBool(context, Temporary)))));

    private static int Run(CommandContext<CommandSource> context, bool isAdded, bool isTemporary)
    {
        CommandSource source = context.GetSource();
        var targets = new List<Entity>();
        string error = "";
        if (!TargetSelector.Entities(source, context.GetArgument<string>(Target), targets, ref error))
        {
            source.SendError(error);
            return 0;
        }

        int amount = IntegerArgumentType.GetInteger(context, Amount);
        foreach (Entity target in targets)
        {
            if (target is LivingEntity living)
                Fortification.Raise(living, isAdded ? Fortification.GetCount(living) + amount : amount, isTemporary);
        }

        return targets.Count;
    }
}
