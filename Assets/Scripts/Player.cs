using UnityEngine;
using UnityEngine.InputSystem;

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

    public AudioSource source;
    public AudioClip[] stepClips;
    public float stepInterval = 0.3f;
    float timer;

    public AudioClip jumpClip;
    public AudioClip gaspClip;
    public AudioClip landClip;
    bool wasGrounded;

    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (isGrounded && !wasGrounded)
        {
            source.PlayOneShot(landClip);
            source.PlayOneShot(gaspClip);
        }
        wasGrounded = isGrounded;

        bool moving = Mathf.Abs(rb.linearVelocity.x) > 0.1f && isGrounded;

        if (moving)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                source.PlayOneShot(stepClips[Random.Range(0, stepClips.Length)]);
                timer = stepInterval;
            }
        }
        else timer = 0f;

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

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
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
