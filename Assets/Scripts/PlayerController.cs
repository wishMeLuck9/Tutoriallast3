using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float jumpForce = 6f;

    [Header("Bounds")]
    [SerializeField] private float xRange = 9f;
    [SerializeField] private float zRange = 9f;
    [SerializeField] private float minY = -5f;

    private Rigidbody playerRb;
    private float horizontalInput;
    private float verticalInput;
    private bool isGrounded = true;

    private void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        if (playerRb == null)
        {
            playerRb = gameObject.AddComponent<Rigidbody>();
        }

        playerRb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        ReadInput();
        TryJump();
        ConstrainPlayerPosition();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void ReadInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }

    private void MovePlayer()
    {
        Vector3 movement = new Vector3(horizontalInput, 0f, verticalInput);
        playerRb.AddForce(movement * moveSpeed, ForceMode.Acceleration);
    }

    private void TryJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void ConstrainPlayerPosition()
    {
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, -xRange, xRange);
        position.z = Mathf.Clamp(position.z, -zRange, zRange);

        if (position.y < minY)
        {
            position = new Vector3(0f, 1f, 0f);
            playerRb.linearVelocity = Vector3.zero;
            isGrounded = true;
        }

        transform.position = position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}
