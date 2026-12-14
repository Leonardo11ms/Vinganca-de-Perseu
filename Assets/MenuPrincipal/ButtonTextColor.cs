
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonTextColor : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public TMP_Text texto;

    public Color corNormal = Color.white;
    public Color corPressionada = Color.gray;

    public void OnPointerDown(PointerEventData eventData)
    {
        texto.color = corPressionada;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        texto.color = corNormal;
    }
}
