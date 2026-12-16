using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Cards;
using FinalTermProject.Content.Scripts.Combat;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Items;
using FinalTermProject.Content.Scripts.Player;
using FinalTermProject.Content.Scripts.UI;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoGrid;
using NeoGameLib.NeoMapping.DurableMap;

namespace FinalTermProject.Content.Scripts.Levels;

// builds the world of one floor
public class LevelManagerComponent : NeoComponent
{
    public const string SpawnTag = "spawn";


    public NeoGridComponent Grid { get; private set; }
    public PlayerComponent Player { get; private set; }
    public CameraFollowComponent Camera { get; private set; }
    public TurnManagerComponent Turn { get; private set; }
    
    private readonly string _floor;

    public LevelManagerComponent(string floor) : base()
    {
        _floor = floor;
    }

    public override void OnStart()
    {
        NeoMap map = NeoMap.Load(_floor);
        List<NeoObject> created = map.Build(ParentWorld);

        Grid = NeoGridComponent.FromMap(ParentWorld, map, created);
        Grid.OnEntered += (body, _, to) =>
        {
            if (!body.ParentObject.HasComponent<PlayerComponent>()) return;
            PickupComponent.Collect(Grid, to);
            CellEventComponent.Fire(Grid, to, body.ParentObject);
        };

        NeoObject spawn = created.Find(o => o.Tags.Contains(SpawnTag))
            ?? throw new InvalidOperationException($"map '{_floor}' has no cell tagged '{SpawnTag}'");

        // the camera follows AFTER the player has moved
        Player = ParentWorld
            .Instantiate("Player", new Transform(spawn.Transform.Position))
            .AddComponent<PlayerComponent>();
        Camera = ParentWorld
            .Instantiate("Camera", new Transform(spawn.Transform.Position))
            .AddComponent(new CameraFollowComponent() { Target = Player.ParentTransform });

        Turn = ParentObject.AddComponent(new TurnManagerComponent(Player, Grid));
        ParentObject.AddComponent<HudComponent>();
        ParentObject.AddComponent(new RecoverySpawnerComponent { Player = Player, Grid = Grid });
        ParentObject.AddComponent(new ThreatOverlayComponent { Player = Player });
        ParentObject.AddComponent<VfxComponent>();
        ParentObject.AddComponent(new IndicatorComponent { Player = Player });
    }
}
