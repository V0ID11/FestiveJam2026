using UnityEngine;

public class LadderInteractable : Interactable
{
    GameObject collided;
    bool inContact = false;
    bool goUp = false;

    public float ladderVelocity;

    Rigidbody2D rb;

    public override void UseAction(GameObject player){
        Debug.Log("action");
        rb = collided.GetComponent<Rigidbody2D>();
        Inventory inv = collided.GetComponent<Inventory>();
        if (inv.hasKey){goUp = true;}
        
    }

    void OnTriggerEnter2D(Collider2D collision){
        collided = collision.gameObject;
        inContact = true;
    }
    void OnTriggerExit2D(Collider2D collision){
        collided = null;
        inContact = false;
        goUp = false;
    }

    void FixedUpdate(){
        if (goUp && inContact){
            rb.linearVelocity = new Vector2(0, ladderVelocity);
        }
    }

}
