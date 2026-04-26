using UnityEngine;
using UnityEngine.EventSystems;

public class Shovel_Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        Side_UI_Manager.instance.shovel_PopUp.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Side_UI_Manager.instance.shovel_PopUp.SetActive(false);
    }
}
