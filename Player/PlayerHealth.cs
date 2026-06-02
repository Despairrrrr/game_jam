using System;
using UnityEngine;

public sealed class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 3;

    public int MaxHp => maxHp;
    public int CurrentHp { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<int> HpChanged;
    public event Action Died;

    private void Awake()
    {
        ResetToFull();
    }

    public void ResetToFull()
    {
        IsDead = false;
        CurrentHp = Mathf.Max(1, maxHp);
        HpChanged?.Invoke(CurrentHp);
    }

    public bool TakeDamage(int amount)
    {
        if (IsDead)
        {
            return false;
        }

        if (amount <= 0)
        {
            return false;
        }

        CurrentHp = Mathf.Max(0, CurrentHp - amount);
        HpChanged?.Invoke(CurrentHp);

        if (CurrentHp <= 0)
        {
            IsDead = true;
            Died?.Invoke();
        }

        return true;
    }
}
