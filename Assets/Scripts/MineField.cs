using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MineField : MonoBehaviour
{
    public Tilemap Tilemap { get; private set; }

    [SerializeField] private Tile tileEmpty;
    [SerializeField] private Tile tileBomb;
    [SerializeField] private Tile tileUnknown;
    [SerializeField] private Tile tileFlag;
    [SerializeField] private Tile tileExploded;
    [SerializeField] private Tile tileNum1;
    [SerializeField] private Tile tileNum2;
    [SerializeField] private Tile tileNum3;
    [SerializeField] private Tile tileNum4;
    [SerializeField] private Tile tileNum5;
    [SerializeField] private Tile tileNum6;
    [SerializeField] private Tile tileNum7;
    [SerializeField] private Tile tileNum8;


    private void Awake()
    {
        Tilemap = GetComponent<Tilemap>();
    }

    public void UpdateVisual(Cell[,] state)
    {
        int width = state.GetLength(0);
        int height = state.GetLength(1);

        for(int x = 0; x<width; x++)
        {
            for(int y = 0; y<height; y++)
            {
                Cell cell = state[x, y];
                Tilemap.SetTile(cell.cellPosition, GetTile(cell));
            }
        }
    }

    public Tile GetTile(Cell cell)
    {
        if (cell.isOpened)
        {
            return GetRevealedTile(cell);
        }
        else if (cell.isFlagged)
        {
            return tileFlag;
        }
        else
        {
            return tileUnknown;
        }
    }

    public Tile GetRevealedTile(Cell cell)
    {
        switch (cell.type)
        {
            case Cell.Type.empty: return tileEmpty;
            case Cell.Type.number: return GetNumberTile(cell);
            case Cell.Type.bomb: return cell.exploded ? tileExploded : tileBomb;
            case Cell.Type.invalid: return null;
            default: return null;
        }
    }
    public Tile GetNumberTile(Cell cell)
    {
        switch (cell.numberOfBombsNearby)
        {
            case 1: return tileNum1;
            case 2: return tileNum2;
            case 3: return tileNum3;
            case 4: return tileNum4;
            case 5: return tileNum5;
            case 6: return tileNum6;
            case 7: return tileNum7;
            case 8: return tileNum8;
            default: return null;
        }
    }
}
