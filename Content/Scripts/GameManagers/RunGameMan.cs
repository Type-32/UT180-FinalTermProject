using System;
using NeoGameLib.Common;

namespace FinalTermProject.Content.Scripts.GameManagers;

public class RunGameMan : NeoSingleton<RunGameMan>
{
    public const int StartingHp = 100;

    public Action OnChanged = () => { };

    public int Floor { get; private set; } = 1;
    public int MaxHp { get; private set; } = StartingHp;
    public int Hp { get; private set; } = StartingHp;
    public int Block { get; private set; }

    public bool IsDead => Hp <= 0;

    public void ResetRun()
    {
        Floor = 1;
        MaxHp = Hp = StartingHp;
        Block = 0;
        OnChanged?.Invoke();
    }

    public void SetFloor(int floor)
    {
        Floor = floor;
        OnChanged?.Invoke();
    }

    public void Heal(int amount)
    {
        Hp = Math.Min(MaxHp, Hp + amount);
        OnChanged?.Invoke();
    }

    public void LoseHp(int amount)
    {
        Hp = Math.Max(0, Hp - amount);
        OnChanged?.Invoke();
    }

    public void AddBlock(int amount)
    {
        Block += amount;
        OnChanged?.Invoke();
    }

    public void ClearBlock()
    {
        if (Block == 0) return;
        Block = 0;
        OnChanged?.Invoke();
    }
}
