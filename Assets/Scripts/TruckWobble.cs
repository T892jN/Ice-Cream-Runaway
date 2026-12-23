using UnityEngine;

public class TruckWobble : MonoBehaviour
{
    [Header("Wobble Settings")]
    [Tooltip("Overall intensity of the wobble motion.")]
    public float strength = 0.1f;

    [Tooltip("Speed of the wobble oscillation.")]
    public float frequency = 2f;

    [Tooltip("How quickly the wobble returns to the original position.")]
    public float dampening = 4f;

    private Vector3 initialLocalPosition;
    private float wobbleTime;

    void Start()
    {
        initialLocalPosition = transform.localPosition;
    }

    void Update()
    {
        wobbleTime += Time.deltaTime * frequency;

        float xOffset = Mathf.Sin(wobbleTime) * strength;
        float yOffset = Mathf.Cos(wobbleTime * 1.3f) * strength * 0.6f;
        float zOffset = Mathf.Sin(wobbleTime * 0.8f) * strength * 0.4f;

        Vector3 target = initialLocalPosition + new Vector3(xOffset, yOffset, zOffset);
        transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * dampening);
    }
}
