using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.GameManagers;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

public sealed record HealEffect(int Amount) : ICardEffect
{
    public void Apply(CardContext ctx)
    {
        RunGameMan.Singleton.Heal(Amount);
        VfxComponent vfx = VfxComponent.Of(ctx.Player.ParentWorld);
        vfx?.Icons(ctx.Player.ParentTransform.Position, "right_cross", Palette.Green, count: 4);
        vfx?.Text(ctx.Player.ParentTransform.Position, $"+{Amount}", Palette.Green);
        AudioGameMan.Singleton.Play("heal", pitchJitter: 0f);
    }
}
