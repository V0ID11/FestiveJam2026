using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SantaVision : MonoBehaviour
{
    public TextMeshProUGUI endGameText;
    public GameObject endGameScreen;

    void OnTriggerEnter2D(Collider2D collider){
        
        Inventory inv = collider.gameObject.GetComponent<Inventory>();
        if (!inv.isHiding){endGameText.text = "SANTA CAUGHT YOU";
        endGameScreen.SetActive(true);
          }
              
    }
}
