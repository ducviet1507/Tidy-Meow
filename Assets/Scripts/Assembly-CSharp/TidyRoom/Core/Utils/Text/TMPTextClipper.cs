using TMPro;
using UnityEngine;

namespace TidyRoom.Core.Utils.Text
{
	public class TMPTextClipper : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI textComponent;

		[SerializeField]
		private TextMeshPro textMeshComponent;

		[Tooltip("Left side clipping (0=none, 1=fully clipped)")]
		[Range(0f, 1f)]
		[SerializeField]
		private float clipLeft;

		[Tooltip("Right side clipping (0=none, 1=fully clipped)")]
		[Range(0f, 1f)]
		[SerializeField]
		private float clipRight;

		[Tooltip("Top side clipping (0=none, 1=fully clipped)")]
		[Range(0f, 1f)]
		[SerializeField]
		private float clipTop;

		[Tooltip("Bottom side clipping (0=none, 1=fully clipped)")]
		[Range(0f, 1f)]
		[SerializeField]
		private float clipBottom;

		private Material material;

		private static readonly int ClipLeftProperty;

		private static readonly int ClipRightProperty;

		private static readonly int ClipTopProperty;

		private static readonly int ClipBottomProperty;

		private void Awake()
		{
		}

		private void SetupMaterial()
		{
		}

		private void Start()
		{
		}

		private void OnValidate()
		{
		}

		private void Update()
		{
		}

		private void UpdateClipValues()
		{
		}

		public void SetClipLeft(float value)
		{
		}

		public void SetClipRight(float value)
		{
		}

		public void SetClipTop(float value)
		{
		}

		public void SetClipBottom(float value)
		{
		}

		public void AnimateClipLeft(float value)
		{
		}

		public void AnimateClipRight(float value)
		{
		}

		public void AnimateClipTop(float value)
		{
		}

		public void AnimateClipBottom(float value)
		{
		}

		public void ResetClipping()
		{
		}

		public float GetClipLeft()
		{
			return 0f;
		}

		public float GetClipRight()
		{
			return 0f;
		}

		public float GetClipTop()
		{
			return 0f;
		}

		public float GetClipBottom()
		{
			return 0f;
		}
	}
}
