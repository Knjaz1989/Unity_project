using System;
using System.Collections.Generic;
using UnityEngine;

public class CellManager : MonoBehaviour
{
    public event Action<Cell> OnCellClicked;

    private List<Cell> _cells;

    private void Start()
    {
        _cells = new List<Cell>(FindObjectsOfType<Cell>());

        foreach (var cell in _cells)
        {
            cell.OnPointerClickEvent += HandleCellClicked;
            AssignNeighbours(cell);
        }

        var units = FindObjectsOfType<Unit>();
        foreach (var unit in units)
        {
            if (Physics.Raycast(unit.transform.position, Vector3.down, out var hit))
            {
                var cell = hit.collider.GetComponent<Cell>();
                if (cell != null)
                {
                    cell.Unit = unit;
                    unit.Cell = cell;
                }
            }
        }
    }

    private void HandleCellClicked(Cell cell)
    {
        OnCellClicked?.Invoke(cell);
    }

    private void AssignNeighbours(Cell cell)
    {
        var directions = new Dictionary<NeighbourType, Vector3>
        {
            { NeighbourType.Left, Vector3.left },
            { NeighbourType.Right, Vector3.right },
            { NeighbourType.Top, Vector3.forward },
            { NeighbourType.Bottom, Vector3.back },
            { NeighbourType.TopLeft, Vector3.forward + Vector3.left },
            { NeighbourType.TopRight, Vector3.forward + Vector3.right },
            { NeighbourType.BottomLeft, Vector3.back + Vector3.left },
            { NeighbourType.BottomRight, Vector3.back + Vector3.right },
        };

        var cellSize = 1f; // подставь реальный размер клетки

        foreach (var (type, dir) in directions)
        {
            var neighbourPos = cell.transform.position + dir * cellSize;
            var neighbour = _cells.Find(c => Vector3.Distance(c.transform.position, neighbourPos) < 0.1f);
            if (neighbour != null)
            {
                cell.SetNeighbour(type, neighbour);
            }
        }
    }
}