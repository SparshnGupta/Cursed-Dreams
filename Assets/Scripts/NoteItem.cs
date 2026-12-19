using UnityEngine;

public class NoteItem : MonoBehaviour, IInteractable
{
    [TextArea]
    public string noteText = "The clock stopped at 3 o'clock...";

    public string Prompt => "Read note";

    public void Interact()
    {
        MessageUI.Say(noteText, 6f);
    }
}