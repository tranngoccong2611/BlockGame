using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Gameplay;
namespace Gameplay.Manager
{

	public class ThemManager : MonoBehaviour
	{
		public static ThemManager Instance { get; private set; }
		[SerializeField] private ThemeSO _bronzeTheme;
		[SerializeField] private ThemeSO _silverTheme;

		[Header("Render")]
		[SerializeField] private SpriteRenderer _boardRender;
		[SerializeField] private SpriteRenderer _bgRender;
		[SerializeField] private Image _scoreIconRender;
		[SerializeField] private Image _settingIconRender;
		[SerializeField] private Image _settingPanleRender;
		[SerializeField] private Image _homeIconRender;
		[SerializeField] private Image _restartIconRender;
		[SerializeField] private Image _musicIconRender;
		[SerializeField] private Image _loseIconRender;
		[SerializeField] private Image _toggleOnIconRender;
		[SerializeField] private Image _toggleOffIconRender;
		public Sprite CurrentNormalSprite { get; private set; }
		public Sprite CurrentHighlightSprite { get; private set; }
		private void Awake()
		{
			Instance = this;
			ResetTheme();
		}

		public void ChangeTheme()
		{
			CurrentNormalSprite = _silverTheme.NormalSprite;
			CurrentHighlightSprite = _silverTheme.HighlightSprite;
			_boardRender.sprite = _silverTheme.BoardBG;
			_bgRender.sprite = _silverTheme.GameBG;
			_scoreIconRender.sprite = _silverTheme.ScoreIcon;
			_settingIconRender.sprite = _silverTheme.SettingIcon;
			_settingPanleRender.sprite = _silverTheme.SettingPanel;
			_homeIconRender.sprite = _silverTheme.HomeIcon;
			_restartIconRender.sprite = _silverTheme.RestartIcon;
			_musicIconRender.sprite = _silverTheme.MusicIcon;
			_loseIconRender.sprite = _silverTheme.LoseIcon;
			_toggleOnIconRender.sprite = _silverTheme.ToggleOn;
			_toggleOffIconRender.sprite = _silverTheme.ToggleOff;

			// Đổi sprite cho tất cả cell đang tồn tại ngay lập tức
			foreach (var cell in FindObjectsOfType<Cell>())
			{
				cell.RefreshSprite();
			}
		}
		public void ResetTheme()
		{
			CurrentNormalSprite = _bronzeTheme.NormalSprite;
			CurrentHighlightSprite = _bronzeTheme.HighlightSprite;
			_boardRender.sprite = _bronzeTheme.BoardBG;
			_bgRender.sprite = _bronzeTheme.GameBG;
			_scoreIconRender.sprite = _bronzeTheme.ScoreIcon;
			_settingIconRender.sprite = _bronzeTheme.SettingIcon;
			_settingPanleRender.sprite = _bronzeTheme.SettingPanel;
			_homeIconRender.sprite = _bronzeTheme.HomeIcon;
			_restartIconRender.sprite = _bronzeTheme.RestartIcon;
			_musicIconRender.sprite = _bronzeTheme.MusicIcon;
			_loseIconRender.sprite = _bronzeTheme.LoseIcon;
			_toggleOnIconRender.sprite = _bronzeTheme.ToggleOn;
			_toggleOffIconRender.sprite = _bronzeTheme.ToggleOff;
		}
	}
}