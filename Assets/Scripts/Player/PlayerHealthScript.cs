using Unity.Cinemachine;
using UnityEngine;

public class PlayerHealthScript : MonoBehaviour
{
    public int maxPlayerhealth = 6;
    public int playerhealth;

    public PlayerManager PM;
    public GameUIManager GUIM;

    public int MaxPlayerLives;
    public int PLives;

    public bool IsDead;

    public Transform RespawnPoint;

    public PlayerSpirteAnimator PSA;

    private void Awake()
    {
        IsDead = false;
        MaxPlayerLives = SettingsManager.PlayerLives;
        PLives = MaxPlayerLives;

        playerhealth = maxPlayerhealth;
        GUIM = FindAnyObjectByType<GameUIManager>();
        PM = FindAnyObjectByType<PlayerManager>();
        PSA = GetComponentInChildren<PlayerSpirteAnimator>();
    }

    private void FixedUpdate()
    {
        if (playerhealth <= 0 && !IsDead)
        {
            IsDead = true;
            DeathScreen();
        }
        else if (playerhealth > 0)
        {
            IsDead = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("on trigger entered");
        if (collision.gameObject.tag == "ZombieAttack")
        {
            Debug.Log("collided with enemy attack box");
            TakeDamage(collision.gameObject.GetComponent<EnemyDamageScript>().damage);
        }
        if (collision.tag == "Death")
        {
            Debug.Log("HitDeathBarrier");
            TakeDamage(playerhealth);
        }
        if (collision.tag == "EnemyBullet")
        {
            TakeDamage(collision.GetComponent<EnemyBulletScript>().bulletDamage);
        }
    }

    public void TakeDamage(int damage)
    {
        PSA.TakeDamageAnim();
        Camera.main.GetComponent<CinemachineImpulseSource>().GenerateImpulse();
        Debug.Log("TookDamage");
        playerhealth -= damage;
    }

    public void DeathScreen()
    {
        GUIM.OpenDeathScreenUi();
    }
}
