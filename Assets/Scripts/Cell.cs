using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField]
    private MeshRenderer _focus;
    [SerializeField]
    private MeshRenderer _select;

    public Unit Unit { get; set; }

    private readonly Dictionary<NeighbourType, Cell> _neighbours = new();

    public event Action<Cell> OnPointerClickEvent;

    public void OnPointerClick(PointerEventData eventData)
    {
        OnPointerClickEvent?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
       _focus.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _focus.enabled = false;
    }

    public void SetSelect(Material material)
    {
        _select.enabled = true;
        _select.material = material;
    }

    public void ResetSelect()
    {
        _select.enabled = false;
    }

    public void SetNeighbour(NeighbourType type, Cell cell)
    {
        _neighbours[type] = cell;
    }

    public Cell GetNeighbour(NeighbourType type)
    {
        return _neighbours.TryGetValue(type, out var cell) ? cell : null;
    }
}
