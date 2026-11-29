using Microsoft.Xna.Framework.Input;
using NeoGameLib.NeoInput;

namespace FinalTermProject.Content.Scripts.Common;

// one input map for the whole game. the game is turn based and only one thing reads input at a time, so per-component maps would just be the same keys registered five times
public static class Controls
{
    public const string Up = "move.up";
    public const string Down = "move.down";
    public const string Left = "move.left";
    public const string Right = "move.right";
    public const string Confirm = "ui.confirm";
    public const string Cancel = "ui.cancel";
    public const string Pause = "ui.pause";
    public const string Fullscreen = "ui.fullscreen";
     public const string EndTurn = "turn.end";

    public static readonly string[] CardSlots = { "card.1", "card.2", "card.3", "card.4", "card.5", "card.6" };

    // temporary, removed in phase 8
    public const string DebugWin = "debug.win";
    public const string DebugLose = "debug.lose";

    public static NeoInputMap Map { get; private set; }

    public static void Init()
    {
        if (Map is not null) return;

        Map = new NeoInputMap();
        Map.AddDigital(Up, Keys.W, Keys.Up);
        Map.AddDigital(Down, Keys.S, Keys.Down);
        Map.AddDigital(Left, Keys.A, Keys.Left);
        Map.AddDigital(Right, Keys.D, Keys.Right);
        
        Map.AddDigital(Confirm, Keys.Enter, Keys.Space);
        Map.AddDigital(Cancel, Keys.Q);
        Map.AddMouseButton(Cancel, MouseButtons.Right);
        
        Map.AddDigital(EndTurn, Keys.E);
        Keys[] numbers = { Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6 };
        Keys[] numpad = { Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4, Keys.NumPad5, Keys.NumPad6 };
        for (int i = 0; i < CardSlots.Length; i++) Map.AddDigital(CardSlots[i], numbers[i], numpad[i]);
        
        Map.AddDigital(Pause, Keys.Escape);
        Map.AddDigital(Fullscreen, Keys.F11);
        Map.AddDigital(DebugWin, Keys.F1);
        Map.AddDigital(DebugLose, Keys.F2);
        Map.Subscribe();
    }

    public static bool Pressed(string action) => Map.IsPressed(action);
}
