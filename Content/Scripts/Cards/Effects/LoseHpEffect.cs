using FinalTermProject.Content.Scripts.GameManagers;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

public sealed record LoseHpEffect(int Amount) : ICardEffect
{
    public void Apply(CardContext ctx) => RunGameMan.Singleton.LoseHp(Amount);
}
