using UnityEngine;

public class WardrobeInteractable : Interactable
{
    private Transform hideSpot;

    private GameObject hidingPlayer;
    public bool isHiding = false;

    public override void UseAction(GameObject player)
    {
        if (player == null) return;

        if (!isHiding)
        {
            EnterWardrobe(player);
        }
        else if (player == hidingPlayer)
        {
            ExitWardrobe(player);
        }
    }

    private void EnterWardrobe(GameObject player)
    {
        hidingPlayer = player;
        isHiding = true;

        if (hideSpot != null)
        {
            player.transform.position = hideSpot.position;
        }

        if (player.TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
            
        }

        if (player.TryGetComponent(out PlayerMovement movement))
        {
            movement.enabled = false;
        }
        if (player.TryGetComponent(out Inventory inv))
        {
            inv.isHiding = true;
        }

        foreach (var renderer in player.GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.enabled = false;
        }

        Debug.Log("Entered wardrobe");
    }

    private void ExitWardrobe(GameObject player)
    {
        // if (player.TryGetComponent(out Rigidbody2D rb))
        // {
        //     rb.simulated = true;
        // }

        if (player.TryGetComponent(out PlayerMovement movement))
        {
            movement.enabled = true;
        }
        if (player.TryGetComponent(out Inventory inv))
        {
            inv.isHiding = false;
        }

        foreach (var renderer in player.GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.enabled = true;
        }

        isHiding = false;
        hidingPlayer = null;

        Debug.Log("Exited wardrobe");
    }
}