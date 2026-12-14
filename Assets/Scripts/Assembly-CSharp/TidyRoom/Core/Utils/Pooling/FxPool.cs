using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Core.Utils.Pooling
{
	public abstract class FxPool
	{
		private const string LogTag = "[FxPool]";

		private static readonly Stack<List<FxPoolItem>> TreeBuffers;

		private readonly string _name;

		private readonly Transform _root;

		private readonly Stack<FxPoolItem> _free;

		private readonly List<FxPoolItem> _inUse;

		public bool ReleaseOnParticlesStopped;

		private static readonly List<FxPoolItem> LiveParticleItems;

		public int Count => 0;

		public static int LiveParticleItemCount => 0;

		public int InUseCount => 0;

		protected FxPool(string name, Transform root)
		{
		}

		public void Prewarm(int count)
		{
		}

		public void ReleaseAll()
		{
		}

		public static void Release(FxPoolItem item)
		{
		}

		public static void Release(Component component)
		{
		}

		public static T ReleaseOnComplete<T>(Component component, T tween) where T : Tween
		{
			return null;
		}

		public static void SetTween(Component component, Tween tween)
		{
		}

		protected FxPoolItem GetItem(Transform parent)
		{
			return null;
		}

		protected abstract Component CreatePayload(Transform root);

		protected virtual void OnGet(Component payload)
		{
		}

		protected virtual void OnRelease(Component payload)
		{
		}

		private FxPoolItem Create()
		{
			return null;
		}

		public static bool HasLiveParticles()
		{
			return false;
		}

		internal static void OnItemEnabled(FxPoolItem item)
		{
		}

		internal static void OnItemDisabled(FxPoolItem item)
		{
		}

		private void ReleaseOne(FxPoolItem item)
		{
		}
	}
	public class FxPool<T> : FxPool where T : Component
	{
		private readonly Func<Transform, T> _create;

		private readonly Action<T> _onGet;

		private readonly Action<T> _onRelease;

		public FxPool(string name, Transform root, Func<Transform, T> create, Action<T> onGet = null, Action<T> onRelease = null)
			: base(null, null)
		{
		}

		public T Get(Transform parent)
		{
			return null;
		}

		protected override Component CreatePayload(Transform root)
		{
			return null;
		}

		protected override void OnGet(Component payload)
		{
		}

		protected override void OnRelease(Component payload)
		{
		}
	}
}
