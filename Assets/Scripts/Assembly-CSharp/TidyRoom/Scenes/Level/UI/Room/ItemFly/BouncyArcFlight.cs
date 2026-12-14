using System;
using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.UI.Room.ItemFly
{
	public static class BouncyArcFlight
	{
		private const float SquatDuration = 0.08f;

		private const float DropDuration = 0.1f;

		private const float LeanAngle = 8f;

		public static Sequence Build(ItemFlight f, ItemFlyFx fx)
		{
			return null;
		}

		private static Tween Curve(Transform target, Vector3 p0, Vector3 p1, Vector3 p2, Func<Vector3> drift, float duration)
		{
			return null;
		}

		private static Tween Drop(Transform target, Vector3 from, Vector3 to, Func<Vector3> drift, float duration)
		{
			return null;
		}

		private static Tween TurnUpright(Transform t, float lean, float duration)
		{
			return null;
		}
	}
}
