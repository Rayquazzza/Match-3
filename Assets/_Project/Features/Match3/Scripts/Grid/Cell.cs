using UnityEngine;

public class Cell 
{
    private Vector2Int _position;
    public Vector2Int Position {  get { return _position; } }

    public bool IsEmpty { get; private set; }

    public Cell(int x, int y)
    {
        _position = new Vector2Int(x, y);
    }

    public Cell(Vector2Int position)
    {
        _position = position;

    }
}
