using UnityEngine;

public class P055E550R_BossPhases : MonoBehaviour
{
    public int bossCurrentHealth;
    public int bossMaxHealth;
    public int bossSecondPhaseHealth;
    public int bossThirdPhaseHealth;
    public int bossDamage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bossCurrentHealth = bossMaxHealth
    }

    // Update is called once per frame
    void Update()
    {
        if(bossCurrentHealth > bossSecondPhaseHealth)
        {
            public void PhaseOne()
        }
        if(bossCurrentHealth == bossSecondPhaseHealth)
        {
            public void PhaseTwo()
        }
        if(bossCurrentHealth == bossThirdPhaseHealth)
        {
            public void PhaseThree()
        }
        if(bossCurrentHealth = 0)
        {
            //boss defeated
        }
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
