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
        Map.AddDigital(Pause, Keys.Escape);
        Map.AddDigital(Fullscreen, Keys.F11);
        Map.AddDigital(DebugWin, Keys.F1);
        Map.AddDigital(DebugLose, Keys.F2);
        Map.Subscribe();
    }

    public static bool Pressed(string action) => Map.IsPressed(action);
}
