using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;

namespace Gameplay
{
    public class Block : MonoBehaviour
    {
        public const int Size = 5;
        [SerializeField] private Cell cellPrefab;
        [SerializeField] private Blocks _blocks;
        [SerializeField] private Board _board;
        private readonly Cell[,] cells = new Cell[Size, Size];
        private readonly Vector3 inputOffset = new Vector3(0.0f, 1.0f, 0.0f);

        private int polyominoIndex;
        private Vector3 position;
        private Vector3 scale;
        private Vector2 inputPoint;
        private Vector3 previousMousePosition = Vector3.positiveInfinity;

        private Vector2Int previousDragPoint;
        private Vector2Int currentDragPoint;
        private Vector2 center;

        private Camera mainCamera;
        private SortingGroup sortingGroup;

        private void Awake()
        {
            mainCamera = Camera.main;
            sortingGroup = gameObject.GetComponent<SortingGroup>();
        }
        public void Initialize()
        {
            for (var r = 0; r < Size; ++r)
            {
                for (var c = 0; c < Size; ++c)
                {
                    cells[r, c] = Instantiate(cellPrefab, transform);
                }
            }

            position = transform.localPosition;
            scale = transform.localScale;
        }
        public void Show(int polyominoIndex) // tạo hình cho xuất hiện ở trên màn
        {
            this.polyominoIndex = polyominoIndex;
            Hide();

            var polyomino = Polyominos.Get(polyominoIndex);
            var polyominoRows = polyomino.GetLength(0);
            var polyominoColumns = polyomino.GetLength(1);
            center = new Vector2(polyominoColumns * .5f, polyominoRows * .5f);
            for (var r = 0; r < polyominoRows; ++r)
            {
                for (var c = 0; c < polyominoColumns; ++c)
                {
                    if (polyomino[r, c] > 0)
                    {
                        cells[r, c].transform.localPosition = new Vector3(c - center.x + .5f, r - center.y + .5f, 0.0f);
                        cells[r, c].Normal();
                    }
                }
            }
        }
        private void Hide() // ẩn hình
        {
            for (var r = 0; r < Size; ++r)
            {
                for (var c = 0; c < Size; ++c)
                {
                    cells[r, c].Hide();
                }
            }
        }

        private void OnMouseDown()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;
            inputPoint = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            transform.localPosition = position + inputOffset;
            transform.localScale = Vector3.one;

            _blocks.ResetBlocksSortingOrders();
            SetSortingOrder(1);

            currentDragPoint = Vector2Int.RoundToInt((Vector2)transform.position - center);
            _board.Hover(currentDragPoint, polyominoIndex);
            Hightlight(_board.HightlightPolyominoCols, _board.HightlightPolyominoRows);
            previousDragPoint = currentDragPoint;
            previousMousePosition = Input.mousePosition;

        }
        private void OnMouseDrag()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;
            var currentMousePosition = Input.mousePosition;
            if (currentMousePosition != previousMousePosition)
            {
                previousMousePosition = currentMousePosition;
                var inputDelta = (Vector2)mainCamera.ScreenToWorldPoint(Input.mousePosition) - inputPoint;
                transform.localPosition = position + inputOffset + (Vector3)inputDelta * 1.4f;
                currentDragPoint = Vector2Int.RoundToInt((Vector2)transform.position - center);
                if (currentDragPoint != previousDragPoint)
                {
                    previousDragPoint = currentDragPoint;
                    _board.Hover(currentDragPoint, polyominoIndex);
                    Hightlight(_board.HightlightPolyominoCols, _board.HightlightPolyominoRows);
                }
            }
        }
        private void OnMouseUp()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;
            previousMousePosition = Vector3.positiveInfinity;
            currentDragPoint = Vector2Int.RoundToInt((Vector2)transform.position - center);
            if (_board.Place(currentDragPoint, polyominoIndex) == true)
            {
                gameObject.SetActive(false);
                _blocks.Remove();
            }
            else
            {
                _blocks.CheckLose();

            }
            transform.localPosition = position;
            transform.localScale = scale;
        }
        private void Hightlight(List<int> cols, List<int> rows)
        {
            var polyomino = Polyominos.Get(polyominoIndex);
            var polyominoRows = polyomino.GetLength(0);
            var polyominoCols = polyomino.GetLength(1);

            Unhightlight(polyominoCols, polyominoRows, polyomino);
            HightlightCols(polyominoRows, polyomino, cols);
            HightlightRows(polyominoCols, polyomino, rows);
        }

        private void HightlightCols(int polyominoRows, int[,] polyomino, List<int> cols)
        {
            foreach (var c in cols)
            {
                for (var r = 0; r < polyominoRows; ++r)
                {
                    if (polyomino[r, c] > 0)
                    {
                        cells[r, c].Hightlight();
                    }
                }
            }
        }

        private void HightlightRows(int polyominoCols, int[,] polyomino, List<int> rows)
        {
            foreach (var r in rows)
            {
                for (var c = 0; c < polyominoCols; ++c)
                {
                    if (polyomino[r, c] > 0)
                    {
                        cells[r, c].Hightlight();
                    }
                }
            }
        }

        private void Unhightlight(int polyominoCols, int polyominoRows, int[,] polyomino)
        {
            for (var r = 0; r < polyominoRows; ++r)
            {
                for (var c = 0; c < polyominoCols; ++c)
                {
                    if (polyomino[r, c] > 0)
                    {
                        cells[r, c].Normal();
                    }
                }
            }
        }
        public void SetSortingOrder(int sortingOrder)
        {
            sortingGroup.sortingOrder = sortingOrder;
        }
    }
}