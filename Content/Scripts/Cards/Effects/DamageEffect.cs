using System.Collections.Generic;
using System.Linq;
using FinalTermProject.Content.Scripts.Combat;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Grid;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

public sealed record DamageEffect(int Amount, CardArea Area = CardArea.Front, int Range = 1) : ICardEffect
{
    private static readonly Point[] Sides = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

    public bool NeedsDirection => Area != CardArea.Around;

    public void Apply(CardContext ctx)
    {
        VfxComponent vfx = VfxComponent.Of(ctx.Player.ParentWorld);
        foreach (Point cell in Cells(ctx)) vfx?.Mark(ctx.Grid.CellToWorld(cell), "cross", Palette.Red);
        ctx.Player.Anim.Punch(0.5f);

        foreach (GridBodyComponent target in Targets(ctx).ToList())
        {
            if (target.ParentObject.TryGetComponent(out HealthComponent health))
                health.Damage(Amount);
        }
    }

    public IEnumerable<Point> Cells(CardContext ctx)
    {
        Point from = ctx.Player.Body.Cell;

        if (Area == CardArea.Around)
        {
            foreach (Point side in Sides)
            {
                if (!ctx.Grid.IsBlocked(from + side)) 
                    yield return from + side;
            }
            yield break;
        }

        for (int i = 1; i <= Range; i++)
        {
            Point cell = from + new Point(ctx.Direction.X * i, ctx.Direction.Y * i);
            if (ctx.Grid.IsBlocked(cell)) 
                yield break;
            
            yield return cell;
            if (Area == CardArea.Line && ctx.Grid.GetOccupant(cell) is not null) 
                yield break;
        }
    }

    public IEnumerable<GridBodyComponent> Targets(CardContext ctx) => Cells(ctx)
        .Select(cell => ctx.Grid.GetOccupant(cell))
        .Where(body => body is not null);
}
