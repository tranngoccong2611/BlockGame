using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SmoothSpriteChanger : MonoBehaviour
{
	[Header("Background")]
	[SerializeField] private Image backgroundImage;
	[SerializeField] private Sprite _spriteBG_1;
	[SerializeField] private Sprite _spriteBG_2;

	[Header("Play Button")]
	[SerializeField] private Image playButtonImage;
	[SerializeField] private Sprite _spritePlayA;
	[SerializeField] private Sprite _spritePlayB;

	[SerializeField] private float switchInterval = 1f;
	[SerializeField] private float scaleDuration = 0.2f;
	[SerializeField] private float minScale = 0.7f;

	private bool showingA = true;

	private void OnEnable()
	{
		InvokeRepeating(nameof(SwitchSprite), 0f, switchInterval);
	}

	private void OnDisable()
	{
		CancelInvoke(nameof(SwitchSprite));
	}

	private void SwitchSprite()
	{
		if (!gameObject.activeInHierarchy) return;
		StartCoroutine(PlayButtonEffect());
	}

	private IEnumerator PlayButtonEffect()
	{
		Vector3 originalScale = playButtonImage.transform.localScale;
		Vector3 targetScale = originalScale * minScale;
		float t = 0f;

		while (t < scaleDuration)
		{
			t += Time.deltaTime;
			float progress = t / scaleDuration;
			playButtonImage.transform.localScale = Vector3.Lerp(originalScale, targetScale, progress);
			yield return null;
		}

		playButtonImage.sprite = showingA ? _spritePlayA : _spritePlayB;
		backgroundImage.sprite = showingA ? _spriteBG_1 : _spriteBG_2;

		showingA = !showingA; 

		t = 0f;
		while (t < scaleDuration)
		{
			t += Time.deltaTime;
			float progress = t / scaleDuration;
			playButtonImage.transform.localScale = Vector3.Lerp(targetScale, originalScale, progress);
			yield return null;
		}
	}
}
