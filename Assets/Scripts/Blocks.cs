using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Gameplay.Manager;

namespace Gameplay
{
	public class Blocks : MonoBehaviour
	{
		[SerializeField] private Board _board;
		[SerializeField] private Block[] _blocks;
		private int[] _polyominoIndexes;
		private int blockCount = 0;

		private void Start()
		{
			var blockWidth = (float)Board.Size / _blocks.Length;
			var cellSize = (float)Board.Size / (Block.Size * _blocks.Length + _blocks.Length + 1);
			for (var i = 0; i < _blocks.Length; ++i)
			{
				_blocks[i].transform.localPosition = new Vector3(blockWidth * (i + .5f), -0.25f - cellSize * 4.0f, 0.0f);
				_blocks[i].transform.localScale = new(cellSize, cellSize, cellSize);
				_blocks[i].Initialize();
			}
			_polyominoIndexes = new int[_blocks.Length];
			Generate();
		}

		private void Generate()
		{

			for (var i = 0; i < _blocks.Length; ++i)
			{
				_polyominoIndexes[i] = Random.Range(0, Polyominos.Length);
				_blocks[i].gameObject.SetActive(true);
				_blocks[i].Show(_polyominoIndexes[i]);

				++blockCount;
			}
		}
		public void Remove()
		{
			--blockCount;
			if (blockCount <= 0)
			{
				blockCount = 0;
				Generate();
			}
			var lose = true;
			for (var i = 0; i < _blocks.Length; ++i)
			{
				if (_blocks[i].gameObject.activeSelf == true && _board.CheckPlace(_polyominoIndexes[i]) == true)
				{
					lose = false; break;
				}
			}
			if (lose)
			{
				Debug.Log("Lose");
				GameManager.Instance.GameOver();
			}
		}
		public void CheckLose()
		{
			var lose = true;
			for (var i = 0; i < _blocks.Length; ++i)
			{
				if (_blocks[i].gameObject.activeSelf == true && _board.CheckPlace(_polyominoIndexes[i]) == true)
				{
					lose = false;
					break;
				}
			}
			if (lose)
			{
				Debug.Log("Lose");
				GameManager.Instance.GameOver();
			}
		}
		public void ResetBlocksSortingOrders()
		{
			for (var i = 0; i < _blocks.Length; ++i)
			{
				_blocks[i].SetSortingOrder(0);
			}
		}
		public void ResetBlocks()
		{
			blockCount = 0;
			Generate();
		}

	}
}