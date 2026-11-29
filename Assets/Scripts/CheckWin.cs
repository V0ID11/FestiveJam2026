using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CheckWin : MonoBehaviour
{
    public TextMeshProUGUI winScreenText;
    public GameObject winScreen;

    void OnTriggerEnter2D(Collider2D collider){
        if (collider.gameObject.name == "Player"){}
            Inventory inv = collider.gameObject.GetComponent<Inventory>();
            if (inv.hasGifts){winScreenText.text = "You Acquired The Gifts And Got Them Back";
            winScreen.SetActive(true);
            }
    }
              
    }


