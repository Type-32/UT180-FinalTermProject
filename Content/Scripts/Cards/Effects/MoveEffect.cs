namespace FinalTermProject.Content.Scripts.Cards.Effects;

public sealed record MoveEffect(int Steps = 1) : ICardEffect
{
    public bool NeedsDirection => true;

    public bool CanPlay(CardContext ctx) => ctx.Grid.CanEnter(ctx.Player.Body.Cell + ctx.Direction, ctx.Player.Body);

    public void Apply(CardContext ctx)
    {
        for (int i = 0; i < Steps; i++)
        {
            // stepping onto the exit unloads the floor, so check before every step
            if (!ctx.OnFloor || !ctx.Player.Step(ctx.Direction)) return;
        }
    }
}
