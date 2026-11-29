using System;
using FinalTermProject.Content.Scripts.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Player;

public class PlayerComponent : NeoComponent
{
    public const int CellSize = 48;

    private NeoSpriteRenderer _renderer;
    private Vector2 _target; // move pos target for the kitty as lerp target

    public float MoveSnappiness { get; set; } = 18f;

    public override void OnAwake()
    {
        _renderer = ParentObject.AddComponent(new NeoSpriteRenderer(RenderBus, Assets.Load<Texture2D>("Sprites/Characters/player_kitty_base")) { Depth = Depths.Actor });
        _target = ParentTransform.Position;
    }

    public override void OnUpdate(GameTime gameTime)
    {
        if (!FinalProject.Singleton.Paused) ReadMovement();

        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;
        ParentTransform.Position = Vector2.Lerp(ParentTransform.Position, _target, 1f - MathF.Exp(-MoveSnappiness * dt));
    }

    private void ReadMovement()
    {
        Point step = Point.Zero;
        if (Controls.Pressed(Controls.Up)) step.Y = -1;
        else if (Controls.Pressed(Controls.Down)) step.Y = 1;
        else if (Controls.Pressed(Controls.Left)) step.X = -1;
        else if (Controls.Pressed(Controls.Right)) step.X = 1;
        if (step == Point.Zero) return;

        _target += step.ToVector2() * CellSize;
        FaceTowards(step.X);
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
