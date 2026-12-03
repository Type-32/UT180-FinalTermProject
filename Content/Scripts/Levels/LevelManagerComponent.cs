using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Cards;
using FinalTermProject.Content.Scripts.Combat;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Grid;
using FinalTermProject.Content.Scripts.Player;
using FinalTermProject.Content.Scripts.UI;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableMap;

namespace FinalTermProject.Content.Scripts.Levels;

// builds the world of one floor
public class LevelManagerComponent : NeoComponent
{
    public const string SpawnTag = "spawn";


    public GridComponent Grid { get; private set; }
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

        Grid = ParentObject.AddComponent<GridComponent>();
        Grid.Build(map, created);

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
