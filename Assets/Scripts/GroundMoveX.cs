using UnityEngine;

public class GroundMoveX : MonoBehaviour
{
    public float speed = 5f;
    public bool autoDetectBounds = true;
    public float resetX = -20f;
    public float startX = 20f;
    public float edgeMargin = 0.5f;

    private void Awake()
    {
        if (autoDetectBounds)
        {
            CalculateLoopBounds();
        }
    }

    private void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x <= resetX)
        {
            transform.position = new Vector3(startX, transform.position.y, transform.position.z);
        }
    }

    private void CalculateLoopBounds()
    {
        var renderer = GetComponent<Renderer>();
        if (renderer == null)
        {
            return;
        }

        float halfWidth = renderer.bounds.extents.x + edgeMargin;
        var camera = Camera.main;

        if (camera == null)
        {
            return;
        }

        float zDistance = Mathf.Abs(camera.transform.position.z - transform.position.z);
        Vector3 leftWorld = camera.ViewportToWorldPoint(new Vector3(0f, 0.5f, zDistance));
        Vector3 rightWorld = camera.ViewportToWorldPoint(new Vector3(1f, 0.5f, zDistance));

        resetX = leftWorld.x - halfWidth;
        startX = rightWorld.x + halfWidth;
    }
}
