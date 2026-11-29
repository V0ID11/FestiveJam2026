using UnityEngine;

public class StairGoUpInteract : Interactable
{
    public GameObject target;
     public override void UseAction(GameObject player){
        player.transform.position = target.transform.position;
    }
}
