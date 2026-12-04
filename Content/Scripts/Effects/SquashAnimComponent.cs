using System;
using FinalTermProject.Content.Scripts.Grid;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Effects;

// procedural squash and stretch
public class SquashAnimComponent : NeoComponent
{
    private NeoSpriteRenderer _sprite;
    private GridBodyComponent _body;
    private float _time, _punch, _wasMoving;

    public float Breathe { get; init; } = 0.05f;
    public float BreatheSpeed { get; init; } = 3.5f;
    public float HopHeight { get; init; } = 8f;
    public float FeetBelowCenter { get; init; }

    public override void OnStart()
    {
        _sprite = ParentObject.GetComponent<NeoSpriteRenderer>();
        ParentObject.TryGetComponent(out _body);
        _time = Random.Shared.NextSingle() * 10f;
    }

    public void Punch(float amount = 1f) => _punch = MathF.Max(_punch, amount);

    public override void OnUpdate(GameTime gameTime)
    {
        if (_sprite?.Texture is null) return;
        
        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;
        _time += dt;
        _punch = MathF.Max(0f, _punch - dt * 5f);

        float moving = 0f;
        
        if (_body is not null && _body.IsAttached)
        {
            Vector2 left = _body.Grid.CellToWorld(_body.Cell) - ParentTransform.Position;
            moving = Math.Clamp(left.Length() / _body.Grid.CellSize.X, 0f, 1f);
        }
        if (_wasMoving > 0.15f && moving <= 0.05f) Punch(0.6f); // landing
        
        _wasMoving = moving;

        float hop = MathF.Sin(moving * MathF.PI) * HopHeight;
        float stretch = 1f + MathF.Sin(_time * BreatheSpeed) * Breathe + moving * 0.15f - _punch * 0.3f;
        float squash = 1f / stretch; // keep the volume, wider when flatter

        Vector2 scale = ParentTransform.Scale;
        ParentTransform.Scale = new Vector2(MathF.Sign(scale.X == 0 ? 1 : scale.X) * squash, stretch);

        // anchor so the feet land at `center + FeetBelowCenter - hop` regardless of the hiehgt stretch
        float height = _sprite.SourceRectangle?.Height ?? _sprite.Texture.Height;
        float feet = (FeetBelowCenter > 0 ? FeetBelowCenter : height / 2f) - hop;
        _sprite.Anchor = new Vector2(0.5f, 1f - feet / (height * stretch));
    }
}
