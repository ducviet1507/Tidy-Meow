using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.ItemFly.Shadow
{
	[DefaultExecutionOrder(10000)]
	public class ItemFlyShadow : MonoBehaviour
	{
		public const int OrderBelowFlyer = 4;

		public SpriteRenderer Renderer;

		public Color Color;

		public float MaxOffset;

		public Vector2 Direction;

		[Range(0f, 1f)]
		public float TakeoffPortion;

		public AnimationCurve TakeoffCurve;

		[Range(0f, 1f)]
		public float LandingPortion;

		public AnimationCurve LandingCurve;

		private SpriteRenderer _flyer;

		private Transform _flyerTransform;

		private Vector3 _offset;

		private float _lift;

		public bool IsPlaying => false;

		public SpriteRenderer Flyer => null;

		public void Play(SpriteRenderer flyer)
		{
		}

		public Tween Lift(float duration)
		{
			return null;
		}

		public void Stop()
		{
		}

		private void SetProgress(float p)
		{
		}

		private void LateUpdate()
		{
		}

		private void Follow()
		{
		}
	}
}
