using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class GridGenerator : MonoBehaviour
{
    [SerializeField] GameObject _cellPrefab;
    [SerializeField] private int _cellSize=1;
    public float _offsetRows;
    public float _offsetCol;
    private Cell[,] _cellGrid;
    [SerializeField] private int _rows;
    [SerializeField] private int _columns;

    public void GenerateGrid(int rows, int columns)
    {
        //_rows = rows;
        //_columns = columns;
        Debug.Log("Generate Grid");
        DrawGrid();
    }

    public void ClearGrid()
    {
        for (var i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    private void DrawGrid()
    {
        
        _cellSize = 1;
        _offsetRows = -(_rows - 1)*_cellSize / 2f;
        _offsetCol = -(_columns - 1)*_cellSize / 2f;
        _cellGrid = new Cell[_rows, _columns];
        for (var i = 0; i < _rows; i++)
        {
            for (var j = 0; j < _columns; j++)
            {
                var go = Instantiate(_cellPrefab, transform);
                go.transform.localPosition = new Vector3(_offsetRows + i * _cellSize, -.5F, _offsetCol + j * _cellSize);
                go.name = i + "_" + j;
                _cellGrid[i, j] = new Cell(i, j, go.GetComponent<MeshRenderer>());
            }
        }
        
    }
    
    public Cell[,] GetGrid() =>  _cellGrid;

    public void SetObstacle(Object activeObject)
    {
        int row = Convert.ToInt32(activeObject.name.Split("_")[0]);
        int column = Convert.ToInt32(activeObject.name.Split("_")[1]);
        _cellGrid[row,column].Component.material.color = Color.red;
    }
}