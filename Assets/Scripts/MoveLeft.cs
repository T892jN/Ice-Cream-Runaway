using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 5f;
    public float destroyX = -20f;

    public void Update()
    {
        if (GameManager.Instance.isGameOver == false)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }

        if (transform.position.x <= destroyX)
        {
            Destroy(gameObject);
        }
    }
}
