using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData item;
    [SerializeField, Min(1)] private int amount = 1;
    [SerializeField] private Inventory targetInventory;
    [SerializeField] private bool destroyAfterPickup = true;

    private void Reset()
    {
        Collider pickupCollider = GetComponent<Collider>();
        pickupCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        Inventory inventory = other.GetComponentInParent<Inventory>();
        if (inventory == null)
        {
            inventory = targetInventory;
        }

        if (inventory == null)
        {
            inventory = FindObjectOfType<Inventory>();
        }

        Pickup(inventory);
    }

    public void Pickup()
    {
        Inventory inventory = targetInventory;
        if (inventory == null)
        {
            inventory = FindObjectOfType<Inventory>();
        }

        Pickup(inventory);
    }

    private void Pickup(Inventory inventory)
    {
        if (item == null)
        {
            Debug.LogWarning("ItemPickup has no ItemData assigned.", this);
            return;
        }

        if (inventory != null)
        {
            inventory.AddItem(item, amount);
        }
        else
        {
            GameEvents.RaiseItemCollected(item, amount);
        }

        if (destroyAfterPickup)
        {
            Destroy(gameObject);
        }
    }
}
