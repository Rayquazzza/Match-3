using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(fileName = "NewItemData", menuName = "Match3/GridItemData")]

public abstract class GridItemData : ScriptableObject
{
    public string itemName;
    public GameObject prefab;
    public Sprite icon;

    public bool isMovable;
    public bool isMatchable;

    public abstract Piece CreatePiece(Coord coord);
}
