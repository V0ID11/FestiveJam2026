using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StepOnLego : MonoBehaviour
{
    public TextMeshProUGUI endGameText;
    public GameObject endGameScreen;

    void OnTriggerEnter2D(Collider2D collider){
        endGameText.text = "LEGO OUCH!\n You Woke Up The House";
        endGameScreen.SetActive(true);
    }
}
