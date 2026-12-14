using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TidyRoom.Core.Utils.Fade
{
	public class FadeComponent : MonoBehaviour
	{
		private Tuple<TextMeshPro, float>[] _textAlphaTuple;

		private Tuple<SpriteRenderer, float>[] _spriteAlphaTuple;

		private Sequence _fade;

		private bool _isInitialized;

		private void Awake()
		{
		}

		private void Init(bool includeInactive = false)
		{
		}

		public void Stop()
		{
		}

		public Sequence Fade(bool visible, float duration, Action onComplete = null, bool includeInactive = false, bool setInitialAlpha = false)
		{
			return null;
		}

		public void FadeImmediate(bool visible)
		{
		}
	}
}
