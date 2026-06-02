using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public sealed class ExplodeOnDeath : MonoBehaviour
{
    [SerializeField] private float explosionRadius = 4f;
    [SerializeField] private LayerMask obstacleLayer;

    private void Awake()
    {
        GetComponent<EnemyHealth>().Died += OnDied;
    }

    private void OnDied(EnemyHealth _)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, obstacleLayer);

        for (int i = 0; i < hits.Length; i++)
        {
            Destroy(hits[i].gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
