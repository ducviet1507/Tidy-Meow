using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Core.Utils.Pooling
{
	public sealed class FxPoolItem : MonoBehaviour
	{
		public Tween Tween;

		public bool ReleaseOnParticlesStopped;

		internal FxPool Pool;

		internal Component Payload;

		internal int Index;

		internal ParticleSystem[] ParticleSystems;

		internal int LiveIndex;

		internal Vector3 RestPosition;

		internal Quaternion RestRotation;

		internal Vector3 RestScale;

		public TweenCallback ReleaseCallback { get; private set; }

		public int Lease { get; internal set; }

		public bool IsInUse => false;

		internal void Init(FxPool pool, Component payload)
		{
		}

		public void Release()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnParticleSystemStopped()
		{
		}
	}
}
