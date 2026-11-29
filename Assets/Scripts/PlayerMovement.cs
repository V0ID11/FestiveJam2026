using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    InputAction jumpAction;
    InputAction moveAction;


    public float jumpVelocity = 10f;
    public float moveSpeed = 6f;
    public bool grounded = false;

    public GameObject cam;

    public float lookAheadDistance = 3f;
    public float cameraSmoothSpeed = 5f;
    public Vector2 baseOffset = new Vector2(0f, 1f);

    Rigidbody2D rb;
    float currentLookAheadX;
    float lastMoveDirection = 1f;
    float cameraZ;
    GameObject mostRecentCollision;

    Interactable currentInteractable;
    bool jumpRequested;
    bool interactRequested;
    public SpriteRenderer sprite;
    bool CurrentDirection = true;

    void Start()
    {
        if (InputSystem.actions != null)
        {
            jumpAction = InputSystem.actions.FindAction("Jump");
            moveAction = InputSystem.actions.FindAction("Move");
            
        }

        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        if (cam != null)
        {
            cameraZ = cam.transform.position.z;
        }
    }

    void Update()
    {
        if (jumpAction != null && jumpAction.WasPressedThisFrame())
        {
            jumpRequested = true;
        }

        
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        if (jumpRequested)
        {
            jumpRequested = false;
            if (grounded)
            {
                Debug.Log("Jumped");
                rb.AddForce(new Vector2(0f, jumpVelocity), ForceMode2D.Impulse);
                grounded = false;
            }
        }

       

        float moveX = moveAction != null ? moveAction.ReadValue<Vector2>().x : 0f;
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            lastMoveDirection = Mathf.Sign(rb.linearVelocity.x);
            if (lastMoveDirection > 0){
                sprite.flipX = false;
            } else {
                sprite.flipX = true;
            }
        }
    }

    void LateUpdate()
    {
        if (cam == null) return;

        float targetLookAheadX = lastMoveDirection * lookAheadDistance;
        currentLookAheadX = Mathf.Lerp(currentLookAheadX, targetLookAheadX, cameraSmoothSpeed * Time.deltaTime);

        Vector3 targetCamPos = new Vector3(
            transform.position.x + baseOffset.x + currentLookAheadX,
            transform.position.y + baseOffset.y,
            cameraZ
        );

        cam.transform.position = targetCamPos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        grounded = true;
        mostRecentCollision = collision.gameObject;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject != mostRecentCollision){
            return;
        }
        grounded = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Interactable found))
        {
            currentInteractable = found;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Interactable found) && found == currentInteractable)
        {
            currentInteractable = null;
        }
    }
}