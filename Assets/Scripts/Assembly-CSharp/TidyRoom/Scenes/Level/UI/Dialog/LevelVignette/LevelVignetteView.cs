using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Dialog.LevelVignette
{
	public class LevelVignetteView : MonoBehaviour
	{
		private static readonly int AspectRatio;

		private static readonly int EdgeThickness;

		private static readonly int EdgeSmoothness;

		private static readonly int CornerRadius;

		private const float VignetteEdgeThicknessValue = 0.05f;

		private const float VignetteEdgeSmoothnessValue = 1.75f;

		private const float VignetteCornerRadiusValue = 0.15f;

		public SpriteRenderer SpriteRenderer;

		private Material _material;

		private float _appliedAspect;

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		public void Setup()
		{
		}

		public void DoFlash()
		{
		}
	}
}
