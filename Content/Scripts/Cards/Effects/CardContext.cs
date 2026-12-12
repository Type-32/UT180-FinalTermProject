using NeoGameLib.NeoGrid;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

// basically a context package for the card to do its shenanigans
public sealed record CardContext(PlayerComponent Player, NeoGridComponent Grid, Point Direction)
{
    // false IF player left the level
    public bool OnFloor => Player.IsAttached;
}
