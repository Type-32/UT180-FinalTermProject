using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.GameManagers;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

// block enemy damage
public sealed record BlockEffect(int Amount) : ICardEffect
{
    public void Apply(CardContext ctx)
    {
        RunGameMan.Singleton.AddBlock(Amount);
        VfxComponent vfx = VfxComponent.Of(ctx.Player.ParentWorld);
        vfx?.Mark(ctx.Player.ParentTransform.Position, "shield", Palette.Sapphire, scale: 3f, life: 0.5f);
        vfx?.Text(ctx.Player.ParentTransform.Position, $"+{Amount} block", Palette.Sapphire);
        AudioGameMan.Singleton.Play("block");
    }
}
