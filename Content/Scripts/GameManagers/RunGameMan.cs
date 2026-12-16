using System;
using NeoGameLib.Common;

namespace FinalTermProject.Content.Scripts.GameManagers;

public class RunGameMan : NeoSingleton<RunGameMan>
{
    public const int StartingHp = 100;
    public const int StartingEnergy = 7;
    public const int ReshuffleEnergyCost = 1;
    public const int ReshuffleHpCost = 5;
    public const int EnergyPerTurn = 1;

    public Action OnChanged = () => { };

    public int Floor { get; private set; } = 1;
    public int MaxHp { get; private set; } = StartingHp;
    public int Hp { get; private set; } = StartingHp;
    public int Block { get; private set; }
    public int MaxEnergy { get; private set; } = StartingEnergy;
    public int Energy { get; private set; } = StartingEnergy;
    public int Gold { get; private set; }
    public int Keys { get; private set; }

    public bool IsDead => Hp <= 0;

    public void ResetRun()
    {
        Floor = 1;
        MaxHp = Hp = StartingHp;
        Block = 0;
        MaxEnergy = Energy = StartingEnergy;
        Gold = Keys = 0;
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
    
    public void TakeHit(int amount)
    {
        int blocked = Math.Min(Block, amount);
        Block -= blocked;
        LoseHp(amount - blocked);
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

    public bool CanAfford(int cost) => cost <= Energy;

    public void SpendEnergy(int cost)
    {
        Energy = Math.Max(0, Energy - cost);
        OnChanged?.Invoke();
    }

    public void RecoverEnergy(int? amount = null)
    {
        Energy = Math.Min(MaxEnergy, Energy + (amount ?? MaxEnergy));
        OnChanged?.Invoke();
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        OnChanged?.Invoke();
    }

    public void AddKey(int amount = 1)
    {
        Keys += amount;
        OnChanged?.Invoke();
    }

    public void UseKey()
    {
        if (Keys == 0) return;
        Keys--;
        OnChanged?.Invoke();
    }

    public void PayForReshuffle()
    {
        if (Energy >= ReshuffleEnergyCost) SpendEnergy(ReshuffleEnergyCost);
        else LoseHp(ReshuffleHpCost);
    }
}
