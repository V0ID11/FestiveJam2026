using UnityEngine;

public class StairGoUpInteract : Interactable
{
    public GameObject target;
    public GameObject santa;

    public GameObject santaTarget;
     public override void UseAction(GameObject player){
        player.transform.position = target.transform.position;
        santa.transform.position = new Vector2(santa.transform.position.x, santaTarget.transform.position.y);
    }
}
