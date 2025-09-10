using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Manager
{
	public class UIManager : MonoBehaviour
	{
		public static UIManager Instance { get; private set; }
		[SerializeField] private GameObject _mainMenuPanel;
		[SerializeField] private GameObject _settingPanel;
		[SerializeField] private GameObject _scorePanel;
		[SerializeField] private GameObject _losePanel;
		[SerializeField] private Button _playBtn;
		[SerializeField] private Button _settingBtn;
		[SerializeField] private Button _homeButton;
		[SerializeField] private Button _replayButton;
		[SerializeField] private Button _remuseButton;
		[SerializeField] private Button _loseButton;
		[SerializeField] private Toggle _soundToggle;
		[SerializeField] private TextMeshProUGUI _scoreTxt;
		[SerializeField] private TextMeshProUGUI _highScoreTxt;

		private void OnEnable()
		{
			GameManager.Instance.OnScoreChanged += UpdateScore;
			GameManager.Instance.OnHighScoreChanged += UpdateHighScore;
			GameManager.Instance.OnGameOver += ShowGameOver;
		}
		private void OnDisable()
		{
			GameManager.Instance.OnScoreChanged -= UpdateScore;
			GameManager.Instance.OnHighScoreChanged -= UpdateHighScore;
			GameManager.Instance.OnGameOver -= ShowGameOver;
		}

		private void Start()
		{
			AudioListener.volume = 1;
			UpdateHighScore(GameManager.Instance.Highscore);
			UpdateScore(GameManager.Instance.Score);
			_losePanel.SetActive(false);
			_mainMenuPanel.SetActive(true);
			_settingPanel.SetActive(false);
			_scorePanel.SetActive(false);
			_playBtn.onClick.AddListener(OnPlay);
			_settingBtn.onClick.AddListener(OnSetting);
			_homeButton.onClick.AddListener(OnBackHome);
			_replayButton.onClick.AddListener(OnReplay);
			_remuseButton.onClick.AddListener(OnRemuse);
			_loseButton.onClick.AddListener(OnReplay);
			_soundToggle.onValueChanged.AddListener(OnSoundToggle);
		}

		private void OnPlay()
		{
			_mainMenuPanel.SetActive(false);
			_scorePanel.SetActive(true);
		}
		private void OnSetting()
		{
			_settingPanel.SetActive(true);
		}
		private void OnRemuse()
		{
			_settingPanel.SetActive(false);
		}
		private void OnBackHome()
		{
			_mainMenuPanel.SetActive(true);
			_settingPanel.SetActive(false);
			_scorePanel.SetActive(false);
			GameManager.Instance.Restart();
		}
		private void OnReplay()
		{
			_settingPanel.SetActive(false);
			_losePanel.SetActive(false);
			GameManager.Instance.Restart();
		}
		private void ShowGameOver()
		{
			StartCoroutine(ShowLosePanle());
		}
		private void OnSoundToggle(bool isOn)
		{
			AudioListener.volume = isOn ? 1 : 0;
			Debug.Log("Sound " + (isOn ? "ON" : "OFF"));
		}

		private void UpdateScore(int newScore)
		{
			_scoreTxt.text = $"{newScore}";
		}
		private void UpdateHighScore(int newHighScore)
		{
			_highScoreTxt.text = $"{newHighScore}";
		}

		private IEnumerator ShowLosePanle()
		{
			yield return new WaitForSeconds(.5f);
			_losePanel.SetActive(true);
		}
	}
}