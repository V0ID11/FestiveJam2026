using UnityEngine;

public class CheckForReindeerFall : MonoBehaviour
{
    public GameObject reindeerGameObject;
    bool ReindeerFall = false;
    float positionY;

    public GameObject deadReindeerPrefab;
    public Transform spawnTarget;

    void OnTriggerEnter2D(Collider2D collider){
        if (collider.gameObject.name == "Player"){}
            Inventory inv = collider.gameObject.GetComponent<Inventory>();
            if (!inv.hasCarrot){
                ReindeerFall = true;
                Instantiate(deadReindeerPrefab, spawnTarget);
            }
    }

    void FixedUpdate(){
        if (ReindeerFall){
            positionY = reindeerGameObject.transform.position.y;

            reindeerGameObject.transform.position = new Vector2(reindeerGameObject.transform.position.x, positionY - 0.1f);
            
        }
    }
}
