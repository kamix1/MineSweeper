using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    public event EventHandler OnVictory;
    public event EventHandler OnExplode;
    public event EventHandler OnFlagged;
    public event EventHandler OnUnflagged;
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private MineField mineField;
    [SerializeField] private int mineCount;
    private bool gameover;
    private Cell[,] cellsArray;
    Vector3Int clickedCellPosition;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
       
    }
    private void Start()
    {
        if (OptionsMenuUI.Instance.width != 0)
        {
            width = OptionsMenuUI.Instance.width;
            height = OptionsMenuUI.Instance.height;
            mineCount = OptionsMenuUI.Instance.bombs;
        }
        else
        {
            width = 25;
            height = 25;
            mineCount = 70;
        }
        NewGame();
    }

    private void OnValidate()
    {
        mineCount = Mathf.Clamp(mineCount, 1, width * height);
    }
    public void NewGame()
    {
        gameover = false;
        cellsArray = new Cell[width, height];
        Camera.main.transform.position = new Vector3(width / 2, height / 2, -10f);
        GenerateCells();
        GenerateMines();
        GenerateNumbers();
        mineField.UpdateVisual(cellsArray);
        InformationUI.Instance.Reset();
        CameraManager.Instance.LocateCenter();
    }

    private void GenerateCells()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = new();
                cell.cellPosition = new Vector3Int(x, y, 0);
                cell.type = Cell.Type.empty;
                cellsArray[x, y] = cell;
            }
        }
    }

    public bool IsGameover()
    {
        return gameover;
    }
    private void GenerateMines()
    {
        for (int i = 0; i < mineCount; i++)
        {
            int x = UnityEngine.Random.Range(0, width);
            int y = UnityEngine.Random.Range(0, height);

            while (cellsArray[x, y].isMine)
            {
                x = UnityEngine.Random.Range(0, width);
                y = UnityEngine.Random.Range(0, height);
            }
            cellsArray[x, y].type = Cell.Type.bomb;
            cellsArray[x, y].isMine = true;
        }
    }

    private void GenerateNumbers()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = cellsArray[x, y];

                if (cell.isMine)
                {
                    continue;
                }

                cell.numberOfBombsNearby = CountNumberOfBombsNearby(x, y);

                if (cell.numberOfBombsNearby > 0)
                {
                    cell.type = Cell.Type.number;
                }
                cellsArray[x, y] = cell;
            }
        }
    }

    private int CountNumberOfBombsNearby(int cellX, int cellY)
    {
        int count = 0;

        for (int adjacentX = -1; adjacentX <= 1; adjacentX++)
        {
            for (int adjacentY = -1; adjacentY <= 1; adjacentY++)
            {
                if (adjacentX == 0 && adjacentY == 0)
                {
                    continue;
                }

                int x = cellX + adjacentX;
                int y = cellY + adjacentY;

                if (GetCell(x, y).isMine)
                {
                    count++;
                }
            }
        }
        return count;
    }

    private void Update()
    {
        if (!gameover)
        {
            if (Input.GetMouseButtonDown(1))
            {
                Vector3 clickWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                clickedCellPosition = mineField.Tilemap.WorldToCell(clickWorldPosition);
            }
            if (Input.GetMouseButtonUp(1) && clickedCellPosition == mineField.Tilemap.WorldToCell(Camera.main.ScreenToWorldPoint(Input.mousePosition))) //checking whether this is the cell on which the button was omitted 
            {
                if (EventSystem.current.IsPointerOverGameObject()) { return; } //check if player click on UI
                Flag();
            }
            else if (Input.GetMouseButtonUp(0)) 
            {
                if(EventSystem.current.IsPointerOverGameObject()){  return; } //check if player click on UI
                Reveal();
            }
        }        
    }

    private void Reveal()
    {
        Vector3 clickWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int clickCellPosition = mineField.Tilemap.WorldToCell(clickWorldPosition);
        Cell cell = GetCell(clickCellPosition.x, clickCellPosition.y);

        if (cell.type == Cell.Type.invalid || cell.isFlagged)
        {
            return;
        }
        switch (cell.type)
        {
            case Cell.Type.empty:
                RevealExpansion(cell);
                CheckWinCondition();
                break;
            case Cell.Type.bomb:
                Explode(cell);
                break;
            case Cell.Type.number:
                if (!cell.isOpened)
                {
                    cell.isOpened = true;
                    cellsArray[clickCellPosition.x, clickCellPosition.y] = cell;
                    CheckWinCondition();
                }
                else
                {
                    OpenAround(cell);
                }
                break;
        }
        mineField.UpdateVisual(cellsArray);

    }

    private void OpenAround(Cell cell)
    {
        int tilesFlaggedCount = 0;
        for (int adjacentX = -1; adjacentX <= 1; adjacentX++)
        {
            for (int adjacentY = -1; adjacentY <= 1; adjacentY++)
            {
                if (adjacentX == 0 && adjacentY == 0)
                {
                    continue;
                }
                if (GetCell(cell.cellPosition.x + adjacentX, cell.cellPosition.y + adjacentY).isFlagged)
                {
                    tilesFlaggedCount++;
                }
            }
        }
        if (tilesFlaggedCount == cell.numberOfBombsNearby)
        {
            for (int adjacentX = -1; adjacentX <= 1; adjacentX++) //cycle through nearby cells
            {
                for (int adjacentY = -1; adjacentY <= 1; adjacentY++)
                {
                    Cell nearbyCell = GetCell(cell.cellPosition.x + adjacentX, cell.cellPosition.y + adjacentY);
                    if (adjacentX == 0 && adjacentY == 0) //cell that was clicked
                    {
                        continue;
                    }
                    if (!nearbyCell.isOpened && !nearbyCell.isFlagged && nearbyCell.type != Cell.Type.invalid)
                    {

                        if (nearbyCell.type == Cell.Type.bomb)
                        {
                            Explode(nearbyCell);
                        }
                        if (nearbyCell.type == Cell.Type.empty)
                        {
                            RevealExpansion(nearbyCell);
                        }
                        nearbyCell.isOpened = true;
                        cellsArray[cell.cellPosition.x + adjacentX, cell.cellPosition.y + adjacentY] = nearbyCell;
                    }
                }
            }
        }
    }
    private void CheckWinCondition()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = cellsArray[x, y];
                if (cell.type != Cell.Type.bomb && !cell.isOpened)
                {
                    return;
                }
            }
        }
        gameover = true;
        OnVictory?.Invoke(this, EventArgs.Empty);
    } 
    private void Explode(Cell cell)
    {
        cell.isOpened = true;
        cell.exploded = true;
        gameover = true;
        OnExplode?.Invoke(this, EventArgs.Empty);
        cellsArray[cell.cellPosition.x,cell.cellPosition.y] = cell;

        for(int x = 0; x < width; x++)
        {
            for(int y = 0; y < height; y++)
            {
                cell = cellsArray[x, y];
                if(cell.type == Cell.Type.bomb)
                {
                    cell.isOpened = true;
                    cellsArray[x, y] = cell;
                }
            }
        }
    }
    private void RevealExpansion(Cell cell)
    {
        if (cell.isOpened || cell.isMine || !IsValid(cell.cellPosition.x, cell.cellPosition.y)) return;
        cell.isOpened = true;
        cellsArray[cell.cellPosition.x, cell.cellPosition.y] = cell;
        for (int adjacentX = -1; adjacentX <= 1; adjacentX++)
        {
            for (int adjacentY = -1; adjacentY <= 1; adjacentY++)
            {
                if (adjacentX == 0 && adjacentY == 0)
                {
                    continue;
                }
                if (IsValid(cell.cellPosition.x + adjacentX, cell.cellPosition.y + adjacentY) && cell.type == Cell.Type.empty)
                {
                    RevealExpansion(GetCell(cell.cellPosition.x + adjacentX, cell.cellPosition.y + adjacentY));
                }
                else if (cell.type == Cell.Type.number)
                {
                    cell.isOpened = true;
                    cellsArray[cell.cellPosition.x, cell.cellPosition.y] = cell;
                }
            }
        }
    }

    private void Flag()
    {
        Vector3 clickWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int clickCellPosition = mineField.Tilemap.WorldToCell(clickWorldPosition);
        Cell cell = GetCell(clickCellPosition.x, clickCellPosition.y);

        if(cell.type == Cell.Type.invalid || cell.isOpened)
        {
            return;
        }


        cell.isFlagged = !cell.isFlagged;

        if (cell.isFlagged)
        {
            OnFlagged?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            OnUnflagged?.Invoke(this, EventArgs.Empty);
        }
        cellsArray[clickCellPosition.x, clickCellPosition.y] = cell;
        mineField.UpdateVisual(cellsArray);
    }

    private Cell GetCell(int x, int y)
    {
        if (IsValid(x, y))
        {
            return cellsArray[x, y];
        }
        else
        {
            return new Cell();
        }
    }

    private bool IsValid(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public int GetMinesCount()
    {
        return mineCount;
    }
}
