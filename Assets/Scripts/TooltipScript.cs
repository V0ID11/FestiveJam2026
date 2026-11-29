using UnityEngine;
using TMPro;


public class TooltipScript : MonoBehaviour
{
    public float speed;
    public float height;
    private Vector3 startPos;
    private TextMeshPro tooltip;

void OnTriggerEnter2D(Collider2D collider)
{
    tooltip = collider.GetComponentInChildren<TextMeshPro>(true);
    Debug.Log("Collided with box");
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
