using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 7f;
    public float jumpForce = 14f;

    [Header("Проверка земли")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.3f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (transform.position.y < -6f)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.PlayerDied();
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    public void OnSwitchRed(InputValue value)
    {
        if (value.isPressed && PlatformManager.Instance != null)
            PlatformManager.Instance.SwitchToRed();
    }

    public void OnSwitchBlue(InputValue value)
    {
        if (value.isPressed && PlatformManager.Instance != null)
            PlatformManager.Instance.SwitchToBlue();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);

        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

  private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Coin"))
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayCoinSound();
            GameManager.Instance.AddCoin();
        }
        
        Destroy(other.gameObject);
    }
    else if (other.CompareTag("Spike"))
    {
        if (GameManager.Instance != null)
            GameManager.Instance.PlayerDied();
    }
    else if (other.CompareTag("Exit"))
    {
        if (GameManager.Instance != null)
            GameManager.Instance.PlayerReachedExit();
    }
}
}   