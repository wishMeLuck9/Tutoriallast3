using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float acceleration = 25f;

    [Header("Jump")]
    [SerializeField] private bool enableJump = true;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float groundCheckDistance = 0.7f;
    [SerializeField] private LayerMask groundMask = ~0;

    [Header("Bounds")]
    [SerializeField] private float xRange = 9.5f;
    [SerializeField] private float zRange = 9.5f;
    [SerializeField] private float minY = -5f;

    private Rigidbody playerRb;
    private Vector2 moveInput;
    private bool jumpRequested;
    private bool isGrounded;

    private void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerRb.mass = 1f;
        playerRb.linearDamping = 4f;
        playerRb.angularDamping = 4f;
        playerRb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        ReadInput();
        ConstrainPlayerPosition();
    }

    private void FixedUpdate()
    {
        UpdateGroundedState();
        MovePlayer();
        TryJump();
    }

    private void ReadInput()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        if (enableJump && Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
    }

    private void MovePlayer()
    {
        Vector3 desiredVelocity = new Vector3(moveInput.x, 0f, moveInput.y).normalized * moveSpeed;
        Vector3 currentVelocity = playerRb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        Vector3 velocityDelta = desiredVelocity - horizontalVelocity;

        Vector3 accelerationStep = Vector3.ClampMagnitude(velocityDelta * acceleration, acceleration);
        playerRb.AddForce(accelerationStep, ForceMode.Acceleration);
    }

    private void TryJump()
    {
        if (!enableJump)
        {
            jumpRequested = false;
            return;
        }

        if (jumpRequested && isGrounded)
        {
            Vector3 velocity = playerRb.linearVelocity;
            velocity.y = 0f;
            playerRb.linearVelocity = velocity;
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        jumpRequested = false;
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
        }

        transform.position = position;
    }

    private void UpdateGroundedState()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore);
    }

    public bool ApplyTopDownDefaults(float arenaHalfX = 9.5f, float arenaHalfZ = 9.5f, bool allowJump = false)
    {
        bool changed = false;
        changed |= SetFieldIfChanged(ref moveSpeed, 7f);
        changed |= SetFieldIfChanged(ref acceleration, 25f);
        changed |= SetFieldIfChanged(ref enableJump, allowJump);
        changed |= SetFieldIfChanged(ref xRange, Mathf.Max(1f, arenaHalfX));
        changed |= SetFieldIfChanged(ref zRange, Mathf.Max(1f, arenaHalfZ));
        changed |= SetFieldIfChanged(ref minY, -5f);
        return changed;
    }

    private static bool SetFieldIfChanged<T>(ref T field, T value)
    {
        if (Equals(field, value))
        {
            return false;
        }

        field = value;
        return true;
    }
}
