
using UnityEngine;
using UnityEngine.EventSystems;

public class CursorHoverTarget : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public CursorManager cursorManager;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (cursorManager != null)
        {
            cursorManager.SetInspectCursor();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (cursorManager != null)
        {
            cursorManager.SetNormalCursor();
        }
    }
}
