using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 5f;
    public int valorDoPonto = 1;

    Vector3 startPos;
    SpriteRenderer sR;
    private bool isDead = false;
    private Rigidbody2D rb;

    void Start()
    {
        startPos = transform.position;
        sR = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        // Se tiver Rigidbody2D, trava a rotação e o Y para não flutuar
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionY;
        }
    }

    void Update()
    {
        if (isDead) return;

        float newX = startPos.x + Mathf.PingPong(Time.time * speed, distance);

        // Mantém o Y sempre no valor inicial (nunca flutua)
        transform.position = new Vector3(newX, startPos.y, transform.position.z);

        sR.flipX = (Time.time * speed) % (distance * 2) < distance;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            bool playerAbove = collision.transform.position.y > transform.position.y + 0.1f;
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            bool playerFalling = playerRb != null && playerRb.linearVelocity.y < 0f;

            if (playerAbove && playerFalling)
            {
                Die();
            }
        }
    }

    private void Die()
    {
        isDead = true;
        GameManager.score += valorDoPonto;
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 basePos = Application.isPlaying ? startPos : transform.position;
        Vector3 endPos = basePos + new Vector3(distance, 0, 0);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(basePos, 0.5f);
        Gizmos.DrawWireSphere(endPos, 0.5f);
    }
}