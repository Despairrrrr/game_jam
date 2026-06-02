using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public sealed class EnemyDrop : MonoBehaviour
{
    [SerializeField] private CardType cardToDrop;

    private PlayerInventory playerInventory;

    private void Awake()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        GetComponent<EnemyHealth>().Died += OnDied;
    }

    private void OnDied(EnemyHealth _)
    {
        if (playerInventory != null)
        {
            playerInventory.AddOrReplaceFirst(cardToDrop);
        }
    }
}
