using UnityEngine;

public sealed class BoardLayout
{
    private readonly int width, height;
    private readonly float spacing;

    public BoardLayout(int width, int height, float spacing)
    {
        this.width = width; this.height = height; this.spacing = spacing;
    }

    public float Spacing { get { return spacing; } }

    public Vector3 ToWorld(int x, int y)
    {
        float offsetX = (width - 1) * spacing / 2f;
        float offsetY = (height - 1) * spacing / 2f;
        return new Vector3(x * spacing - offsetX, y * spacing - offsetY, 0f);
    }

    public Vector3 ToWorld(Coord c) { return ToWorld(c.X, c.Y); }
}