using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 10f;
    public float liftingForce = 15f;
    public LayerMask whatIsGround;

    private bool jumped;
    private bool doubleJumped;
    private float jumpCooldownTimer;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        if (!GameManager.instance.inGame) return;

        if (jumpCooldownTimer > 0f)
        {
            jumpCooldownTimer -= Time.deltaTime;
        }

        // Reset jump states when grounded (after a brief post-jump grace period)
        if (jumpCooldownTimer <= 0f && IsGrounded() && rb.velocity.y <= 0.05f)
        {
            jumped = false;
            doubleJumped = false;
        }

        // Trigger single jump and double jump on discrete clicks
        if (Input.GetMouseButtonDown(0))
        {
            if (!jumped)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumped = true;
                jumpCooldownTimer = 0.08f;
            }
            else if (!doubleJumped)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                doubleJumped = true;
                jumpCooldownTimer = 0.08f;
            }
        }
    }

    void FixedUpdate()
    {
        if (!GameManager.instance.inGame) return;

        // Apply glide/lift force while holding mouse button during descent
        if (Input.GetMouseButton(0) && rb.velocity.y <= 0f)
        {
            rb.AddForce(new Vector2(0f, liftingForce), ForceMode2D.Force);
        }
    }

    private bool IsGrounded()
    {
        Vector2 boxSize = new Vector2(boxCollider.bounds.size.x * 0.9f, 0.1f);
        Vector2 boxCenter = new Vector2(
            boxCollider.bounds.center.x,
            boxCollider.bounds.min.y - 0.05f
        );

        RaycastHit2D hit = Physics2D.BoxCast(
            boxCenter,
            boxSize,
            0f,
            Vector2.down,
            0.05f,
            whatIsGround
        );

        return hit.collider != null;
    }

    void PlayerDeath()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        GameManager.instance.GameOver();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            PlayerDeath();
        }
    }
}