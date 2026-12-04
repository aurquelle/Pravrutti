using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int inventorySize = 8;

    [Header("Inventory UI")]
    [SerializeField] private InventorySlotUI[] inventorySlots;

    private ItemData[] items;

    private void Awake()
    {
        items = new ItemData[inventorySize];

        UpdateInventoryUI();
    }

    public bool AddItem(ItemData item)
    {
        if (item == null)
        {
            Debug.LogWarning("Tried to add an empty item!");
            return false;
        }

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null)
            {
                items[i] = item;
                UpdateInventoryUI();

                Debug.Log("Collected: " + item.itemName);
                return true;
            }
        }

        Debug.Log("Inventory is full!");
        return false;
    }

    private void UpdateInventoryUI()
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i] != null)
            {
                if (i < items.Length)
                    inventorySlots[i].SetItem(items[i]);
                else
                    inventorySlots[i].SetItem(null);
            }
        }
    }

    public int GetCollectedItemCount()
    {
        int count = 0;

        foreach (ItemData item in items)
        {
            if (item != null)
                count++;
        }

        return count;
    }
}
