using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed = 5f;
    public float horizontalSpeed = 3f;
    public float rightLimit = 5.5f;
    public float leftLimit = -5.5f;
    public float jumpForce = 8f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;
    private Vector3 movementInput;

    [SerializeField] bool isRunning;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // Thiết lập Rigidbody để có cảm giác nhảy tốt hơn
        rb.freezeRotation = true;
        rb.linearDamping = 0f;
    }

    void Update()
    {
        if (isRunning == false)
        {
            isRunning = true;
            StartCoroutine(AddDistance());
        }
        // Kiểm tra mặt đất
        CheckGround();

        // Xử lý input di chuyển ngang
        movementInput = Vector3.zero;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            if (transform.position.x > leftLimit)
            {
                movementInput += Vector3.left * horizontalSpeed;
            }
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            if (transform.position.x < rightLimit)
            {
                movementInput += Vector3.right * horizontalSpeed;
            }
        }

        // Xử lý nhảy
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        // Di chuyển về phía trước
        Vector3 forwardMovement = Vector3.forward * playerSpeed;

        // Kết hợp di chuyển về phía trước và ngang
        Vector3 totalMovement = forwardMovement + movementInput;

        // Áp dụng di chuyển, giữ Y velocity từ Rigidbody
        rb.linearVelocity = new Vector3(totalMovement.x, rb.linearVelocity.y, totalMovement.z);

        // Đảm bảo giới hạn vị trí X
        Vector3 currentPos = rb.position;
        currentPos.x = Mathf.Clamp(currentPos.x, leftLimit, rightLimit);
        rb.position = currentPos;
    }

    void CheckGround()
    {
        // Tạo raycast xuống dưới để kiểm tra mặt đất
        RaycastHit hit;
        Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, groundCheckDistance + 0.1f, groundLayer))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    void Jump()
    {
        // Áp dụng lực nhảy lên trên
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        isGrounded = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Kiểm tra mặt đất khi va chạm
        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
            {
                isGrounded = true;
            }
        }
    }

   IEnumerator AddDistance()
    {
        yield return new WaitForSeconds(0.35f);
        MasterInfo.distanceRun += 1;
        isRunning = false;

    }
}