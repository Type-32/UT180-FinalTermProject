using FinalTermProject.Content.Scripts.GameManagers;
using System;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Items;
using NeoGameLib.NeoGrid;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Player;

public class PlayerComponent : NeoComponent
{
    private const float FlashTime = 0.15f;

    private NeoSpriteRenderer _renderer;
    private float _flash;

    public NeoGridBody Body { get; private set; }

    public override void OnAwake()
    {
        _renderer = ParentObject.AddComponent(new NeoSpriteRenderer(RenderBus, Assets.Load<Texture2D>("Sprites/Characters/player_kitty_base")) { Depth = Depths.Actor });
        Body = ParentObject.AddComponent<NeoGridBody>();
        Anim = ParentObject.AddComponent(new SquashAnimComponent { Breathe = 0.025f, BreatheSpeed = 2.5f, HopHeight = 10f });
    }

    public SquashAnimComponent Anim { get; private set; }

    // reduce hp and how much of the damage is deflected by the block
    public void Hurt(int damage, int blocked)
    {
        VfxComponent vfx = VfxComponent.Of(ParentWorld);
        Anim.Punch();
        if (damage > 0)
        {
            Flash();
            vfx?.Burst(ParentTransform.Position, Palette.Red, count: 12);
            vfx?.Text(ParentTransform.Position, $"-{damage}", Palette.Red);
            vfx?.Shake(6f);
            AudioGameMan.Singleton.Play("player_hurt");
        }
        if (blocked > 0)
        {
            vfx?.Icons(ParentTransform.Position + new Vector2(0, -10), "shield", Palette.Sapphire, count: 1);
            
            if (damage == 0)
            {
                vfx?.Text(ParentTransform.Position, "blocked", Palette.Sapphire);
                AudioGameMan.Singleton.Play("block");
            }
        }
    }

    // flash red briefly when an enemy hits
    public void Flash() => _flash = FlashTime;

    public override void OnUpdate(GameTime gameTime)
    {
        _flash -= (float) gameTime.ElapsedGameTime.TotalSeconds;
        _renderer.Color = _flash > 0f ? Palette.Red : Color.White;
    }

    public bool Step(Point direction)
    {
        Face(direction.X);
        Vector2 feet = ParentTransform.Position + new Vector2(0, 20);
        
        if (Body.Grid is { } grid) LockedDoorComponent.TryUnlock(grid, Body.Cell + direction);
        if (!Body.TryStep(direction)) return false;
        if (!IsAttached) return true;
        
        AudioGameMan.Singleton.Play("step", 0.8f, pitchJitter: 0.12f);
        VfxComponent.Of(ParentWorld)?.Dust(feet);
        
        return true;
    }

    // the kitty sheet faces right by default
    public void Face(int dx)
    {
        if (dx == 0) return;

        Vector2 scale = ParentTransform.Scale;
        scale.X = dx > 0 ? MathF.Abs(scale.X) : -MathF.Abs(scale.X);
        ParentTransform.Scale = scale;
    }
}
