using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class TankEnemyMovement : MonoBehaviour
{

    public int zombieMoveSpeed;
    public int zombieMoveSpeedY;
    public int zombieMoveDirection;
    public int zombieMoveDirectionY;

    private int zombieFlipTimer;

    public GameObject myAttackBox;

    // HP
    public int MyHealth;

    public int chosenEnemy;
    public EnemyStats[] AviableEnemys;
    private EnemyStats EnemyType;

    //Spirte
    public SpriteRenderer SR;

    public PlayerHealthScript Playerloc;

    private Rigidbody2D rb;

    // GroundChecker
    public float groundCheckRadius;
    public Transform groundCheckObject;
    public LayerMask groundMask;
    public Collider2D isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        zombieMoveDirection = 1; // starts going to the right

        // chosen random enemy preset
        chosenEnemy = Random.Range(0, AviableEnemys.Length);
        EnemyType = AviableEnemys[chosenEnemy];

        // apply enemy stats
        zombieMoveSpeed = EnemyType.Speed;
        zombieMoveSpeedY = zombieMoveSpeed;
        MyHealth = EnemyType.health;
        SR.color = EnemyType.MyColor;

        Playerloc = FindAnyObjectByType<PlayerHealthScript>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheckObject.position, groundCheckRadius, groundMask);

        // if dead, die.

        if (MyHealth <= 0)
        {
            Destroy(this.gameObject);
        }

        if (this.transform.position.x < Playerloc.transform.position.x && zombieMoveDirection != 1) // first patrol point MUST be the lowest X value
        {
            Flip(1);
        }
        else if (this.transform.position.x > Playerloc.transform.position.x && zombieMoveDirection != -1) // second patrol point MUST be the highest X value
        {
            Flip(-1);
        }

        if (this.transform.position.y < Playerloc.transform.position.y && zombieMoveDirectionY != 1) // first patrol point MUST be the lowest X value
        {
            FlipY(1);
        }
        else if (this.transform.position.y > Playerloc.transform.position.y && zombieMoveDirectionY != -1) // second patrol point MUST be the highest X value
        {
            FlipY(-1);
        }
        else
        {
            zombieMoveDirectionY = 0;
        }

        // flip the attack box to be on the side the enemy is moving

        if (rb.linearVelocityX > 0 && myAttackBox.transform.localPosition.x < 0)
        {
            FlipAttackBox();
        }
        else if (rb.linearVelocityX < 0 && myAttackBox.transform.localPosition.x > 0)
        {
            FlipAttackBox();
        }
    }

    private void FixedUpdate()
    {

        if (isGrounded != null)
        {
            rb.gravityScale = 0;

            rb.linearVelocityX = zombieMoveDirection * zombieMoveSpeed;
            rb.linearVelocityY = zombieMoveDirectionY * zombieMoveSpeedY;
        } // If Kabooming, stop moving.
        else
        {
            rb.linearVelocityX = 0;
            rb.linearVelocityY = 0;

            rb.gravityScale = 1;
        }
    }

    public void Flip(int moveDirection)
    {
        zombieMoveDirection = moveDirection;
    }

    public void FlipY(int moveDirection)
    {
        zombieMoveDirectionY = moveDirection;
    }

    public void FlipAttackBox()
    {
        myAttackBox.transform.localPosition = -myAttackBox.transform.localPosition;
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("EnemyTakesDamage");
        MyHealth -= damage;
    }
}
