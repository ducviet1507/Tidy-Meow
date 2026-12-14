using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Room
{
	public class RoomItemView : MonoBehaviour
	{
		public const string TutorialHighlightMaterialResource = "RoomItemHint";

		public const string HintGlowMaterialResource = "RoomItemHintGlow";

		private static readonly int FadingFadeId;

		public SpriteRenderer Renderer;

		private Vector3 _restPosition;

		private Quaternion _restRotation;

		private Vector3 _restScale;

		private Color _restColor;

		private Sequence _cannotMove;

		private Tween _punch;

		private float _punchAmount;

		private Material _defaultMaterial;

		private MaterialPropertyBlock _block;

		private Tween _highlight;

		private void Awake()
		{
		}

		public void Init(RoomItemModel model, int sortingLayerId, int sortingOrder)
		{
		}

		public void PlayCannotMove()
		{
		}

		public void PlayPunch(float strength, float duration, int vibrato, float elasticity)
		{
		}

		public void StopPoseAnims()
		{
		}

		public void SetPose(float angle, Vector2 scale)
		{
		}

		private void SetPose(float angle, Vector2 scale, Vector3 pivot)
		{
		}

		public void SetTint(Color tint)
		{
		}

		public void Highlight(Material material, float fadeDuration)
		{
		}

		public void ClearHighlight()
		{
		}

		private void EndCannotMove()
		{
		}

		private void SetPunch(Vector3 punch)
		{
		}

		private void EndPunch()
		{
		}

		private void ResetPose()
		{
		}

		private Vector3 BasePivot()
		{
			return default(Vector3);
		}

		private void SetHighlightFade(float fade)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
