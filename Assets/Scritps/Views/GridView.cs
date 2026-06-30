using System;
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
    private Dictionary<Cell,MeshRenderer> _dictionary = new();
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _camera = Camera.main;
    }

    void Start()
    {
        
        DrawGrid();
        _plane = new Plane(Vector3.up, Vector3.zero);
    }

    private void DrawGrid()
    {
        _offsetRows = -(rows - 1)*cellSize / 2f;
        _offsetCol = -(columns - 1)*cellSize / 2f;
        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < columns; j++)
            {
                var go = Instantiate(_cellPrefab, transform);
                go.transform.localPosition = new Vector3(_offsetRows + i * cellSize, 0, _offsetCol + j * cellSize);
                go.name = i + "_" + j;
                _dictionary.Add(new Cell(i,j) , go.GetComponent<MeshRenderer>());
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
            var cell = new Cell(x,z);
            if (!cell.Equals(_currentCell)|| _currentCell == null)
            {
                if(_dictionary.TryGetValue(cell, out var value))
                {
                    value.material = _highlightMaterial;
                    if (_currentCell != null && _dictionary.TryGetValue(_currentCell, out var oldValue))
                    {
                        oldValue.material = _defaultMaterial;
                    }
                    _currentCell = cell;
                }
                else
                {
                    if (_currentCell != null && _dictionary.TryGetValue(_currentCell, out var oldValue))
                    {
                        oldValue.material = _defaultMaterial;
                    }
                    _currentCell = null;
                }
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
            if(_dictionary.TryGetValue(_startCell, out var value))
            {
                value.material = _startMaterial;
            }
        }
        
        if (_destinationCell != null)
        {
            if(_dictionary.TryGetValue(_destinationCell, out var value))
            {
                value.material = _startMaterial;
            }
        }

        if (_destinationCell != null && _startCell != null) _state = State.Running;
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
    public int rowIndex;
    public int colIndex;

    public Cell(int rowIndex, int colIndex)
    {
        this.rowIndex = rowIndex;
        this.colIndex = colIndex;
    }

    public bool Equals(Cell other)
    {
        if(other == null) return false;
        return rowIndex == other.rowIndex && colIndex == other.colIndex;
    }

    public override bool Equals(object obj)
    {
        return obj is Cell other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(rowIndex, colIndex);
    }
}