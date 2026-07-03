using System;
using System.Collections.Generic;
using UnityEngine;

public class Cell : IEquatable<Cell>
{
    public MeshRenderer Component { get; }
    private readonly int _rowIndex;
    private readonly int _colIndex;
    private readonly bool _isObstacle;
    public bool IsObstacle;
    public Cell Parent;

    public Cell(int rowIndex, int colIndex, MeshRenderer component)
    {
        Component = component;
        this._rowIndex = rowIndex;
        this._colIndex = colIndex;
    }
    
    public Cell(int rowIndex, int colIndex)
    {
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