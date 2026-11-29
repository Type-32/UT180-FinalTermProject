namespace FinalTermProject.Content.Scripts.Cards.Effects;

// AoE of DamageEffect
public enum CardArea
{
    Front, // every cell in front of the player char, out to Range
    Line, // the first thing in front, out to Range
    Around // the 4 cells next to the player w/o aiming
}
