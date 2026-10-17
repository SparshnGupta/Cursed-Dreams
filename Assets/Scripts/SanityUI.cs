using UnityEngine;
using UnityEngine.UI;

public class SanityUI : MonoBehaviour
{
    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void OnEnable()
    {
        SanitySystem.OnSanityChanged += UpdateBar;
    }

    void OnDisable()
    {
        SanitySystem.OnSanityChanged -= UpdateBar;
    }

    void UpdateBar(float current, float max)
    {
        slider.maxValue = max;
        slider.value = current;
    }
}