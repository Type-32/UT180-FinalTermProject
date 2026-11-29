using FinalTermProject.Content.Scripts.GameManagers;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

// block enemy damage
public sealed record BlockEffect(int Amount) : ICardEffect
{
    public void Apply(CardContext ctx) => RunGameMan.Singleton.AddBlock(Amount);
}
