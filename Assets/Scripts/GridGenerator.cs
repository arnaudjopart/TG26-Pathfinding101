using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class GridGenerator : MonoBehaviour
{
    [SerializeField] GameObject _obstacleGameObject;
    [SerializeField] Texture2D _obstacleTexture;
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
        _cellGrid = new Cell[_obstacleTexture.width,  _obstacleTexture.height];
        for (var i = 0; i < _obstacleTexture.width; i++)
        {
            for (var j = 0; j < _obstacleTexture.height; j++)
            {
                _cellGrid[i, j] = new Cell(i, j);
                if (_obstacleTexture.GetPixel(i, j).r != 0)
                {
                    _cellGrid[i, j].IsObstacle = true;
                    var obstacle = Instantiate(_obstacleGameObject, transform);
                    obstacle.transform.localPosition = new Vector3(i,0,j);

                }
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