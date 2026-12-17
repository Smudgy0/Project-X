using UnityEngine;

public class P055E550R_BossPhases : MonoBehaviour
{
    public int bossCurrentHealth;
    public int bossMaxHealth;
    public int bossSecondPhaseHealth;
    public int bossThirdPhaseHealth;
    public int bossDamage;


    void Awake()
    {
        bossCurrentHealth = bossMaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (bossCurrentHealth > bossSecondPhaseHealth)
        {
            PhaseOne();
        }
        if(bossCurrentHealth == bossSecondPhaseHealth)
        {
            PhaseTwo();
        }
        if(bossCurrentHealth == bossThirdPhaseHealth)
        {
           PhaseThree();
        }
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
      
    }
    
    public void PhaseTwo()
    {

    }

    public void PhaseThree()
    {
      
    }
}
