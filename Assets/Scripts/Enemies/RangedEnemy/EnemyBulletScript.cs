using UnityEngine;

public class EnemyBulletScript : MonoBehaviour
{
    public float speed;
    public int bulletDamage;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent(out PlayerHealthScript playerHealth))
            {
                playerHealth.TakeDamage(bulletDamage);
                Destroy(gameObject);
            }
        }
    }

    public void ChangeMyDamage(int damage)
    {
        bulletDamage = damage;
    }
}
