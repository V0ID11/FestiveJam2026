using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    InputAction interactAction;

    Interactable currentInteractable;
    public Interactable activeHidingInteractable;
    bool interactRequested;

    void Start()
    {
        if (InputSystem.actions != null)
        {
            interactAction = InputSystem.actions.FindAction("Interact");
        }
    }

    void Update()
    {
        if (interactAction != null && interactAction.WasPressedThisFrame())
        {
            interactRequested = true;
        }
    }

    void FixedUpdate()
    {
        if (!interactRequested) return;
        interactRequested = false;

        // If currently hiding in a wardrobe/spot, always target that interactable first
        Interactable target = activeHidingInteractable != null ? activeHidingInteractable : currentInteractable;

        if (target != null)
        {
            target.UseAction(gameObject);
        }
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
        if (activeHidingInteractable != null) return;

        if (collision.TryGetComponent(out Interactable found) && found == currentInteractable)
        {
            currentInteractable = null;
        }
    }
}