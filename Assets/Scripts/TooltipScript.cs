using UnityEngine;
using TMPro;


public class TooltipScript : MonoBehaviour
{
    //on player collision of certain class of colliders
    // get child of the collider they hit
    // show that text
    // float that text
    

void OnTriggerEnter2D(Collider2D collider)
{
    tooltip = collider.GetComponentInChildren<TextMeshPro>(true);

    if (tooltip == null)
    {
        return;
    }

    tooltip.gameObject.SetActive(true);
    startPos = tooltip.transform.localPosition;
}

void Update()
{
    if (tooltip != null)
    {
        float distance = Mathf.Sin(Time.time * speed) * height;
        tooltip.transform.localPosition = startPos + Vector3.up * distance;
    }
}

}
