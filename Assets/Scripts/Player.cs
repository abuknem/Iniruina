using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 7f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    [SerializeField] private float maxFallSpeed = 12f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isFacingRight = true;

    [Header("Audio")]
    public AudioSource source;
    public AudioClip[] stepClips;
    public float stepInterval = 0.3f;
    public AudioClip jumpClip;

    [FormerlySerializedAs("gaspClip")]
    public AudioClip landThudClip;      // plays on every landing

    [FormerlySerializedAs("landClip")]
    public AudioClip landVoiceClip;     // the gasp, only after a high jump

    [FormerlySerializedAs("thudFallSpeed")]
    public float voiceFallSpeed = 12f;  // how fast she must fall for the gasp to play

    [Header("Idle cough")]
    public AudioClip coughClip;
    public float idleDelay = 5f;        // seconds standing still before the first cough
    public float coughInterval = 10f;   // seconds between coughs after that

    [Header("Volumes (0 = silent, 1 = full)")]
    [Range(0f, 1f)] public float stepVolume = 0.5f;
    [Range(0f, 1f)] public float jumpVolume = 0.6f;
    [Range(0f, 1f)] public float landThudVolume = 0.5f;
    [Range(0f, 1f)] public float landVoiceVolume = 0.6f;
    [Range(0f, 1f)] public float coughVolume = 0.6f;

    private float timer;
    private float idleTimer;
    private bool wasGrounded;
    private float fallSpeed;

    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        wasGrounded = true; // so no landing sound at game start
    }

    void Update()
    {
        // ---- Movement input ----
        float moveX = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                moveX = -1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                moveX = 1f;
        }

        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);

        if (moveX > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (moveX < 0 && isFacingRight)
        {
            Flip();
        }

        // ---- Ground check ----
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        // ---- Landing sounds ----
        if (!isGrounded) fallSpeed = Mathf.Min(fallSpeed, rb.linearVelocity.y);

        if (isGrounded && !wasGrounded)
        {
            // thud on every landing
            source.PlayOneShot(landThudClip, landThudVolume);

            // gasp only after a high jump
            if (fallSpeed < -voiceFallSpeed)
                source.PlayOneShot(landVoiceClip, landVoiceVolume);

            fallSpeed = 0f;
        }
        wasGrounded = isGrounded;

        // ---- Footsteps ----
        bool moving = moveX != 0 && isGrounded;

        if (moving)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                source.PlayOneShot(stepClips[Random.Range(0, stepClips.Length)], stepVolume);
                timer = stepInterval;
            }
        }
        else timer = 0f;

        // ---- Idle cough ----
        if (moveX == 0 && isGrounded)
        {
            idleTimer += Time.deltaTime;

            if (idleTimer >= idleDelay)
            {
                if (coughClip != null) source.PlayOneShot(coughClip, coughVolume);
                idleTimer = idleDelay - coughInterval; // next cough comes after coughInterval seconds
            }
        }
        else idleTimer = 0f; // moved or jumped, start counting again

        // ---- Jump ----
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            source.PlayOneShot(jumpClip, jumpVolume);
        }

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && Keyboard.current != null && !Keyboard.current.spaceKey.isPressed)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

        // ---- Animation ----
        if (anim != null)
        {
            anim.SetBool("isRunning", moveX != 0);
            anim.SetBool("isGrounded", isGrounded);

            // 0 = just left the ground, ~0.5 = apex, 1 = falling fast
            float jumpTime = Mathf.InverseLerp(jumpForce, -maxFallSpeed, rb.linearVelocity.y);
            anim.SetFloat("JumpTime", jumpTime);
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, 0.2f);
    }
}