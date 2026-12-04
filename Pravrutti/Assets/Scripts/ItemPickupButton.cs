

using UnityEngine;

public class ItemPickupButton : MonoBehaviour
{
    [Header("Item References")]
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private ItemData itemToPickUp;

    [Header("Pickup Objects")]
    [SerializeField] private GameObject lighterInScene;

    public void PickUpItem()
    {
        if (inventoryManager == null || itemToPickUp == null)
        {
            Debug.LogError("Missing inventory or item reference!");
            return;
        }

        bool itemAdded = inventoryManager.AddItem(itemToPickUp);

        if (itemAdded)
        {
            Debug.Log("Lighter collected!");

            // Make the lighter disappear.
            if (lighterInScene != null)
            {
                lighterInScene.SetActive(false);
            }

            // Make the pickup button disappear.
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("Inventory is full!");
        }
    }
}
