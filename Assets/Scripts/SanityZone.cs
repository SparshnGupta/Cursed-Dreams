using UnityEngine;

public class SanityZone : MonoBehaviour
{
    [Tooltip("Positive drains sanity, negative restores it (use for safe rooms)")]
    public float drainPerSecond = 2f;

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SanitySystem sanity = other.GetComponent<SanitySystem>();
            if (sanity == null) return;

            if (drainPerSecond > 0)
                sanity.DrainSanity(drainPerSecond * Time.deltaTime);
            else
                sanity.RestoreSanity(-drainPerSecond * Time.deltaTime);
        }
    }
}