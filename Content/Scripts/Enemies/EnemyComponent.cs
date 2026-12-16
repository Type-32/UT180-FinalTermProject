using FinalTermProject.Content.Scripts.GameManagers;
using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Combat;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Items;
using NeoGameLib.NeoGrid;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Enemies;

public class EnemyComponent : NeoComponent
{
    public sealed record Stats(string Texture, int Hp, int Damage, int Range, Color Splat, int Gold);

    public static readonly IReadOnlyDictionary<EnemyKind, Stats> KindStats = new Dictionary<EnemyKind, Stats>
    {
        [EnemyKind.Slime] = new("Sprites/Characters/slime", Hp: 20, Damage: 8, Range: 5, Splat: Palette.Green, Gold: 6),
        [EnemyKind.Spitter] = new("Sprites/Characters/spitter", Hp: 12, Damage: 6, Range: 4, Splat: Palette.Mauve, Gold: 4),
    };

    public EnemyKind Kind { get; }
    public Stats Stat => KindStats[Kind];

    public NeoGridBody Body { get; private set; }
    public HealthComponent Health { get; private set; }
    public EnemyBrainComponent Brain { get; private set; }
    public SquashAnimComponent Anim { get; private set; }

    public bool IsAlive => IsAttached && !Health.IsDead;

    public EnemyComponent(EnemyKind kind) : base()
    {
        Kind = kind;
    }

    public override void OnAwake()
    {
        ParentObject.AddComponent(new NeoSpriteRenderer(RenderBus, Assets.Load<Texture2D>(Stat.Texture)) { Depth = Depths.Actor });
        Body = ParentObject.AddComponent<NeoGridBody>();
        Health = ParentObject.AddComponent(new HealthComponent(Stat.Hp) { OnDeath = Die, OnDamaged = _ => Anim.Punch() });
        
        Anim = ParentObject.AddComponent(Kind == EnemyKind.Slime
            ? new SquashAnimComponent { Breathe = 0.08f, BreatheSpeed = 4f, HopHeight = 12f, FeetBelowCenter = 16f } // wobbly slimes yay
            : new SquashAnimComponent { Breathe = 0.03f, BreatheSpeed = 2f, HopHeight = 0f, FeetBelowCenter = 20f });
        Brain = Kind switch
        {
            EnemyKind.Slime => ParentObject.AddComponent(new SlimeBrainComponent { Enemy = this }),
            EnemyKind.Spitter => ParentObject.AddComponent(new SpitterBrainComponent { Enemy = this }),
            _ => throw new ArgumentOutOfRangeException(nameof(Kind), Kind, "no brain for this enemy kind")
        };
    }

    // returns true if player did something that triggers take turn
    public bool TakeTurn(PlayerComponent player) => IsAlive && Brain.TakeTurn(player);

    private void Die()
    {
        NeoGridComponent grid = Body.Grid;
        Point cell = Body.Cell;
        AudioGameMan.Singleton.Play("enemy_death");
        Body.Leave();
        
        if (grid is not null) 
            PickupComponent.Drop(grid, cell, PickupKind.Gold, Stat.Gold);
        
        VfxComponent vfx = VfxComponent.Of(ParentWorld);
        vfx?.Burst(ParentTransform.Position, Stat.Splat, count: 24, speed: 170f, size: 4f, life: 0.6f);
        vfx?.Burst(ParentTransform.Position, Color.White, count: 6, speed: 90f, size: 2f);
        ParentObject.DestroyToQueue();
    }
}
