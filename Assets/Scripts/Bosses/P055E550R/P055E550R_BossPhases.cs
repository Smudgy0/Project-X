using UnityEngine;

public class P055E550R_BossPhases : MonoBehaviour
{
    public int bossCurrentHealth;
    public int bossMaxHealth;
    public int bossSecondPhaseHealth;
    public int bossThirdPhaseHealth;
    public int bossDamage;
    public GameObject bulletPrefab;
    public int ReloadTimer;


    void Awake()
    {
        bossCurrentHealth = bossMaxHealth;
        InvokeRepeating("PhaseOne", 0, ReloadTimer);
    }

    // Update is called once per frame
    void Update()
    {
        if(bossCurrentHealth == 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("EnemyTakesDamage");
        bossCurrentHealth -= damage;
    }

    public void PhaseOne()
    {
        GameObject bulletClone = Instantiate(bulletPrefab, transform.position, transform.rotation);
        Destroy(bulletClone, 10f);
    }
}
