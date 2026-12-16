using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FinalTermProject.Content.Scripts.Cards;
using FinalTermProject.Content.Scripts.Enemies;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Items;
using FinalTermProject.Content.Scripts.Levels;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoGrid;

namespace FinalTermProject.Content.Scripts.Common;

// command-line test driver, so a floor can be checked without anyone touching the keyboard:
//   --floor N        start on floor N instead of the menu
//   --moves UULRD    raw steps fed straight to the player, skipping cards (U/D/L/R)
//   --plays "1R 3 3 E"  card input: "1R" plays hand card 1 aimed right, "3" picks card 3 (picking it again plays an unaimed card), "E" ends the turn, "Z" empties your energy,
//                    "K" gives you a key, "P" presses escape (pause toggle)
//   --hover N        pretend the mouse is over hand card N (for screenshots)
//   --shot out.png   after everything settles, save the frame as a png and quit
//   --windowed       stay in the 960x540 window instead of going fullscreen
//   --window 1920x1080  windowed at that size instead (to see the ui at 2x)
//   --seed N         fixed shuffle, so --plays hits the same hand every run
//   --hp N / --energy N   start the floor with that much HP / energy
//   --at X,Y         start the floor standing on that cell
//   --settle N       frames to wait before --shot (default 45; small numbers catch effects mid-air)
// moves run before plays. every command prints a line to stdout
public static class DevScript
{
    private const int FramesPerStep = 10;
    private static int SettleFrames = 45;

    private static readonly Queue<string> _commands = new();
    private static int _wait;
    private static bool _shotQueued, _printedHand;
    private static int _settle;

    public static int? Floor { get; private set; }
    public static int? Hover { get; private set; }
    public static string ShotPath { get; private set; }
    public static bool Windowed { get; private set; }
    public static Point? WindowSize { get; private set; }
    public static int? Seed { get; private set; }
    private static int? _hp, _energy;
    private static Point? _at;
    public static bool Active { get; private set; }

    public static void Parse(string[] args)
    {
        List<string> moves = new(), plays = new();
        for (int i = 0; i < args.Length; i++)
        {
            string value = i + 1 < args.Length ? args[i + 1] : "";
            switch (args[i])
            {
                case "--floor" when int.TryParse(value, out int floor): Floor = floor; i++; break;
                case "--moves": moves.AddRange(value.ToUpperInvariant().Select(c => "M" + c)); i++; break;
                case "--plays": plays.AddRange(value.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries)); i++; break;
                case "--hover" when int.TryParse(value, out int hover): Hover = hover - 1; i++; break;
                case "--shot": ShotPath = Path.GetFullPath(value); i++; break;
                case "--windowed": Windowed = true; break;
                case "--window" when value.Split('x') is [var w, var h] && int.TryParse(w, out int width) && int.TryParse(h, out int height):
                    Windowed = true; WindowSize = new Point(width, height); i++; break;
                case "--seed" when int.TryParse(value, out int seed): Seed = seed; i++; break;
                case "--settle" when int.TryParse(value, out int settle): SettleFrames = settle; i++; break;
                case "--hp" when int.TryParse(value, out int hp): _hp = hp; i++; break;
                case "--at" when value.Split(',') is [var x, var y] && int.TryParse(x, out int ax) && int.TryParse(y, out int ay): _at = new Point(ax, ay); i++; break;
                case "--energy" when int.TryParse(value, out int energy): _energy = energy; i++; break;
            }
        }

        foreach (string command in moves.Concat(plays)) _commands.Enqueue(command);
        Active = Floor is not null || ShotPath is not null || _commands.Count > 0 || Hover is not null;
    }

    // called every update by the game, after it's entered the start floor
    public static void Update(FinalProject game)
    {
        if (!Active || _shotQueued) return;
        if (_wait-- > 0) return;

        // the floor builds on its first tick, so the player and hand show up a frame after the world loads
        TurnManagerComponent turn = Find<TurnManagerComponent>(game);
        if (turn is not { HasRanOnStart: true }) turn = null;
        if (turn is null && (_commands.Count > 0 || (Floor is not null && !_printedHand))) return;

        if (turn is not null && !_printedHand)
        {
            _printedHand = true;
            RunGameMan run = RunGameMan.Singleton;
            if (_hp is { } hp) run.LoseHp(run.Hp - hp);
            if (_energy is { } energy) run.SpendEnergy(run.Energy - energy);
            if (_at is { } at && Find<PlayerComponent>(game) is { } p)
            {
                if (!p.Body.Teleport(at)) Console.WriteLine($"--at {at.X},{at.Y}: can't stand there");
                game.WorldManager.LoadedWorlds.First().FindComponent<CameraFollowComponent>()?.Snap();
            }
            Console.WriteLine($"start: {State(game)}");
        }

        if (turn is { EnemiesActing: true }) return; // let the enemy turn play out like a player would have to

        if (_commands.TryDequeue(out string command))
        {
            Run(game, turn, command);
            _wait = FramesPerStep;
            return;
        }

        if (ShotPath is null) return;
        _shotQueued = true;
        _settle = SettleFrames;
    }

    private static void Run(FinalProject game, TurnManagerComponent turn, string command)
    {
        if (command[0] == 'M')
        {
            PlayerComponent player = Find<PlayerComponent>(game);
            Point from = player.Body.Cell;
            bool moved = player.Step(DirectionOf(command[1]));
            Console.WriteLine($"step {command[1]}: ({from.X},{from.Y}) {(moved ? "moved" : "blocked")}, {State(game)}");
            return;
        }

        if (command == "Z")
        {
            RunGameMan.Singleton.SpendEnergy(RunGameMan.Singleton.Energy);
            Console.WriteLine($"drain energy: {State(game)}");
            return;
        }

        if (command == "K")
        {
            RunGameMan.Singleton.AddKey();
            Console.WriteLine($"give key: {State(game)}");
            return;
        }

        if (command == "P")
        {
            Screens.PauseScreen.Toggle();
            Console.WriteLine($"pause: {(Screens.PauseScreen.Active ? "up" : "down")}, {State(game)}");
            return;
        }

        if (command == "E")
        {
            turn.EndTurn();
            Console.WriteLine($"end turn: {State(game)}");
            return;
        }

        if (!int.TryParse(command.TrimEnd('U', 'D', 'L', 'R'), out int slot))
        {
            Console.WriteLine($"{command}: skipped (not a play)");
            return;
        }

        int index = slot - 1;
        string card = index < DeckGameMan.Singleton.Hand.Count ? DeckGameMan.Singleton.Hand[index].Id : "nothing";
        char aim = command[^1];
        if (char.IsLetter(aim))
        {
            bool played = turn.TryPlay(index, DirectionOf(aim));
            Console.WriteLine($"play {command} ({card}): {(played ? "played" : "refused")}, {State(game)}");
        }
        else
        {
            turn.Select(index);
            Console.WriteLine($"pick {command} ({card}): selected {turn.Selected?.ToString() ?? "none"}, {State(game)}");
        }
    }

    private static Point DirectionOf(char c) => c switch
    {
        'U' => new Point(0, -1), 'D' => new Point(0, 1), 'L' => new Point(-1, 0), 'R' => new Point(1, 0), _ => Point.Zero
    };

    private static string State(FinalProject game)
    {
        DeckGameMan deck = DeckGameMan.Singleton;
        RunGameMan run = RunGameMan.Singleton;
        PlayerComponent player = Find<PlayerComponent>(game);
        string at = player is null ? "gone" : $"({player.Body.Cell.X},{player.Body.Cell.Y})";
        return $"floor {run.Floor}, player {at}, hp {run.Hp} block {run.Block} energy {run.Energy} gold {run.Gold} keys {run.Keys}, hand [{string.Join(" ", deck.Hand)}], draw {deck.DrawPile.Count} discard {deck.DiscardPile.Count}, enemies [{Enemies(game)}], packets [{Packets(game)}], loot [{Loot(game)}]";
    }

    private static string Packets(FinalProject game)
    {
        List<string> cells = new();
        foreach (NeoWorld world in game.WorldManager.LoadedWorlds)
        {
            NeoGridComponent grid = NeoGridComponent.Of(world);
            RecoverySpawnerComponent spawner = world.FindComponent<RecoverySpawnerComponent>();
            if (grid is null || spawner is null) continue;
            foreach (NeoObject packet in spawner.Packets())
            {
                Point cell = grid.WorldToCell(packet.Transform.Position);
                cells.Add($"({cell.X},{cell.Y})");
            }
        }
        return string.Join(" ", cells);
    }

    // "5@(3,4)" for every pickup lying on the floor
    private static string Loot(FinalProject game)
    {
        List<string> piles = new();
        foreach (NeoWorld world in game.WorldManager.LoadedWorlds)
        {
            NeoGridComponent grid = NeoGridComponent.Of(world);
            if (grid is null) continue;
            foreach (PickupComponent pickup in PickupComponent.All(world))
            {
                Point cell = grid.WorldToCell(pickup.ParentTransform.Position);
                piles.Add($"{pickup.Kind} {pickup.Amount}@({cell.X},{cell.Y})");
            }
        }
        return string.Join(" ", piles);
    }

    // "Slime 20 (5,3) chase" for every living enemy on the floor
    private static string Enemies(FinalProject game)
    {
        List<string> lines = new();
        foreach (NeoWorld world in game.WorldManager.LoadedWorlds)
        {
            foreach (EnemyComponent enemy in world.FindComponents<EnemyComponent>())
            {
                if (!enemy.IsAlive) continue;
                string state = enemy.Brain is SlimeBrainComponent slime ? " " + slime.State : "";
                lines.Add($"{enemy.Kind} {enemy.Health.Hp} ({enemy.Body.Cell.X},{enemy.Body.Cell.Y}){state}");
            }
        }
        return string.Join(", ", lines);
    }

    // called from OnDrawUI: the world and canvases are in the back buffer by then
    public static void Draw(FinalProject game)
    {
        if (!_shotQueued || _settle-- > 0) return;

        GraphicsDevice device = game.GraphicsDevice;
        int w = device.PresentationParameters.BackBufferWidth, h = device.PresentationParameters.BackBufferHeight;
        Color[] pixels = new Color[w * h];
        device.GetBackBufferData(pixels);
        using (Texture2D frame = new(device, w, h))
        {
            frame.SetData(pixels);
            Directory.CreateDirectory(Path.GetDirectoryName(ShotPath)!);
            using FileStream file = File.Create(ShotPath);
            frame.SaveAsPng(file, w, h);
        }

        Console.WriteLine($"shot {ShotPath}: {State(game)}, end screen {(Screens.EndScreen.Active ? "up" : "down")}");
        game.Exit();
    }

    private static T Find<T>(FinalProject game) where T : NeoComponent
    {
        foreach (NeoWorld world in game.WorldManager.LoadedWorlds)
            if (world.FindComponent<T>() is { } found) return found;
        return null;
    }
}
