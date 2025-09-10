using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using Gameplay.Manager;
namespace Gameplay
{
	public class Board : MonoBehaviour
	{
		public const int Size = 8;
		[SerializeField] private Cell _cellPrefab;
		[SerializeField] private Transform _cellTransform;
		[SerializeField] private AudioSource _audioSource;
		[SerializeField] private AudioClip _clearLineSound;
		private readonly Cell[,] _cells = new Cell[Size, Size];
		private readonly int[,] data = new int[Size, Size];
		private readonly List<Vector2Int> hoverPoints = new();
		private readonly List<int> _hightlightPolyominoColumns = new();
		private readonly List<int> _hightlightPolyominoRows = new();
		private readonly List<int> _fullLineColumns = new();
		private readonly List<int> _fullLineRows = new();

		private Vector2Int _previousHoverPoint;
		private readonly List<Vector2Int> _previousHoverPoints = new();

		private void Start()
		{
			for (var r = 0; r < Size; ++r)
			{
				for (var c = 0; c < Size; ++c)
				{
					_cells[r, c] = Instantiate(_cellPrefab, _cellTransform);
					_cells[r, c].transform.position = new(c + .5f, r + .5f, 0.0f);
					_cells[r, c].Hide();
				}
			}
		}

		public void Hover(Vector2Int point, int polyominoIndex)
		{
			var polyomino = Polyominos.Get(polyominoIndex);
			var polyominoRows = polyomino.GetLength(0);
			var polyominoCols = polyomino.GetLength(1);
			UnHover();
			Unhightlight();
			_hightlightPolyominoColumns.Clear();
			_hightlightPolyominoRows.Clear();
			HoverPoints(point, polyominoRows, polyominoCols, polyomino);
			if (hoverPoints.Count > 0)
			{
				_previousHoverPoint = point;
				_previousHoverPoints.Clear();
				_previousHoverPoints.AddRange(hoverPoints);
				Hover();
				Hightlight(point, polyominoCols, polyominoRows);
			}
			else if (_previousHoverPoints.Count > 0 && Mathf.Abs(point.x - _previousHoverPoint.x) < 2 && Mathf.Abs(point.y - _previousHoverPoint.y) < 2)
			{
				point = _previousHoverPoint;
				hoverPoints.Clear();
				hoverPoints.AddRange(_previousHoverPoints);
				Hover();
				Hightlight(point, polyominoCols, polyominoRows);
			}
			else
			{
				_previousHoverPoints.Clear();
			}
		}

		private void HoverPoints(Vector2Int point, int polyominoRows, int polyominoCols, int[,] polyomino)
		{
			for (var r = 0; r < polyominoRows; ++r)
			{
				for (var c = 0; c < polyominoCols; ++c)
				{
					if (polyomino[r, c] > 0)
					{
						var hoverPoint = point + new Vector2Int(c, r);
						if (IsValidPoint(hoverPoint) == false)
						{
							hoverPoints.Clear();
							return;
						}
						hoverPoints.Add(hoverPoint);
					}
				}
			}
		}
		private bool IsValidPoint(Vector2Int point)
		{
			if (point.x < 0 || Size <= point.x) return false;
			if (point.y < 0 || Size <= point.y) return false;
			if (data[point.y, point.x] > 0) return false;
			return true;
		}
		private void Hover()
		{
			foreach (var hoverPoint in hoverPoints)
			{
				data[hoverPoint.y, hoverPoint.x] = 1;
				_cells[hoverPoint.y, hoverPoint.x].Hover();
			}
		}
		private void UnHover()
		{
			foreach (var hoverPoint in hoverPoints)
			{
				data[hoverPoint.y, hoverPoint.x] = 0;
				_cells[hoverPoint.y, hoverPoint.x].Hide();
			}
			hoverPoints.Clear();
		}

		public bool Place(Vector2Int point, int polyominoIndex)
		{
			var polyomino = Polyominos.Get(polyominoIndex);
			var polyominoRows = polyomino.GetLength(0);
			var polyominoCols = polyomino.GetLength(1);
			UnHover();
			HoverPoints(point, polyominoRows, polyominoCols, polyomino);
			if (hoverPoints.Count > 0)
			{
				Place(point, polyominoCols, polyominoRows);
				_previousHoverPoints.Clear();
				return true;
			}
			else if (_previousHoverPoints.Count > 0
		  && Mathf.Abs(point.x - _previousHoverPoint.x) < 2
		  && Mathf.Abs(point.y - _previousHoverPoint.y) < 2)
			{
				point = _previousHoverPoint;
				hoverPoints.Clear();
				hoverPoints.AddRange(_previousHoverPoints);
				Place(point, polyominoCols, polyominoRows);
				_previousHoverPoints.Clear();
				return true;
			}
			_previousHoverPoints.Clear();
			return false;
		}
		private void Place(Vector2Int point, int polyominoCols, int polyominoRows)
		{
			int placedCells = hoverPoints.Count;
			foreach (var hoverPoint in hoverPoints)
			{
				data[hoverPoint.y, hoverPoint.x] = 2;
				_cells[hoverPoint.y, hoverPoint.x].Normal();
			}
			GameManager.Instance.AddScore(placedCells);
			ClearFullLines(point, polyominoCols, polyominoRows);
			hoverPoints.Clear();
		}
		private void ClearFullLines(Vector2Int point, int polyominoCols, int polyominoRows)
		{
			FullLineColumns(point.x, point.x + polyominoCols);
			FullLineRows(point.y, point.y + polyominoRows);
			int clearedLines = _fullLineColumns.Count + _fullLineRows.Count;
			if (clearedLines > 0)
				GameManager.Instance.AddScore(clearedLines * 10 * clearedLines);
			ClearFullLineColums();
			ClearFullLineRows();

		}

		private void FullLineColumns(int fromColumn, int toColumnExclusive)
		{
			_fullLineColumns.Clear();
			for (var c = fromColumn; c < toColumnExclusive; ++c)
			{
				var isFullline = true;
				for (var r = 0; r < Size; ++r)
				{
					if (data[r, c] != 2)
					{
						isFullline = false;
						break;
					}
				}
				if (isFullline == true)
				{
					_fullLineColumns.Add(c);
				}
			}
		}
		private void FullLineRows(int fromRow, int toRowExclusive)
		{
			_fullLineRows.Clear();
			for (var r = fromRow; r < toRowExclusive; ++r)
			{
				var isFullline = true;
				for (var c = 0; c < Size; ++c)
				{
					if (data[r, c] != 2)
					{
						isFullline = false;
						break;
					}
				}
				if (isFullline == true)
				{
					_fullLineRows.Add(r);
				}

			}
		}
		private void ClearFullLineColums()
		{
			if (_fullLineColumns.Count > 0)
			{
				StartCoroutine(Shaker.Instance.Shake(0.2f, 0.05f));
				_audioSource.PlayOneShot(_clearLineSound);
			}
			foreach (var c in _fullLineColumns)
			{
				for (var r = 0; r < Size; ++r)
				{
					data[r, c] = 0;
					_cells[r, c].Hide();
				}
			}
		}
		private void ClearFullLineRows()
		{
			if (_fullLineRows.Count > 0)
			{
				StartCoroutine(Shaker.Instance.Shake(0.2f, 0.05f));
				_audioSource.PlayOneShot(_clearLineSound);
			}
			foreach (var r in _fullLineRows)
			{
				for (var c = 0; c < Size; ++c)
				{
					data[r, c] = 0;
					_cells[r, c].Hide();
				}
			}
		}
		private void Hightlight(Vector2Int point, int polyominoCols, int polyominoRows)
		{
			PredictFullLineColumns(point.x, point.x + polyominoCols);
			PredictFullLineRows(point.y, point.y + polyominoRows);
			HightlightFullLineColums();
			HightlightFullLineRows();
			foreach (var fullLineColumn in _fullLineColumns)
			{
				_hightlightPolyominoColumns.Add(fullLineColumn - point.x);
			}
			foreach (var fullLineRow in _fullLineRows)
			{
				_hightlightPolyominoRows.Add(fullLineRow - point.y);
			}
		}
		private void Unhightlight()
		{
			UnhightlightFullLineColums();
			UnhightlightFullLineRows();
		}
		private void PredictFullLineColumns(int fromColumn, int toColumnExclusive)
		{
			_fullLineColumns.Clear();
			for (var c = fromColumn; c < toColumnExclusive; ++c)
			{
				var isFullline = true;
				for (var r = 0; r < Size; ++r)
				{
					if (data[r, c] != 1 && data[r, c] != 2)
					{
						isFullline = false;
						break;
					}
				}
				if (isFullline == true)
				{
					_fullLineColumns.Add(c);
				}
			}
		}
		private void PredictFullLineRows(int fromRow, int toRowExclusive)
		{
			_fullLineRows.Clear();
			for (var r = fromRow; r < toRowExclusive; ++r)
			{
				var isFullline = true;
				for (var c = 0; c < Size; ++c)
				{
					if (data[r, c] != 1 && data[r, c] != 2)
					{
						isFullline = false;
						break;
					}
				}
				if (isFullline == true)
				{
					_fullLineRows.Add(r);
				}

			}
		}
		private void HightlightFullLineColums()
		{
			foreach (var c in _fullLineColumns)
			{
				for (var r = 0; r < Size; ++r)
				{
					if (data[r, c] == 2)
					{
						_cells[r, c].Hightlight();
					}
				}
			}
		}
		private void HightlightFullLineRows()
		{
			foreach (var r in _fullLineRows)
			{
				for (var c = 0; c < Size; ++c)
				{
					if (data[r, c] == 2)
					{
						_cells[r, c].Hightlight();
					}
				}
			}
		}
		private void UnhightlightFullLineColums()
		{
			foreach (var c in _fullLineColumns)
			{
				for (var r = 0; r < Size; ++r)
				{
					if (data[r, c] == 2)
					{
						_cells[r, c].Normal();
					}
				}
			}
		}

		private void UnhightlightFullLineRows()
		{
			foreach (var r in _fullLineRows)
			{
				for (var c = 0; c < Size; ++c)
				{
					if (data[r, c] == 2)
					{
						_cells[r, c].Normal();
					}
				}
			}
		}

		public bool CheckPlace(int polyominoIndex)
		{
			var polyomino = Polyominos.Get(polyominoIndex);
			var polyominoRows = polyomino.GetLength(0);
			var polyominoCols = polyomino.GetLength(1);
			for (var r = 0; r <= Size - polyominoRows; ++r)
			{
				for (var c = 0; c <= Size - polyominoCols; ++c)
				{
					if (CheckPlace(c, r, polyominoCols, polyominoRows, polyomino) == true)
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool CheckPlace(int col, int row, int polyominoCols, int polyominoRows, int[,] polyomino)
		{
			for (var r = 0; r < polyominoRows; ++r)
			{
				for (var c = 0; c < polyominoCols; ++c)
				{
					if (polyomino[r, c] > 0 && data[row + r, col + c] == 2)
					{
						return false;
					}
				}
			}
			return true;
		}

		public void ResetBoard()
		{
			for (int r = 0; r < Size; ++r)
			{
				for (int c = 0; c < Size; ++c)
				{
					data[r, c] = 0;
					_cells[r, c].Hide();
				}
			}
		}

		public List<int> HightlightPolyominoCols => _hightlightPolyominoColumns;
		public List<int> HightlightPolyominoRows => _hightlightPolyominoRows;
	}
}