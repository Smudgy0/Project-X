using UnityEngine;

public class P055E550R_Attack : MonoBehaviour
{
    public int bossDamage;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent(out PlayerHealthScript playerHealth))
            {
                playerHealth.TakeDamage(bossDamage);
            }
        }
    }

    public void ChangeMyDamage(int damage)
    {
        bossDamage = damage;
    }
}
