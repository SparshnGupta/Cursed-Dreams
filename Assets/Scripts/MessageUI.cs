using System.Collections;
using UnityEngine;
using TMPro;

public class MessageUI : MonoBehaviour
{
    public static MessageUI Instance;

    private TextMeshProUGUI text;
    private Coroutine hideRoutine;

    void Awake()
    {
        Instance = this;
        text = GetComponent<TextMeshProUGUI>();
        text.text = "";
    }

    // Call this from any script: MessageUI.Say("Hello");
    public static void Say(string message, float duration = 3f)
    {
        if (Instance == null) return;
        Instance.Show(message, duration);
    }

    void Show(string message, float duration)
    {
        text.text = message;
        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfter(duration));
    }

    IEnumerator HideAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        text.text = "";
    }
}