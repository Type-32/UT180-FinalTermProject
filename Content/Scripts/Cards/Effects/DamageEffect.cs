using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Grid;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

public sealed record DamageEffect(int Amount, CardArea Area = CardArea.Front, int Range = 1) : ICardEffect
{
    private static readonly Point[] Sides = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

    public bool NeedsDirection => Area != CardArea.Around;

    public void Apply(CardContext ctx)
    {
        foreach (GridBodyComponent target in Targets(ctx))
        {
            // note to self: phase 5 gives enemies a HealthComponent, this is where it gets hit
            _ = target;
        }
    }

    public IEnumerable<GridBodyComponent> Targets(CardContext ctx)
    {
        Point from = ctx.Player.Body.Cell;

        if (Area == CardArea.Around)
        {
            foreach (Point side in Sides)
                if (ctx.Grid.GetOccupant(from + side) is { } body) yield return body;
            yield break;
        }

        for (int i = 1; i <= Range; i++)
        {
            Point cell = from + new Point(ctx.Direction.X * i, ctx.Direction.Y * i);
            if (ctx.Grid.IsBlocked(cell)) yield break;
            if (ctx.Grid.GetOccupant(cell) is not { } body) continue;

            yield return body;
            if (Area == CardArea.Line) yield break;
        }
    }
}
