using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GridView : MonoBehaviour
{
    [SerializeField] private int rows =10;
    [SerializeField] private int columns=10;
    [SerializeField] private float cellSize=1;
    [SerializeField] private GameObject _cellPrefab;
    private Plane _plane;
    private float _offsetRows;
    private float _offsetCol;

    [SerializeField] Material _highlightMaterial;
    private Cell _currentCell;
    [SerializeField] private Material _defaultMaterial;
    private Cell _startCell;
    private Cell _destinationCell;
    [SerializeField] private Material _startMaterial;

    private enum State
    {
        Editing,
        Running
    }
    
    private State _state = State.Editing;
    private Camera _camera;
    private List<Cell> _listOfCellsToEvaluate;
    private List<Cell> _listOfEvaluatedCells;
    private Cell[,] _cellGrid;
    [SerializeField] private Material _doneMaterial;
    private WaitForSeconds _waitCoroutine = new(.5f);
    [SerializeField] private float _delay = .5f;
    private bool _isProcessSuccess;
    private Cell _lastCellOfPath;
    private List<Cell> _path;
    [SerializeField] private Material _pathMaterial;
    [SerializeField] private Material _obstacleMaterial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _camera = Camera.main;
    }

    void Start()
    {
        _waitCoroutine = new WaitForSeconds(_delay);
        //DrawGrid();
        _plane = new Plane(Vector3.up, Vector3.zero);
    }

    public void SetGrid(Cell[,] grid, float offsetRows, float offsetCols)
    {
        _offsetRows = offsetRows;
        _offsetCol = offsetCols;
        _cellGrid = grid;
        rows = _cellGrid.GetLength(0);
        columns = _cellGrid.GetLength(1);
    }

    private void DrawGrid()
    {
        _offsetRows = -(rows - 1)*cellSize / 2f;
        _offsetCol = -(columns - 1)*cellSize / 2f;
        _cellGrid = new Cell[rows, columns];
        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < columns; j++)
            {
                var go = Instantiate(_cellPrefab, transform);
                go.transform.localPosition = new Vector3(_offsetRows + i * cellSize, -.5F, _offsetCol + j * cellSize);
                go.name = i + "_" + j;
                _cellGrid[i, j] = new Cell(i, j, go.GetComponent<MeshRenderer>());
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        switch (_state)
        {
            case State.Editing:
                SettingUpPath();
                break;
            case State.Running:
                if (Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    _startCell = _destinationCell = null;
                    _state = State.Editing;
                }

                if (Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    //EvaluateNextCell();
                }
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        
    }
    
    private void SettingUpPath()
    {
        var mousePosition = Mouse.current.position.ReadValue();
        var ray = _camera.ScreenPointToRay(mousePosition);

        if (_plane.Raycast(ray, out var distance))
        {
            var point = ray.GetPoint(distance);
            int x = Mathf.FloorToInt(point.x-_offsetRows);
            int z = Mathf.FloorToInt(point.z-_offsetCol);
            if (x >= 0 && x < rows && z >= 0 && z < columns)
            {
                var cell = _cellGrid[x, z];
                if (Keyboard.current.leftShiftKey.IsPressed())
                {
                    cell.IsObstacle = true;
                    cell.Component.material = _obstacleMaterial;
                }
                if (cell is { IsObstacle: false })
                {
                    if (_currentCell != null) _currentCell.Component.material = _defaultMaterial;
                    _currentCell = cell;
                    _currentCell.Component.material = _highlightMaterial;
                }
            }
            else
            {
                if(_currentCell!=null) _currentCell.Component.material = _defaultMaterial;
                _currentCell = null;
            }
            
            
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (_startCell == null)
            {
                if(_currentCell!=null) _startCell = _currentCell;
            }
            else
            {
                if (_currentCell != null && !_currentCell.Equals(_startCell))
                {
                    _destinationCell = _currentCell;
                }
            }
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            _destinationCell = _currentCell = null;
        }

        if (_startCell != null)
        {
            _startCell.Component.material = _startMaterial;
        }
        
        if (_destinationCell != null)
        {
            _destinationCell.Component.material = _startMaterial;
        }

        if (_destinationCell != null && _startCell != null)
        {
            SwitchToRunningState();
          
            
        }
    }

    private void SwitchToRunningState()
    {
        _state = State.Running;
        Debug.Log("Looking for path from "+_startCell.Print()+" - "+_destinationCell.Print());
        _listOfCellsToEvaluate = new List<Cell>();
        _listOfEvaluatedCells = new List<Cell>();
        _path = new List<Cell>();
        _listOfCellsToEvaluate.Add(_startCell);

        StartCoroutine(EvaluateNextCellCoroutine());
        
    }

    private IEnumerator EvaluateNextCellCoroutine()
    {
        Debug.Log("EvaluateNextCellCoroutine");
        while (_listOfCellsToEvaluate.Count > 0 && _isProcessSuccess == false)
        {
            EvaluateNextCell();
            yield return _waitCoroutine;
        }

        if (_isProcessSuccess)
        {
            _path = new List<Cell>();
            var cell = _lastCellOfPath;
            while (cell.Parent != null)
            {
               _path.Insert(0,cell);
               cell = cell.Parent;
            }
            
            _path.Insert(0,cell);
            foreach (var VARIABLE in _path)
            {
                Debug.Log(VARIABLE.Print());
            }
            Refresh();
            

        }
        
    }

    private void EvaluateNextCell()
    {
        if (_listOfCellsToEvaluate.Count == 0 )
        {
            Debug.Log("No cells found - END");
            return;
        }
        var cell = _listOfCellsToEvaluate[0];
        //Debug.Log("Evaluate -> "+cell.rowIndex + ":" + cell.colIndex);

        if (cell.Equals(_destinationCell))
        {
            Debug.Log("Destination cell found");
            _isProcessSuccess = true;
            _lastCellOfPath = cell;
            return;
        }
        var directNeighboursCoords = cell.GetNeighbours(rows,columns);
        AddNeighboursToList(cell, directNeighboursCoords);
        _listOfCellsToEvaluate.RemoveAt(0);
        _listOfEvaluatedCells.Add(cell);
        Refresh();
    }

    private void Refresh()
    {
        ClearGrid();
        DrawCells(_listOfCellsToEvaluate, _highlightMaterial);
        DrawCells(_listOfEvaluatedCells, _doneMaterial);
        DrawCells(_path, _pathMaterial);
        
        if (_startCell != null)
        {
            _startCell.Component.material = _startMaterial;
        }
        
        if (_destinationCell != null)
        {
            _destinationCell.Component.material = _startMaterial;
        }
    }

    private void DrawCells(List<Cell> listOfCells, Material doneMaterial)
    {
        for (var i = 0; i < listOfCells.Count; i++)
        {
            listOfCells[i].Component.material = doneMaterial;
        }
    }

    private void ClearGrid()
    {
        for (var i = 0; i < _cellGrid.GetLength(0); i++)
        {
            for (var j = 0; j < _cellGrid.GetLength(1); j++)
            {
                _cellGrid[i, j].Component.material = _cellGrid[i, j].IsObstacle? _obstacleMaterial:_defaultMaterial;
            }
        }
    }

    private void AddNeighboursToList(Cell parent, CellCoords[] directNeighboursCoordsArray)
    {
        for (var i = 0; i < directNeighboursCoordsArray.Length; i++)
        {
            var cell = _cellGrid[directNeighboursCoordsArray[i].rowIndex, directNeighboursCoordsArray[i].colIndex];
            if (_listOfEvaluatedCells.Contains(cell)) continue;
            if (_listOfCellsToEvaluate.Contains(cell)) continue;
            if(cell.IsObstacle) continue;
            cell.Parent = parent;
            _listOfCellsToEvaluate.Add(cell);
        }
    }
    /*
    private void OnDrawGizmos()
    {
        float offsetRows = -(rows - 1)*cellSize / 2f;
        float offsetCol = -(columns - 1)*cellSize / 2f;
        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < columns; j++)
            {
                Gizmos.color = Color.white;
                Gizmos.DrawCube(new Vector3(offsetRows+ i * cellSize, 0, offsetCol+j * cellSize), Vector3.one*cellSize);
            }
        }
    }*/
}


public class Cell : IEquatable<Cell>
{
    public MeshRenderer Component { get; }
    private readonly int _rowIndex;
    private readonly int _colIndex;
    public bool IsObstacle;
    public Cell Parent;

    public Cell(int rowIndex, int colIndex, MeshRenderer component)
    {
        Component = component;
        this._rowIndex = rowIndex;
        this._colIndex = colIndex;
    }

    public bool Equals(Cell other)
    {
        if(other == null) return false;
        return _rowIndex == other._rowIndex && _colIndex == other._colIndex;
    }

    public override bool Equals(object obj)
    {
        return obj is Cell other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_rowIndex, _colIndex);
    }

    public CellCoords[] GetNeighbours(int rows, int  cols)
    {
        var result = new List<CellCoords>();
        if (_colIndex - 1 >= 0) result.Add(new CellCoords(_rowIndex, _colIndex-1));
        if (_rowIndex - 1 >= 0) result.Add(new CellCoords(_rowIndex - 1, _colIndex));
        if (_colIndex + 1 < cols) result.Add(new CellCoords(_rowIndex, _colIndex + 1));
        if (_rowIndex + 1 < rows) result.Add(new CellCoords(_rowIndex + 1, _colIndex));
        
        
        return result.ToArray();
    }

    public string Print()
    {
        return _rowIndex + ":" + _colIndex;
    }
}

public struct CellCoords
{
    public int rowIndex;
    public int colIndex;

    public CellCoords(int rowIndex, int colIndex)
    {
        this.rowIndex = rowIndex;
        this.colIndex = colIndex;
    }
}