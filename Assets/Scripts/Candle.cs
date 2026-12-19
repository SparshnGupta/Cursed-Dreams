using UnityEngine;

public class Candle : MonoBehaviour, IInteractable
{
    public CandlePuzzle puzzle;
    public string candleName = "red candle";
    public Color candleColor = Color.red;

    public bool IsLit { get; private set; }

    private SpriteRenderer sr;

    public string Prompt => IsLit ? "Already lit" : "Light the " + candleName;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        SetLit(false);
    }

    public void Interact()
    {
        if (IsLit) return;
        puzzle.TryLight(this);
    }

    public void SetLit(bool lit)
    {
        IsLit = lit;
        // Unlit = dim version of its color, lit = full brightness
        sr.color = lit ? candleColor : candleColor * 0.35f;
    }
}