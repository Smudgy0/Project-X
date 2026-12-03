using UnityEngine;

public class RangedEnemyMovement : MonoBehaviour
{
    public int zombieMoveSpeed;
    public int zombieMoveSpeedY;
    public int zombieMoveDirection;
    public int zombieMoveDirectionY;

    private int zombieFlipTimer;

    public GameObject myAttackBox;

    // stats
    public int MyHealth;
    public int MyDamage;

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

    //gun check
    public bool playerInRange;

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
        MyDamage = 2; // Change Damage later to work with the prefabs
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
            FlipAttackBox(1);
        }
        else if (rb.linearVelocityX < 0 && myAttackBox.transform.localPosition.x > 0)
        {
            FlipAttackBox(-1);
        }
    }

    private void FixedUpdate()
    {
        float distance = Vector2.Distance(this.transform.position, Playerloc.transform.position);
        if(distance < 5) {
            rb.linearVelocityX = 0;
            rb.linearVelocityY = 0;
            playerInRange = true;
            return; 
        }
        playerInRange = false;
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

    public void FlipAttackBox(int LeftOrRight) // left is -1, right is 1
    {
        myAttackBox.transform.localPosition = -myAttackBox.transform.localPosition;
        if(LeftOrRight == -1)
        {
            myAttackBox.transform.localRotation = new Quaternion(myAttackBox.transform.localRotation.x, myAttackBox.transform.localRotation.y, 180, 0);
            return;
        }
        if (LeftOrRight == 1)
        {
            myAttackBox.transform.localRotation = new Quaternion(myAttackBox.transform.localRotation.x, myAttackBox.transform.localRotation.y, 0, 0);
            return;
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("EnemyTakesDamage");
        MyHealth -= damage;
    }
}
