using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public ScoreSystem scoreSystem;
    public EnemyStats EnemyType;
    public int MyHealth;
    public int ScoreGivenOnDeath;

    public Animator MyAnim;

    private void Awake()
    {
        MyHealth = EnemyType.health;
        scoreSystem = FindAnyObjectByType<ScoreSystem>();
    }

    private void Start()
    {
        if (GetComponent<RangedEnemyMovement>() != null)
        {
            MyHealth = GetComponent<RangedEnemyMovement>().MyHealth;
        }
        if (GetComponent<TankEnemyMovement>() != null)
        {
            MyHealth = GetComponent<TankEnemyMovement>().MyHealth;
        }
        if (GetComponent<ExplosiveEnemyMovement>() != null)
        {
            MyHealth = GetComponent<ExplosiveEnemyMovement>().MyHealth;
        }
    }
    private void Update()
    {
        if(MyHealth <= 0)
        {
            scoreSystem.currentPoints += ScoreGivenOnDeath;
            Debug.Log("score went up");
            Destroy(this.gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("EnemyTakesDamage");
        MyHealth -= damage;

        MyAnim.SetTrigger("HitByPlayer");
    }
}
