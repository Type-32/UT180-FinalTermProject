namespace FinalTermProject.Content.Scripts.Cards.Effects;

// example json format: `{ "type": "MoveEffect", "properties": { ... } }`
public interface ICardEffect
{
    // true IF card ability needs aim dir
    bool NeedsDirection => false;

    bool CanPlay(CardContext ctx) => true;

    void Apply(CardContext ctx);
}
