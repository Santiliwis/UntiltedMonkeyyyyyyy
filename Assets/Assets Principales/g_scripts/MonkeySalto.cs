using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 8f;
    public float jumpForce = 14f;

    [Header("Wall Jump")]
    public float wallSlideSpeed = 1.5f;
    public float wallJumpForceX = 8f;
    public float wallJumpForceY = 14f;
    public float wallCheckDistance = 0.5f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isTouchingWall;
    private bool isWallSliding;
    private float inputX;
    private bool facingRight = true;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal");

        Move();
        CheckSurroundings();
        HandleJump();
        HandleWallSlide();
    }

    void Move()
    {
        rb.velocity = new Vector2(inputX * moveSpeed, rb.velocity.y);

        // Voltear el sprite
        if (facingRight && inputX < 0)
            Flip();
        else if (!facingRight && inputX > 0)
            Flip();
    }

    void CheckSurroundings()
    {
        // Verificar si está tocando el suelo
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Verificar si está tocando una pared
        Vector2 direction = facingRight ? Vector2.right : Vector2.left;
        isTouchingWall = Physics2D.Raycast(transform.position, direction, wallCheckDistance, groundLayer);
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
            else if (isWallSliding)
            {
                // Salto desde la pared
                Vector2 jumpDir = new Vector2(facingRight ? -1 : 1, 1).normalized;
                rb.velocity = new Vector2(jumpDir.x * wallJumpForceX, jumpDir.y * wallJumpForceY);
                Flip(); // Girar hacia el lado opuesto
            }
        }
    }

    void HandleWallSlide()
    {
        if (isTouchingWall && !isGrounded && inputX != 0)
        {
            isWallSliding = true;
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -wallSlideSpeed, float.MaxValue));
        }
        else
        {
            isWallSliding = false;
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

        Gizmos.color = Color.red;
        Vector2 direction = facingRight ? Vector2.right : Vector2.left;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)direction * wallCheckDistance);
    }
}
