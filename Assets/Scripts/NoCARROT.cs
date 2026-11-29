using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NoCARROT : MonoBehaviour
{
    public TextMeshProUGUI endGameText;
    public GameObject endGameScreen;

    void OnTriggerEnter2D(Collider2D collider){
        
        Inventory inv = collider.gameObject.GetComponent<Inventory>();
        if (!inv.isHiding){endGameText.text = "The Reindeer ran out of energy\n bring a carrot for them";
        endGameScreen.SetActive(true);
          }
              
    }
}
