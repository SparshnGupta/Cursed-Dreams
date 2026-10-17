using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    [Header("Item Settings")]
    public string itemName = "BrassKey";
    public string promptText = "Pick up item";
    public bool addToInventory = true;

    [Header("Sanity Restore (optional)")]
    public bool restoresSanity = false;
    public float sanityAmount = 20f;

    public string Prompt => promptText;

    public void Interact()
    {
        if (addToInventory)
        {
            Inventory inventory = FindFirstObjectByType<Inventory>();
            if (inventory != null)
                inventory.AddItem(itemName);
        }

        if (restoresSanity)
        {
            SanitySystem sanity = FindFirstObjectByType<SanitySystem>();
            if (sanity != null)
                sanity.RestoreSanity(sanityAmount);
        }

        Destroy(gameObject);
    }
}