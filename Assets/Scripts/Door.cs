using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [Header("Door Settings")]
    public bool requiresKey = false;
    public string requiredKeyName = "BrassKey";
    public bool consumeKeyOnUse = false;

    private bool isOpen = false;
    private bool isUnlocked = false;
    private SpriteRenderer spriteRenderer;
    private Collider2D doorCollider;

    public string Prompt
    {
        get
        {
            if (requiresKey && !isUnlocked) return "Locked - requires " + requiredKeyName;
            return isOpen ? "Close" : "Open";
        }
    }

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        doorCollider = GetComponent<Collider2D>();
    }

    public void Interact()
    {
        if (requiresKey && !isUnlocked)
        {
            Inventory inventory = FindFirstObjectByType<Inventory>();
            if (inventory != null && inventory.HasItem(requiredKeyName))
            {
                isUnlocked = true;
                Debug.Log("Unlocked with " + requiredKeyName);

                if (consumeKeyOnUse)
                    inventory.RemoveItem(requiredKeyName);
            }
            else
            {
                Debug.Log("Locked - requires " + requiredKeyName);
                return;
            }
        }

        isOpen = !isOpen;

        if (spriteRenderer != null)
            spriteRenderer.color = isOpen ? new Color(1, 1, 1, 0.3f) : Color.white;

        if (doorCollider != null)
            doorCollider.enabled = !isOpen;

        Debug.Log(isOpen ? "Door opened" : "Door closed");
    }
}