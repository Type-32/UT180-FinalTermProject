using FinalTermProject.Content.Scripts.Items;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

public sealed record MoveEffect(int Steps = 1) : ICardEffect
{
    public bool NeedsDirection => true;

    public bool CanPlay(CardContext ctx)
    {
        Point cell = ctx.Player.Body.Cell + ctx.Direction;
        return ctx.Grid.CanEnter(cell, ctx.Player.Body) || LockedDoorComponent.CanUnlock(ctx.Grid, cell);
    }

    public void Apply(CardContext ctx)
    {
        for (int i = 0; i < Steps; i++)
        {
            // stepping onto the exit unloads the floor, so check before every step
            if (!ctx.OnFloor || !ctx.Player.Step(ctx.Direction)) 
                return;
        }
    }
}
