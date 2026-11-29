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
    private Vector2 _target; // where the kitty is going. the sprite eases towards it so a step reads as a hop instead of a teleport

    public float MoveSnappiness { get; set; } = 18f;

    public override void OnAwake()
    {
        _renderer = ParentObject.AddComponent(new NeoSpriteRenderer(RenderBus, Assets.Load<Texture2D>("Sprites/Characters/player_kitty_base")));
        _target = ParentTransform.Position;
    }

    public override void OnUpdate(GameTime gameTime)
    {
        if (!FinalProject.Singleton.Paused) ReadMovement();

        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;
        ParentTransform.Position = Vector2.Lerp(ParentTransform.Position, _target, 1f - MathF.Exp(-MoveSnappiness * dt));
    }

    // phase 1 only: free stepping with the arrow keys. cards take over movement in phase 3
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

    // the kitty sheet faces right, so facing left is a negative x scale
    private void FaceTowards(int dx)
    {
        if (dx == 0) return;

        Vector2 scale = ParentTransform.Scale;
        scale.X = dx > 0 ? MathF.Abs(scale.X) : -MathF.Abs(scale.X);
        ParentTransform.Scale = scale;
    }
}
