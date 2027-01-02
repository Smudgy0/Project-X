using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P055E550R_BossPhases : MonoBehaviour
{
    public int bossCurrentHealth;
    public int bossMaxHealth;
    public int bossSecondPhaseHealth;
    public int bossThirdPhaseHealth;
    public GameObject bulletPrefab;
    public Sprite phase2;
    public Sprite phase3;
    public float speed;
    public GameObject leftClawPhase2;
    public GameObject rightClawPhase2;
    public Vector3 direction = Vector3.zero;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private PlayerHealthScript playerLocation;
    //private P055E550R_Bullet bullet;
    //private RangedEnemyMovement rangedEnemyMovement;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossCurrentHealth = bossMaxHealth;
        StartCoroutine(PhaseOne());
        playerLocation = FindAnyObjectByType<PlayerHealthScript>();
        //bullet = FindAnyObjectByType<P055E550R_Bullet>();
        //rangedEnemyMovement = FindAnyObjectByType<RangedEnemyMovement>();
    }

    IEnumerator PhaseOne()
    {
        GameObject bulletClone = Instantiate(bulletPrefab, transform.position, transform.rotation);
        Destroy(bulletClone, 10f);
        yield return new WaitForSeconds(5f);
        if (bossCurrentHealth <= bossSecondPhaseHealth)
        {
            StartCoroutine(PhaseTwo());
        }
        else
        {
            StartCoroutine(PhaseOne());
        }
    }

    IEnumerator PhaseTwo()
    {
        spriteRenderer.sprite = phase2;
        direction.x = Random.Range(-2, 2);
        direction.y = Random.Range(-2, 2);
        transform.position += direction * speed;
        yield return new WaitForSeconds(1f);
        leftClawPhase2.active = true;
        rightClawPhase2.active = true;
        yield return new WaitForSeconds(2f);
        leftClawPhase2.active = false;
        rightClawPhase2.active = false;
        yield return new WaitForSeconds(3f);
        if (bossCurrentHealth <= bossThirdPhaseHealth)
        {
            StartCoroutine(PhaseThree());
        }
        else
        {
            StartCoroutine(PhaseTwo());
        }
    }

    IEnumerator PhaseThree()
    {
        spriteRenderer.sprite = phase3;
        yield return new WaitForSeconds(0.5f);
        if (bossCurrentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("EnemyTakesDamage");
        bossCurrentHealth -= damage;
    }
}
