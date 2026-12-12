
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image itemIcon;

    public void SetItem(ItemData item)
    {
        if (item == null)
        {
            itemIcon.enabled = false;
            itemIcon.sprite = null;
            return;
        }

        itemIcon.sprite = item.itemIcon;
        itemIcon.enabled = item.itemIcon != null;
    }
}
