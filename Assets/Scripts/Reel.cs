using UnityEngine;
using UnityEngine.UI;

// Five reusable tiles cover the window and its two hidden edges.
public sealed class Reel
{
    readonly RawImage[] tiles = new RawImage[5];
    readonly Texture[] symbols;
    int start, distance;

    public Reel(RectTransform window, Texture[] symbols, int initial)
    {
        this.symbols = symbols;
        window.gameObject.AddComponent<RectMask2D>();
        for (int i = 0; i < tiles.Length; i++)
        {
            var tile = new GameObject("Symbol", typeof(RawImage)).GetComponent<RawImage>();
            tile.transform.SetParent(window, false);
            tile.rectTransform.sizeDelta = new Vector2(96, 96);
            tile.raycastTarget = false;
            tiles[i] = tile;
        }
        start = initial;
        Draw(0);
    }

    public void Plan(int target, int reelIndex)
    {
        start = (start + distance) % symbols.Length;
        distance = (3 + reelIndex) * symbols.Length + (target - start + symbols.Length) % symbols.Length;
    }

    public void Animate(float progress)
    {
        // Smooth acceleration and braking, then a short damped mechanical rebound.
        float t = Mathf.Clamp01(progress / .88f);
        float position = distance * t * t * (3 - 2 * t);
        if (progress > .88f)
        {
            float bounce = Mathf.Clamp01((progress - .88f) / .12f);
            position = distance + .12f * Mathf.Sin(bounce * Mathf.PI) * (1 - bounce);
        }
        Draw(progress >= 1 ? distance : position);
    }

    void Draw(float position)
    {
        int whole = Mathf.FloorToInt(position);
        for (int i = 0; i < tiles.Length; i++)
        {
            int row = i - 2;
            tiles[i].texture = symbols[(start + whole + row + symbols.Length) % symbols.Length];
            tiles[i].rectTransform.anchoredPosition = new Vector2(0, (row - (position - whole)) * 100);
        }
    }
}
