using Arc;
using ArcTwilightForest.Rendering.Travellers.Moves;
using ArcTwilightForest.Travellers;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Players;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LocalPlayer))]
public static class MoveInputHooks
{
    [Inject("AiStep", At.Invoke, Target = "Input::Tick", After = true)]
    public static void Steering(LocalPlayer self, ref CallbackInfo ci) => MoveInput.Adjust(self);

    [WrapCall("AiStep", "Entity::StartSwimming")]
    public static bool Diving(Entity swimmer) => !WaterWalk.Holds((LocalPlayer)swimmer, Material.Water);
}
