using UnityEngine;
using UnityEngine.Events;

public class CandlePuzzle : MonoBehaviour
{
    [Tooltip("Drag the candles here in the CORRECT order")]
    public Candle[] correctOrder;
    public float sanityPenalty = 10f;
    public UnityEvent onSolved;

    private int progress = 0;
    private bool solved = false;

    public void TryLight(Candle candle)
    {
        if (solved) return;

        if (candle == correctOrder[progress])
        {
            candle.SetLit(true);
            progress++;

            if (progress >= correctOrder.Length)
            {
                solved = true;
                MessageUI.Say("The candles flare together. Something stirs...", 3f);
                onSolved.Invoke();
            }
        }
        else
        {
            MessageUI.Say("The flames gutter out. That was the wrong order...", 3f);

            foreach (Candle c in correctOrder)
                c.SetLit(false);
            progress = 0;

            SanitySystem sanity = FindFirstObjectByType<SanitySystem>();
            if (sanity != null)
                sanity.DrainSanity(sanityPenalty);
        }
    }
}