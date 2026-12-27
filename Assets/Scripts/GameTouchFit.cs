using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// (2026-12-26 #TOUCH-EDGES1) Puts the finger buttons on the black bars beside the picture, not over it.
/// <para>A phone is wider than 16:9: the game shows its 16:9 picture in the middle and there is black at both sides. The buttons go
/// to the edge of the screen and get a little smaller, only as much as they need to fit there, so the picture stays free. The page
/// already leaves out the part of the screen where a phone has its camera and its round corners.</para>
/// <para>Buttons at the bottom of a side keep their drawing (one smaller group). Buttons at the top go in rows, from the edge.
/// With no bars, or bars too thin for a thumb, every button stays where the game drew it.</para>
/// <para>Shared file: the same, byte for byte, in every game that has it.</para>
/// </summary>
public sealed class GameTouchFit
{
    private const float Edge = 16f;           // units (1080 = the height of the screen) from the edge of the screen
    private const float Gap = 14f;            // between the buttons and the picture
    private const float ThinnestBar = 160f;   // a bar under this has no room for a thumb
    private const float Smallest = 0.75f;     // of its drawn size

    private sealed class Item
    {
        public RectTransform rect;
        public Vector2 position, anchor, size;
        public Vector3 scale;
        public bool chosen;                   // its place on a bar was chosen by hand
        public Vector2 chosenPosition;
        public float chosenScale;
        public float outer;                   // from the edge of the screen to its near side
    }

    private readonly List<Item> items = new List<Item>();
    private readonly List<Item> group = new List<Item>();
    private RectTransform root;
    private float lastBar = -1f;
    private Vector2 lastSize;

    /// <summary>Forgets every button (they were built again).</summary>
    public void Clear()
    {
        items.Clear();
        root = null;
        lastBar = -1f;
    }

    public void Add(RectTransform rect)
    {
        if (rect != null)
            Add(rect, rect.sizeDelta);
    }

    /// <summary>A button, or a group of them with one parent: the size is what the whole group takes.</summary>
    public void Add(RectTransform rect, Vector2 size)
    {
        if (rect == null)
            return;
        items.Add(new Item { rect = rect, position = rect.anchoredPosition, anchor = rect.anchorMin, scale = rect.localScale, size = size });
        lastBar = -1f;
    }

    /// <summary>A button with its own place on a bar, for a game with more buttons than a bar can hold as they are drawn.</summary>
    public void Add(RectTransform rect, Vector2 positionOnBar, float scaleOnBar)
    {
        if (rect == null)
            return;
        Add(rect);
        Item item = items[items.Count - 1];
        item.chosen = true;
        item.chosenPosition = positionOnBar;
        item.chosenScale = scaleOnBar;
    }

    /// <summary>Once a frame. bar = the width of the black at one side, as a part of the width of the screen (0 = none).</summary>
    public void Keep(float bar)
    {
        if (items.Count == 0 || items[0].rect == null)
            return;
        if (root == null)
        {
            Canvas canvas = items[0].rect.GetComponentInParent<Canvas>();
            if (canvas == null)
                return;
            root = (RectTransform)canvas.rootCanvas.transform;
        }
        Vector2 size = root.rect.size;
        if (Mathf.Approximately(bar, lastBar) && size == lastSize)
            return;
        lastBar = bar;
        lastSize = size;

        for (int i = 0; i < items.Count; i++)
        {
            Item item = items[i];
            if (item.rect == null)
                continue;
            item.rect.anchoredPosition = item.position;
            item.rect.localScale = item.scale;
        }
        float room = bar * size.x;
        if (room < ThinnestBar)
            return;
        room -= Gap;
        for (int side = 0; side < 2; side++)
        {
            Bottom(side == 1, room);
            Top(side == 1, room);
        }
    }

    private void Collect(bool right, bool top)
    {
        group.Clear();
        for (int i = 0; i < items.Count; i++)
        {
            Item item = items[i];
            if (item.rect == null || Mathf.Approximately(item.anchor.x, 0.5f) || item.anchor.x > 0.5f != right || item.anchor.y > 0.5f != top)
                continue;
            if (item.chosen)
            {
                item.rect.anchoredPosition = item.chosenPosition;
                item.rect.localScale = item.scale * item.chosenScale;
                continue;
            }
            Vector2 pivot = item.rect.pivot;
            item.outer = right ? -(item.position.x + (1f - pivot.x) * item.size.x) : item.position.x - pivot.x * item.size.x;
            group.Add(item);
        }
    }

    private void Bottom(bool right, float room)
    {
        Collect(right, false);
        if (group.Count == 0)
            return;
        float outer = float.MaxValue, inner = 0f, low = float.MaxValue;
        for (int i = 0; i < group.Count; i++)
        {
            Item item = group[i];
            outer = Mathf.Min(outer, item.outer);
            inner = Mathf.Max(inner, item.outer + item.size.x);
            low = Mathf.Min(low, item.position.y - item.rect.pivot.y * item.size.y);
        }
        float edge = Mathf.Min(outer, Edge);
        float scale = Mathf.Clamp((room - edge) / Mathf.Max(1f, inner - outer), Smallest, 1f);
        for (int i = 0; i < group.Count; i++)
        {
            Item item = group[i];
            float y = item.position.y - item.rect.pivot.y * item.size.y;
            Put(item, right, edge + (item.outer - outer) * scale, low + (y - low) * scale + item.rect.pivot.y * item.size.y * scale, scale);
        }
    }

    private void Top(bool right, float room)
    {
        Collect(right, true);
        if (group.Count == 0)
            return;
        group.Sort((a, b) => a.outer.CompareTo(b.outer));
        float edge = Mathf.Min(group[0].outer, Edge), x = edge, down = 0f, tallest = 0f;
        for (int i = 0; i < group.Count; i++)
        {
            Item item = group[i];
            if (x > edge && x + item.size.x > room)
            {
                x = edge;
                down += tallest + Edge;
                tallest = 0f;
            }
            Put(item, right, x, item.position.y - down, 1f);
            x += item.size.x + Edge;
            tallest = Mathf.Max(tallest, item.size.y);
        }
    }

    private static void Put(Item item, bool right, float outer, float y, float scale)
    {
        float pivot = item.rect.pivot.x, width = item.size.x * scale;
        item.rect.localScale = item.scale * scale;
        item.rect.anchoredPosition = new Vector2(right ? -(outer + (1f - pivot) * width) : outer + pivot * width, y);
    }
}
