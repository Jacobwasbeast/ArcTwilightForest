using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using ConsolesForever.Server.Commands;
using ConsolesForever.Server.Commands.Chat;

namespace ArcTwilightForest.Commands;

internal static class ForestCommands
{
    private static readonly string[] s_roots = { "twilightforest", "tf", "tffeature" };

    internal static void Register() =>
        CommandRegistrationCallback.Event.Register((dispatcher, dedicated) =>
        {
            foreach (string root in s_roots)
                dispatcher.Register(Build(root));
        });

    internal static bool IsOperator(CommandSource source) =>
        source.HasPermissionLevel((int)ChatCommandPermission.Operator);

    private static LiteralArgumentBuilder<CommandSource> Build(string root) =>
        CommandManager.Literal(root).Requires(IsOperator)
            .Executes(context => Reply.Refuse(context.GetSource(), "commands.tffeature.usage", root))
            .Then(WarpCommand.Build())
            .Then(CenterCommand.Build())
            .Then(LocatorCommand.Build())
            .Then(ConquerCommand.Build("conquer", true).Then(ConquerCommand.Build("reactivate", false)))
            .Then(ConquerCommand.Build("reactivate", false))
            .Then(BookCommand.Build())
            .Then(InfoCommand.Build())
            .Then(ShieldCommand.Build())
            .Then(GearCommand.Build());
}
