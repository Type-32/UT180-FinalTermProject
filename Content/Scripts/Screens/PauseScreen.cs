using FinalTermProject.Content.Scripts.Common;
using NeoGameLib.NeoUI.Elements;

namespace FinalTermProject.Content.Scripts.Screens;

public static class PauseScreen
{
    private static NeoCanvas _canvas;

    public static bool Active { get; private set; }

    public static void Show()
    {
        if (Active) return;

        _canvas ??= Build();
        _canvas.Subscribe();
        Active = true;
    }

    public static void Hide()
    {
        if (!Active) return;

        _canvas.Unsubscribe();
        Active = false;
    }

    public static void Toggle()
    {
        if (Active) Hide();
        else Show();
    }

    private static NeoCanvas Build()
    {
        NeoCanvas canvas = ScreenUi.Canvas(order: 20); // over the hud and the hand
        canvas.Children.Add(ScreenUi.Backdrop(Palette.Crust * 0.88f));
        canvas.Children.Add(ScreenUi.Title("Paused", Palette.Lavender, 0.3f));
        canvas.Children.Add(ScreenUi.Menu(0.45f,
            ScreenUi.Button("Resume", Hide),
            ScreenUi.Button("Quit to Menu", () => FinalProject.Singleton.ShowMenu())));
        canvas.Children.Add(ScreenUi.Text("Esc - resume", Palette.Surface2, 0.93f));
        return canvas;
    }
}
