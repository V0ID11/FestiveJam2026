using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    InputAction jumpAction;
    InputAction moveAction;

    public float JumpVelocity;
    public float moveSpeed;
    public bool grounded = false;

    public GameObject camera;

    public float lookAheadDistance = 3f;
    public float cameraSmoothSpeed = 5f;
    public Vector2 baseOffset = new Vector2(0f, 1f); 

    Rigidbody2D rb;
    float currentLookAheadX;
    float lastMoveDirection = 1f;
    float cameraZ;

    void Start()
    {
        jumpAction = InputSystem.actions.FindAction("Jump");
        moveAction = InputSystem.actions.FindAction("Move");

        rb = GetComponent<Rigidbody2D>();

        if (camera != null)
        {
            cameraZ = camera.transform.position.z;
        }
    }

    void FixedUpdate()
    {
        if (jumpAction.triggered && grounded)
        {
            Debug.Log("Jumped");
            rb.AddForce(new Vector2(0, JumpVelocity));
        }

        Vector2 currentVelocity = rb.linearVelocity;
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector2 newVelocity = new Vector2(moveInput.x * moveSpeed, currentVelocity.y);
        rb.linearVelocity = newVelocity;

        
        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            lastMoveDirection = Mathf.Sign(rb.linearVelocity.x);
        }
    }

    void LateUpdate()
    {
        if (camera == null) return;

        
        float targetLookAheadX = lastMoveDirection * lookAheadDistance;
        currentLookAheadX = Mathf.Lerp(currentLookAheadX, targetLookAheadX, cameraSmoothSpeed * Time.deltaTime);

        
        Vector3 targetCamPos = new Vector3(
            transform.position.x + baseOffset.x + currentLookAheadX,
            transform.position.y + baseOffset.y,
            cameraZ
        );

        camera.transform.position = targetCamPos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        grounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        grounded = false;
    }
}