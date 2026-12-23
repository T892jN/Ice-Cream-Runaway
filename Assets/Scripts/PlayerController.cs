using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float jumpForce = 12f;
    public string groundTag = "Ground";
    public string obstacleTag = "Obstacle";
    public bool jetpack = false;
    public float jetpackSpeed = 5f;

    Rigidbody2D rb;
    bool isGrounded;

    void Awake()
    {
        jetpack = false;
        rb = GetComponent<Rigidbody2D>();
        GameManager.Instance.isGameOver = false;
    }

    public void Update()
    {
        if (jetpack)
        {
            transform.Translate(Vector2.right * jetpackSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.G))
        {
            jetpack = !jetpack;
        }
        if (!isGrounded && !jetpack) return;
        if ((Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) && GameManager.Instance.isGameOver == false)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }


    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(groundTag))
            isGrounded = true;
        else if (collision.collider.CompareTag(obstacleTag))
            GameManager.Instance?.GameOver();
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(groundTag))
            isGrounded = false;
    }
}
