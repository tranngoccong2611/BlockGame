using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Manager
{

	public class GameManager : MonoBehaviour
	{
		public static GameManager Instance { get; private set; }
		[SerializeField] private Board _board;
		[SerializeField] private Blocks _blocks;
		[SerializeField] private int _updateLevelValue = 20;
		private int _score;
		private int _highscore;


		public delegate void ScoreChanged(int score);
		public delegate void HighScoreChanged(int score);
		public delegate void GameOverHandler();

		public event ScoreChanged OnScoreChanged;
		public event HighScoreChanged OnHighScoreChanged;
		public event GameOverHandler OnGameOver;
		private void Awake()
		{
			Instance = this;
			_highscore = PlayerPrefs.GetInt("HighScore", 0);
			OnHighScoreChanged?.Invoke(_highscore);
		}

		public void AddScore(int amount)
		{
			_score += amount;
			OnScoreChanged?.Invoke(_score);
			if (_score >= _updateLevelValue)
			{
				ThemManager.Instance.ChangeTheme();
			}
			if (_score > _highscore)
			{
				_highscore = _score;
				PlayerPrefs.SetInt("HighScore", _highscore);
				PlayerPrefs.Save();
				OnHighScoreChanged?.Invoke(_highscore);
			}
		}
		public void Restart()
		{
			_score = 0;
			OnScoreChanged?.Invoke(_score);
			ThemManager.Instance.ResetTheme();
			_board.ResetBoard();
			_blocks.ResetBlocks();
			Debug.Log("Restart Game");
		}
		public void GameOver()
		{
			OnGameOver?.Invoke();
		}
		public int Score => _score;
		public int Highscore => _highscore;
	}
}