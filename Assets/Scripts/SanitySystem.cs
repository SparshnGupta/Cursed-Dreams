using UnityEngine;
using System;

public class SanitySystem : MonoBehaviour
{
    [Header("Sanity Settings")]
    public float maxSanity = 100f;
    public float currentSanity;
    public float drainRatePerSecond = 1f; // base drain in dark rooms

    public static event Action<float, float> OnSanityChanged; // current, max

    void Awake()
    {
        currentSanity = maxSanity;
    }

    void Update()
    {
        // Placeholder drain for testing - we'll hook this to "in dark room" later
        // Comment this out if you don't want constant drain yet
        // DrainSanity(drainRatePerSecond * Time.deltaTime);
    }

    public void DrainSanity(float amount)
    {
        currentSanity = Mathf.Clamp(currentSanity - amount, 0, maxSanity);
        OnSanityChanged?.Invoke(currentSanity, maxSanity);

        if (currentSanity <= 0)
        {
            Debug.Log("Sanity reached 0 - Game Over");
            // We'll hook this to GameManager's lose condition later
        }
    }

    public void RestoreSanity(float amount)
    {
        currentSanity = Mathf.Clamp(currentSanity + amount, 0, maxSanity);
        OnSanityChanged?.Invoke(currentSanity, maxSanity);
    }
}