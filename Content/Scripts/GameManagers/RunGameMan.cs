using System;
using NeoGameLib.Common;

namespace FinalTermProject.Content.Scripts.GameManagers;

// everything that belongs to one run and has to survive a floor change, since every floor is its own world that gets destroyed on unload
public class RunGameMan : NeoSingleton<RunGameMan>
{
    public const int StartingHp = 100;

    public Action OnChanged = () => { };

    public int Floor { get; private set; } = 1;
    public int MaxHp { get; private set; } = StartingHp;
    public int Hp { get; private set; } = StartingHp;

    public bool IsDead => Hp <= 0;

    public void ResetRun()
    {
        Floor = 1;
        MaxHp = Hp = StartingHp;
        OnChanged?.Invoke();
    }

    public void SetFloor(int floor)
    {
        Floor = floor;
        OnChanged?.Invoke();
    }
}
