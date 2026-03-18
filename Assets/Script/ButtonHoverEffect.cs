using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHoverEffect : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    private Image img;
    public Color normalColor = Color.white;
    public Color hoverColor = Color.yellow;

    private void Awake()
    {
        img = GetComponent<Image>();
        img.color = normalColor;
    }

    public void OnSelect(BaseEventData eventData)
    {
        img.color = hoverColor;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        img.color = normalColor;
    }
}
