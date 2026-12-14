using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.ItemFly.Trail
{
	[DefaultExecutionOrder(10000)]
	public class ItemFlyTrail : MonoBehaviour
	{
		public const float WorldScale = 0.6f;

		public const int LayerCount = 3;

		public ParticleSystem[] Layers;

		private ParticleSystem _root;

		private ParticleSystemRenderer[] _renderers;

		private int[] _orderOffsets;

		private SpriteRenderer _flyer;

		private int _flyerOrder;

		private bool _stopped;

		private const float WarmScale = 0.001f;

		public bool IsPlaying => false;

		public SpriteRenderer Flyer => null;

		private void Awake()
		{
		}

		public void Play(SpriteRenderer flyer)
		{
		}

		public void StopFollowing()
		{
		}

		public void Warm(Vector3 position, int layer, int sortingLayerId, int sortingOrder)
		{
		}

		public void Kill()
		{
		}

		private void FollowOrder()
		{
		}

		private void Update()
		{
		}
	}
}
