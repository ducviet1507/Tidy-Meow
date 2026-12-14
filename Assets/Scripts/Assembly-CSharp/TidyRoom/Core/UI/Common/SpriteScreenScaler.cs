using UnityEngine;

namespace TidyRoom.Core.UI.Common
{
	[RequireComponent(typeof(SpriteRenderer))]
	public class SpriteScreenScaler : MonoBehaviour
	{
		public enum ScaleMode
		{
			Fit = 0,
			Envelop = 1
		}

		[Header("Scale Settings")]
		[SerializeField]
		[Tooltip("Preserve the sprite's aspect ratio. If false, sprite will stretch to fill")]
		private bool preserveAspectRatio;

		[SerializeField]
		[Tooltip("Fit: sprite fits inside screen | Envelop: sprite covers entire screen")]
		private ScaleMode scaleMode;

		[SerializeField]
		[Tooltip("Additional scale multiplier applied after screen scaling")]
		private float scaleMultiplier;

		[Header("Update Settings")]
		[SerializeField]
		[Tooltip("Update scale every frame (useful for runtime resolution changes)")]
		private bool updateContinuously;

		[SerializeField]
		[Tooltip("Changes the sprite's size rather than local scale")]
		private bool scaleSpriteRenderer;

		private Camera _targetCamera;

		private SpriteRenderer _spriteRenderer;

		private Vector3 _initialScale;

		private Vector2? _lastScreenSize;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		public void UpdateScale()
		{
		}

		public void SetScaleMode(ScaleMode mode)
		{
		}

		public void SetPreserveAspectRatio(bool preserve)
		{
		}

		public void SetScaleMultiplier(float multiplier)
		{
		}

		public void SetTargetCamera(Camera camera)
		{
		}
	}
}
