using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] float moveSpeed = 5f;
    [SerializeField, Min(0f)] float rotationSpeed = 360f;
    [SerializeField, Min(1f)] float sprintMultiplier = 1.5f;
    [SerializeField] Transform mainCameraTransform;
    Vector3 moveInput;
    Rigidbody playerRigidbody;
    bool isSprinting;
    private void Awake()
    {
        if(!gameObject.TryGetComponent<Rigidbody>(out playerRigidbody))
        {
            throw new MissingComponentException("当前物体没有挂载Rigidbody");
        }
    }
    private void Update()
    {
        moveInput =  ReadInput();
    }

    private void FixedUpdate()
    {
        Move();
        Rotate();
    }

    private Vector3 ReadInput()
    {
        Vector3 direction = Vector3.zero;
        if (Input.GetKey(KeyCode.W))
        {
            direction += Vector3.forward;
        }
        if (Input.GetKey(KeyCode.A))
        {
            direction += Vector3.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            direction += Vector3.right;
        }
        if (Input.GetKey(KeyCode.S))
        {
            direction += Vector3.back;
        }
        isSprinting = Input.GetKey(KeyCode.LeftShift);
        direction = Vector3.ClampMagnitude(direction, 1f);
        if (mainCameraTransform != null)
        {
            direction = GetCameraRelativeDirection(direction);
        }
        return direction;
    }

    private void Move()
    {
        float currentSpeed = isSprinting
            ? moveSpeed * sprintMultiplier
            : moveSpeed;
        Vector3 velocity = currentSpeed * moveInput;
        velocity.y = playerRigidbody.velocity.y;
        playerRigidbody.velocity = velocity;
    }

    private void Rotate()
    {
        if(moveInput == Vector3.zero)
        {
            return;
        }
        Quaternion targetRotation = Quaternion.LookRotation(moveInput);
        Quaternion nextRotation = Quaternion.RotateTowards(
            playerRigidbody.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime);
        playerRigidbody.MoveRotation(nextRotation);
    }

    private Vector3 GetCameraRelativeDirection(Vector3 inputDirection)
    {
        Vector3 forward = Vector3.ProjectOnPlane(mainCameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Quaternion.Euler(0, 90, 0) * forward;
        return inputDirection.z * forward + inputDirection.x * right;
    }
}
