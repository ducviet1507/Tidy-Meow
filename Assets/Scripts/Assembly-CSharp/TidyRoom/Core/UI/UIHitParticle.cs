using System;
using System.Collections.Generic;
using TidyRoom.Core.Utils.Pooling;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.Core.UI
{
	public class UIHitParticle : MonoBehaviour, IPoolable
	{
		public SortingGroup SortingGroup;

		public List<ParticleSystem> ParticleSystems;

		private Action _onComplete;

		private int _sortingLayerId;

		private int _sortingOrder;

		private void Awake()
		{
		}

		public void PlayParticles(Action onComplete = null)
		{
		}

		public int GetPoolId()
		{
			return 0;
		}

		public void OnSpawn()
		{
		}

		public void OnRecycle()
		{
		}

		private void OnParticleSystemStopped()
		{
		}
	}
}
