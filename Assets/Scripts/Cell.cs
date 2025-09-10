using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Gameplay.Manager;
namespace Gameplay
{
	public class Cell : MonoBehaviour
	{
		private SpriteRenderer _spriteRenderer;

		private void Awake()
		{
			_spriteRenderer = GetComponent<SpriteRenderer>();
		}

		public void Normal()
		{
			gameObject.SetActive(true);
			_spriteRenderer.color = Color.white;
			_spriteRenderer.sprite = ThemManager.Instance.CurrentNormalSprite;
		}

		public void Hightlight()
		{
			gameObject.SetActive(true);
			_spriteRenderer.color = Color.white;
			_spriteRenderer.sprite = ThemManager.Instance.CurrentHighlightSprite;
		}

		public void Hover()
		{
			gameObject.SetActive(true);
			_spriteRenderer.color = new Color(1.0f, 1.0f, 1.0f, .5f);
			_spriteRenderer.sprite = ThemManager.Instance.CurrentNormalSprite;
		}

		public void Hide()
		{
			gameObject.SetActive(false);
		}

		// Hàm này để cập nhật sprite ngay khi theme đổi
		public void RefreshSprite()
		{
			if (!gameObject.activeSelf) return;

			// Nếu cell đang highlight thì dùng highlight sprite
			if (_spriteRenderer.sprite == ThemManager.Instance.CurrentHighlightSprite)
				_spriteRenderer.sprite = ThemManager.Instance.CurrentHighlightSprite;
			else
				_spriteRenderer.sprite = ThemManager.Instance.CurrentNormalSprite;
		}
	}
}