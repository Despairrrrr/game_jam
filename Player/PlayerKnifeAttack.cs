using UnityEngine;

public sealed class PlayerKnifeAttack : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float range = 2f;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.V))
        {
            return;
        }

        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward,
            out RaycastHit hit, range))
        {
            if (hit.collider.TryGetComponent(out EnemyHealth enemy))
            {
                enemy.Kill();
            }
        }
    }
}
