using FinalTermProject.Content.Scripts.Grid;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

// basically a context package for the card to do its shenanigans
public sealed record CardContext(PlayerComponent Player, GridComponent Grid, Point Direction)
{
    // false IF player left the level
    public bool OnFloor => Player.IsAttached;
}
