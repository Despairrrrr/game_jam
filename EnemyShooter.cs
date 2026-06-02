using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public sealed class EnemyShooter : MonoBehaviour
{
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private float range = 15f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform shootPoint;

    private Transform player;
    private float lastFireTime;

    private void Awake()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (player == null || projectilePrefab == null)
        {
            return;
        }

        if (Time.time < lastFireTime + fireRate)
        {
            return;
        }

        Vector3 direction = player.position - transform.position;
        float distance = direction.magnitude;

        if (distance > range)
        {
            return;
        }

        Transform spawn = shootPoint != null ? shootPoint : transform;

        GameObject projectile = Instantiate(projectilePrefab, spawn.position,
            Quaternion.LookRotation(direction.normalized));

        lastFireTime = Time.time;
    }
}
