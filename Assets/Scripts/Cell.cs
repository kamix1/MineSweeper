
using UnityEngine;

public class Cell
{
    public enum Type
    {
        invalid,
        empty,
        number,
        bomb
    }

    public Type type;
    public Vector3Int cellPosition;
    public int numberOfBombsNearby;
    public bool isMine;
    public bool exploded;
    public bool isFlagged;
    public bool isOpened;
}
