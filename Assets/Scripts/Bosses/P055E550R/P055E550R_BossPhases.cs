using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P055E550R_BossPhases : MonoBehaviour
{
    public int bossCurrentHealth;
    public int bossMaxHealth;
    public int bossSecondPhaseHealth;
    public int bossThirdPhaseHealth;
    public int bossDamage;
    public GameObject bulletPrefab;
    private Rigidbody2D rb;
    //private PlayerHealthScript playerLocation;
    //private P055E550R_Bullet bullet;
    //private RangedEnemyMovement rangedEnemyMovement;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bossCurrentHealth = bossMaxHealth;
        StartCoroutine(PhaseOne());
        //playerLocation = FindAnyObjectByType<PlayerHealthScript>();
        //bullet = FindAnyObjectByType<P055E550R_Bullet>();
        //rangedEnemyMovement = FindAnyObjectByType<RangedEnemyMovement>();
    }

    IEnumerator PhaseOne()
    {
        GameObject bulletClone = Instantiate(bulletPrefab, transform.position, transform.rotation);
        Destroy(bulletClone, 10f);
        yield return new WaitForSeconds(5f);
        if (bossCurrentHealth == bossSecondPhaseHealth)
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
        yield return new WaitForSeconds(0.5f);
        if (bossCurrentHealth == bossThirdPhaseHealth)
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
