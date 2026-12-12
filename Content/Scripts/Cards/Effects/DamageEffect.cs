using System.Collections.Generic;
using System.Linq;
using FinalTermProject.Content.Scripts.Combat;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using NeoGameLib.NeoGrid;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

public sealed record DamageEffect(int Amount, CardArea Area = CardArea.Front, int Range = 1) : ICardEffect
{
    public bool NeedsDirection => Area != CardArea.Around;

    public void Apply(CardContext ctx)
    {
        VfxComponent vfx = VfxComponent.Of(ctx.Player.ParentWorld);
        foreach (Point cell in Cells(ctx)) vfx?.Mark(ctx.Grid.CellToWorld(cell), "cross", Palette.Red);
        ctx.Player.Anim.Punch(0.5f);

        foreach (NeoGridBody target in Targets(ctx).ToList())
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
            foreach (Point side in NeoGridMath.Around(from))
            {
                if (!ctx.Grid.IsBlocked(side)) 
                    yield return side;
            }
            yield break;
        }

        foreach (Point cell in NeoGridMath.Line(from, ctx.Direction, Range))
        {
            if (ctx.Grid.IsBlocked(cell)) 
                yield break;
            
            yield return cell;
            if (Area == CardArea.Line && ctx.Grid.GetOccupant(cell) is not null) 
                yield break;
        }
    }

    public IEnumerable<NeoGridBody> Targets(CardContext ctx) => Cells(ctx)
        .Select(cell => ctx.Grid.GetOccupant(cell))
        .Where(body => body is not null);
}
