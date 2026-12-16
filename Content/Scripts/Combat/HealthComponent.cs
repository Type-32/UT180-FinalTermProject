using FinalTermProject.Content.Scripts.GameManagers;
using System;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Combat;

// thank you past me
public class HealthComponent : NeoComponent
{
    private const float FlashTime = 0.15f;

    private NeoSpriteRenderer _sprite;
    private float _flash;

    public int MaxHp { get; }
    public int Hp { get; private set; }
    public bool IsDead => Hp <= 0;

    public Action OnDeath;
    public Action<int> OnDamaged;

    public HealthComponent(int maxHp) : base()
    {
        MaxHp = Hp = maxHp;
    }

    public override void OnStart()
    {
        _sprite = ParentObject.GetComponent<NeoSpriteRenderer>();
    }

    public void Damage(int amount)
    {
        if (IsDead || amount <= 0) return;

        Hp = Math.Max(0, Hp - amount);
        _flash = FlashTime;

        VfxComponent vfx = VfxComponent.Of(ParentWorld);
        vfx?.Burst(ParentTransform.Position, Color.White, count: 8, speed: 140f);
        vfx?.Text(ParentTransform.Position, $"-{amount}", Palette.Yellow);
        OnDamaged?.Invoke(amount);
        if (!IsDead) AudioGameMan.Singleton.Play("enemy_hit");

        if (IsDead) OnDeath?.Invoke();
    }

    public override void OnUpdate(GameTime gameTime)
    {
        if (_sprite is null) return;
        _flash -= (float) gameTime.ElapsedGameTime.TotalSeconds;
        _sprite.Color = _flash > 0f ? Palette.Red : Color.White;
    }
}
