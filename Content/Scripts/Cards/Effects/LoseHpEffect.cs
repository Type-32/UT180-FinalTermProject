using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.GameManagers;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

public sealed record LoseHpEffect(int Amount) : ICardEffect
{
    public void Apply(CardContext ctx)
    {
        RunGameMan.Singleton.LoseHp(Amount);
        ctx.Player.Flash();
        VfxComponent.Of(ctx.Player.ParentWorld)?.Text(ctx.Player.ParentTransform.Position, $"-{Amount}", Palette.Red);
    }
}
