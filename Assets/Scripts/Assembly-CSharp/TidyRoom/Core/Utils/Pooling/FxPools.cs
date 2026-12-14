using System;
using UnityEngine;

namespace TidyRoom.Core.Utils.Pooling
{
	public static class FxPools
	{
		public static Transform CreateRoot(string name, Transform parent)
		{
			return null;
		}

		public static FxPool<Transform> Nodes(string name, Transform root)
		{
			return null;
		}

		public static FxPool<SpriteRenderer> Sprites(string name, Transform root)
		{
			return null;
		}

		public static FxPool<ParticleSystem> Particles(string name, Transform root, ParticleSystem prefab, Action<ParticleSystem> setup)
		{
			return null;
		}
	}
}
