using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.ItemFly.EnterStars
{
	public class ItemFlyEnterStars : MonoBehaviour
	{
		public const float StartBelowMouth = 0.084f;

		public const int StarCount = 4;

		public const float Stagger = 0.025f;

		private const float SpanHalfWidth = 0.3f;

		private const float SlotFill = 0.6f;

		public ParticleSystem[] Layers;

		private ParticleSystem _root;

		private ParticleSystemRenderer[] _renderers;

		private int _emitted;

		private float _elapsed;

		public bool IsPlaying => false;

		private void Awake()
		{
		}

		public void Play(Vector3 mouth, float boxWidth, SpriteRenderer flyer)
		{
		}

		public void Play(Vector3 mouth, float boxWidth, int layer, int sortingLayerId, int sortingOrder)
		{
		}

		public void Kill()
		{
		}

		private void Update()
		{
		}

		private void EmitDue()
		{
		}
	}
}
