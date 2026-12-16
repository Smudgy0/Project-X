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
        bossCurrentHealth = bossMaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if(bossCurrentHealth > bossSecondPhaseHealth)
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
