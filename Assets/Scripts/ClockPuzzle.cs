using UnityEngine;
using UnityEngine.Events;

public class ClockPuzzle : MonoBehaviour, IInteractable
{
    [Range(1, 12)]
    public int correctHour = 3;

    public int currentHour = 12;
    public UnityEvent onSolved;   // lets you wire up what happens in the Inspector

    private bool solved = false;

    public string Prompt => solved ? "The clock is still" : "Turn the clock hands";

    public void Interact()
    {
        if (solved) return;

        currentHour = currentHour % 12 + 1;   // 12 -> 1 -> 2 ... -> 12
        MessageUI.Say("The clock reads " + currentHour + " o'clock.", 2f);

        if (currentHour == correctHour)
        {
            solved = true;
            MessageUI.Say("Click. Something shifts in the walls...", 3f);
            onSolved.Invoke();
        }
    }
}