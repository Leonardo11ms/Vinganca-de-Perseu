
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject indicador;
    public GameObject indicador2;

    void Start()
    {
        indicador.SetActive(false);
        indicador2.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        indicador.SetActive(true);
        indicador2.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        indicador.SetActive(false);
        indicador2.SetActive(false);
    }
}
