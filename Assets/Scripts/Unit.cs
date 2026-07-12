using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Unit : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public Cell Cell { get; set; }
    public event Action OnMoveEndCallback;
    [SerializeField] 
    private float _moveSpeed = 5f;

    public void OnPointerClick(PointerEventData eventData) => Cell.OnPointerClick(eventData);
    public void OnPointerEnter(PointerEventData eventData) => Cell.OnPointerEnter(eventData);
    public void OnPointerExit(PointerEventData eventData) => Cell.OnPointerExit(eventData);

    public void Move(Cell cell)
    {
        StartCoroutine(MoveRoutine(cell));
    }

    private IEnumerator MoveRoutine(Cell cell)
    {
        var startPos = transform.position;
        var targetPos = cell.transform.position;
        var distance = Vector3.Distance(startPos, targetPos);
        var duration = distance / _moveSpeed;
        var time = 0f;

        while (time < duration)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;
        Cell = cell;
        OnMoveEndCallback?.Invoke();
    }

    private void Start()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out var hit))
        {
            Cell = hit.collider.GetComponent<Cell>();
        }
    }
}