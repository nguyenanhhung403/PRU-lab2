using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Cấu hình di chuyển")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Kiểm tra mặt đất")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private CinemachineCamera vcam;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded;
    private float moveInput;
    private bool facingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; // tránh xoay khi va chạm
        animator = GetComponent<Animator>(); // lấy Animator từ Player
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // --- Nhảy ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // --- Xoay sprite theo hướng di chuyển ---
        if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)
        {
            Flip();
        }

        // --- Cập nhật animation ---
        animator.SetBool("IsRunning", moveInput != 0);
        animator.SetBool("IsJumping", !isGrounded);

    }

    void FixedUpdate()
    {
        // giữ vận tốc ngang ổn định → tránh bị "dính" khi va vào tường
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // kiểm tra mặt đất
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
        {
            OnDeath();
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Coin"))
        {

            FindObjectOfType<AudioManager>().Play("coinCollected1");
            UI.instance.UpdateCoinText();
            Destroy(collision.gameObject);
        }
    }

    private void OnDeath()
    {
        UI.instance.ShowGameOverPanel();
        // Vô hiệu hóa điều khiển người chơi
        this.enabled = false;

        FindObjectOfType<AudioManager>().Play("onHit");
        FindObjectOfType<AudioManager>().Play("GameOverTheme");
        FindObjectOfType<AudioManager>().Stop("MainTheme");

        if (vcam != null)
        {
            vcam.Follow = null;   // stop following player
            vcam.LookAt = null;   // optional: stop looking at player
        }

        // Tạm dừng chuyển động
        rb.linearVelocity = Vector2.zero;
        // Vô hiệu hóa collider để tránh va chạm sau khi chết
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }
        // Thêm hiệu ứng vật lý (nếu cần)
        rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, 0.1f);
        }
    }
}
