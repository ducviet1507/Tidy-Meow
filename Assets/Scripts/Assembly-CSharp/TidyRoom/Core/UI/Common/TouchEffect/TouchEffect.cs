using UnityEngine;

namespace TidyRoom.Core.UI.Common.TouchEffect
{
	public class TouchEffect : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer innerCircle;

		[SerializeField]
		private SpriteRenderer outerCircle;

		private static TouchEffect _instance;

		private float _defaultScale;

		public static void Show()
		{
		}

		private void OnDestroy()
		{
		}

		private void Initialize(Vector3 position)
		{
		}

		private void Reset()
		{
		}

		private void Play()
		{
		}
	}
}
