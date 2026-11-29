using UnityEngine;

public class PickupInteractable : Interactable
{
    public bool isKey;
    public bool isCarrot;
    public bool isGift;

    public override void UseAction(GameObject player){
        Inventory inv = player.GetComponent<Inventory>();
        if (isKey){
            inv.hasKey = true;
        } else if (isCarrot){
            inv.hasCarrot = true;
        } else if (isGift){
            inv.hasGifts = true;
        }
        Destroy(gameObject);
    }
}
