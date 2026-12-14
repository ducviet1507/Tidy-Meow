using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

namespace TidyRoom.Extensions
{
	public static class DoTweenExtensions
	{
		public static Tween DODynamicMove(this Transform target, Transform endTransform, float duration, bool snapping = false)
		{
			return null;
		}

		public static Tween DODynamicMove(this Transform target, DOGetter<Vector3> endPositionGetter, float duration, bool getStartPositionOnStart = false, bool snapping = false)
		{
			return null;
		}
	}
}
