using UnityEngine;

public sealed class FloatingMovement : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.3f;
    [SerializeField] private float frequency = 1f;

    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = startPosition + Vector3.up * offset;
    }
}
