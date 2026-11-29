using System;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Grid;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Player;

public class PlayerComponent : NeoComponent
{
    private NeoSpriteRenderer _renderer;

    public GridBodyComponent Body { get; private set; }

    public override void OnAwake()
    {
        _renderer = ParentObject.AddComponent(new NeoSpriteRenderer(RenderBus, Assets.Load<Texture2D>("Sprites/Characters/player_kitty_base")) { Depth = Depths.Actor });
        Body = ParentObject.AddComponent<GridBodyComponent>();
    }

    public override void OnUpdate(GameTime gameTime)
    {
        if (!FinalProject.Singleton.Paused) ReadMovement();
    }

    private void ReadMovement()
    {
        Point step = Point.Zero;
        if (Controls.Pressed(Controls.Up)) step.Y = -1;
        else if (Controls.Pressed(Controls.Down)) step.Y = 1;
        else if (Controls.Pressed(Controls.Left)) step.X = -1;
        else if (Controls.Pressed(Controls.Right)) step.X = 1;
        if (step == Point.Zero) return;

        Step(step);
    }

    public bool Step(Point direction)
    {
        FaceTowards(direction.X);
        return Body.TryStep(direction);
    }

    // the kitty sheet faces right by default
    private void FaceTowards(int dx)
    {
        if (dx == 0) return;

        Vector2 scale = ParentTransform.Scale;
        scale.X = dx > 0 ? MathF.Abs(scale.X) : -MathF.Abs(scale.X);
        ParentTransform.Scale = scale;
    }
}
