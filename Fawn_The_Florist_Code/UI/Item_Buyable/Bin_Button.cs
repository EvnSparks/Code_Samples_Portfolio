using UnityEngine;
using UnityEngine.EventSystems;

public class Bin_Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        Side_UI_Manager.instance.bin_PopUp.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Side_UI_Manager.instance.bin_PopUp.SetActive(false);
    }
}
