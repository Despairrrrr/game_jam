using System;
using UnityEngine;

public sealed class EnemyHealth : MonoBehaviour
{
    public bool IsDead { get; private set; }
    public event Action<EnemyHealth> Died;

    public void Kill()
    {
        if (IsDead) return;
        IsDead = true;
        Died?.Invoke(this);
        // здесь: анимация смерти / disable collider / drop / destroy
        Destroy(gameObject);
    }
}
