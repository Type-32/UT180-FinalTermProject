using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.GameManagers;
using NeoGameLib.NeoMapping.DurableActions;
using NeoGameLib.NeoMapping.DurableActions.Context;

namespace FinalTermProject.Content.Scripts.Levels;

// if ammount is default null then recover all energy
public sealed record RecoverAction(int? Amount = null) : INeoAction
{
    public void Invoke(NeoActionContext ctx)
    {
        RunGameMan run = RunGameMan.Singleton;
        int before = run.Energy;
        run.RecoverEnergy(Amount);
        AudioGameMan.Singleton.Play("energy_pickup", pitchJitter: 0f);

        VfxComponent vfx = VfxComponent.Of(ctx.World);
        vfx?.Icons(ctx.Self.Transform.Position, "small_paw", Palette.Blue, count: 4);
        vfx?.Burst(ctx.Self.Transform.Position, Palette.Lavender, count: 10, speed: 90f, size: 2f, gravity: -40f);
        vfx?.Text(ctx.Self.Transform.Position, $"+{run.Energy - before} energy", Palette.Blue);
    }
}
