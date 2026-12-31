using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerManager : MonoBehaviour
{
    // player movement values
    public float PlayerMoveSpeed;
    public float PlayerJumpHeight;
    public float playerJumpOffset;

    // Stored Variables
    public float myHeight;

    // Toggle Variables
    public bool isJumping;
    public bool isDead;

    // Player Sprite
    public SpriteRenderer PlayerSprite;
    public PlayerSpirteAnimator PSA;

    // player movement direction
    [SerializeField] private Vector2 MovementDirection;
    public Vector2 facingDirection;

    // players rigidbody/colliders
    public Rigidbody2D rb;

    // Mask
    public GameObject backGroundcolliderIsGround;

    // player character values
    public CharacterInfo ActiveCharater;
    public CharacterInfo[] PlayableCharacters;
    public int CharacterSelected = 0;

    // GroundChecker
    public float groundCheckRadius;
    public Transform groundCheckObject;
    public LayerMask groundMask;
    public Collider2D isGrounded;

    //BehindChecker
    public bool backGroundOnGround;
    public Transform behindCheckObject;

    // Managers Access
    public GameUIManager GUIM;

    // Camera

    public CinemachineConfiner2D Confiner;
    public Collider2D RespawnCameraContainer;
    public CinemachineCamera Camera;

    public ScoreSystem scoreSystem;
    public Bullet bullet;
    public AttackChecker attackChecker;

    // punch wall checks

    public Transform punchPoint;
    public LayerMask acceptedobjects;

    //glide stats

    public int glidetimer;
    public bool gliding;
    private void Awake()
    {
        scoreSystem = FindAnyObjectByType<ScoreSystem>();
        bullet = FindAnyObjectByType<Bullet>();
        attackChecker = FindAnyObjectByType<AttackChecker>();
        GUIM = FindAnyObjectByType<GameUIManager>();
        PSA = GetComponentInChildren <PlayerSpirteAnimator>();

        gliding = false;
    }
    void Start()
    {
        myHeight = this.transform.position.y;
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        //reactivate this when we add more than one player
        //PlayerMoveSpeed = PlayableCharacters[CharacterSelected].thisCharacterMoveSpeed;
        //PlayerJumpHeight = PlayableCharacters[CharacterSelected].thisCharacterJumpSpeed;

        isDead = false;
    }

    public void OnSwapCharacter(InputAction.CallbackContext value)
    {
        if (isDead == true) { return; }
        if (value.performed)
        {
            if (CharacterSelected == PlayableCharacters.Length) { CharacterSelected = 0; }
            ActiveCharater = PlayableCharacters[CharacterSelected];
            GetCharStats(PlayableCharacters[CharacterSelected]);
            CharacterSelected += 1;
        }
    }

    public void GetCharStats(CharacterInfo CharInfo)
    {
        PlayerMoveSpeed = CharInfo.thisCharacterMoveSpeed;
        PlayerJumpHeight = CharInfo.thisCharacterJumpSpeed;
    }

    public void OnMove(InputAction.CallbackContext value)
    {
        if(value.performed)
        {
            if (isDead == true) { return; }
            MovementDirection = value.ReadValue<Vector2>();
            if (MovementDirection != Vector2.zero)
            {
                facingDirection = MovementDirection;
            }
        }
        if (value.canceled) { MovementDirection = value.ReadValue<Vector2>(); return; }
    }

    public void OnAbilityOneUSe(InputAction.CallbackContext value)
    {
        if (value.performed)
        {
            if(ActiveCharater.AbilityOne == CharacterInfo.AbilityOneType.Punch)
            {
                Collider2D hit = Physics2D.OverlapCircle(punchPoint.position, 0.5f, acceptedobjects);
                if (hit != null)
                {
                    if (hit.TryGetComponent(out PunchableWalls wallHit))
                    {
                        wallHit.TookHit();
                    }

                }
            }

            if (ActiveCharater.AbilityOne == CharacterInfo.AbilityOneType.Glide)
            {
                if(gliding == false)
                {
                    Glide();
                }
            }
        }
    }

    public void Glide()
    {
        gliding = true;
        rb.gravityScale = 0.1f;
        StartCoroutine(GlideCooldown());
    }

    public IEnumerator GlideCooldown()
    {
        yield return new WaitForSeconds(glidetimer);
        gliding = false;
        //isJumping = true;
        rb.gravityScale = 1;
    }

    public void ResetMovementValues()
    {
        rb.linearVelocityX = 0;
        MovementDirection = new Vector2(0,0);
    }

    public void OnJump(InputAction.CallbackContext value)
    {
        if (isDead == true) { return; }
        if (gliding) { return; }
        if (value.performed)
        {
            if (isJumping == true || isGrounded == false) { return; }

            // setjumping to true and enable gravity
            isJumping = true;
            // Get player's starting jump height
            myHeight = this.transform.position.y;

            // Make player and background layer not interact
            Physics2D.IgnoreLayerCollision(6, 7, true);
            print($"{Physics2D.GetIgnoreLayerCollision(6, 7)} 6 & 7 Should NOT be able to interact");

            Invoke("SetOffset", 0.02f);

            rb.gravityScale = 1;
            rb.linearVelocityY = PlayerJumpHeight;
        }
    }

    // Sets the landing offset of the y value while in the air. Fixes landing Y value dropping too far
    void SetOffset()
    {
        playerJumpOffset = 0.1f;
    }

    private void Update()
    {
        PSA.MovingAnim(new Vector2(Mathf.Abs(rb.linearVelocityX), rb.linearVelocityY));
        PSA.JumpingAnim(isJumping);

        if (isDead == true) { return; }
        isGrounded = Physics2D.OverlapCircle(groundCheckObject.position, groundCheckRadius, groundMask);

        GUIM.ChangeCharacterUI(ActiveCharater);
        PlayerSprite.sprite = ActiveCharater.MyIcon;
        this.transform.localScale = new Vector3(ActiveCharater.thisCharSize.x, ActiveCharater.thisCharSize.y,0);
    }

    private void FixedUpdate()
    {
        if (isDead == true) { return; }

        if (!isGrounded && !isJumping) { rb.gravityScale = 1; rb.linearVelocity = new Vector2(0, 0); return; }
        if(isGrounded && !isJumping) { rb.gravityScale = 0; }

        if (!isJumping)
        {

            if(isGrounded == false)
            {
                rb.gravityScale = 1;
                return;
            }
            else
            {
                rb.gravityScale = 0;
                rb.linearVelocity = MovementDirection * PlayerMoveSpeed;
                return;
            }
        }

        if (isJumping)
        {
            rb.linearVelocityX = MovementDirection.x * PlayerMoveSpeed;
            if (this.transform.position.y < myHeight + playerJumpOffset|| rb.linearVelocityY == 0)
            {
                LandOnGround();
                return;
            }
        }

        if (rb.linearVelocityY == 0 && !isGrounded)
        {
            transform.position = new Vector2(transform.position.x, myHeight - 2);
        }
    }

    public void LandOnGround()
    {

        if (isGrounded == false || isGrounded == null)
        {
            return;
        }
        /*if(when getting to the original landing height, the collider isn't hit on the ground)
         * use physics to make the player start falling until their collider hits the ground again
        */
        // Make player layer and background be able to interact
        Physics2D.IgnoreLayerCollision(6, 7, false);
        print($"{Physics2D.GetIgnoreLayerCollision(6, 7)} 6 & 7 Should be able to interact");

        rb.linearVelocityY = 0;
        rb.gravityScale = 0;
        isJumping = false;
        playerJumpOffset = 0;
        transform.position = new Vector2(transform.position.x, myHeight);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Tele")
        {
            Teleporter teleporter = collision.GetComponent<Teleporter>(); 
            this.gameObject.transform.position = teleporter.SendPlayerTo.position;
            teleporter.SwitchCameraView(this.gameObject.transform);

            myHeight = this.gameObject.transform.position.y;
            LandOnGround();
        }

        if (collision.tag == "LevelEnd")
        {
            PlayerPrefs.SetInt("highScore", scoreSystem.currentPoints);
            PlayerPrefs.Save();
        }

        if (collision.tag == "SpeedBoost")
        {
            PlayerMoveSpeed = 16f;
            StartCoroutine(SpeedDelay());
        }

        if (collision.tag == "DamageBoost")
        {
            attackChecker.playerDamage = 2;
            bullet.bulletDamage = 2;
            StartCoroutine(DamageDelay());
        }

        if (collision.gameObject.tag == "Collect")
        {
            scoreSystem.currentPoints += 50;
            Destroy(collision.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheckObject.position, groundCheckRadius);
    }

    IEnumerator SpeedDelay()
    {
        yield return new WaitForSeconds(5);
        PlayerMoveSpeed = 8f;
    }

    IEnumerator DamageDelay()
    {
        yield return new WaitForSeconds(5);
        bullet.bulletDamage = 1;
        attackChecker.playerDamage = 1;
    }
}
