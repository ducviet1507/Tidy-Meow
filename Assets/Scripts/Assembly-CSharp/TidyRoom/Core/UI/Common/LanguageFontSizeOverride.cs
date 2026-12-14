using System;
using TMPro;
using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	public class LanguageFontSizeOverride : MonoBehaviour
	{
		[Serializable]
		private struct LanguageFontSize
		{
			[Tooltip("I2 language code, e.g. ar.")]
			public string languageCode;

			[Tooltip("Font size in this language. Auto-size is off while it applies.")]
			public float fontSize;
		}

		[SerializeField]
		private TMP_Text text;

		[SerializeField]
		private LanguageFontSize[] languages;

		private bool _isOverridden;

		private bool _savedAutoSizing;

		private float _savedFontSize;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Apply()
		{
		}
	}
}
