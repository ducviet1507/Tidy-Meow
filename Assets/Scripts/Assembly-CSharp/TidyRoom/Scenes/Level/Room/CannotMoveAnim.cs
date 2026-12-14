using System;
using DG.Tweening;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Room
{
	public static class CannotMoveAnim
	{
		private const float SquashTime = 0.06f;

		private const float Squash = 0.06f;

		private const float SettleTime = 0.31f;

		private const float Angle = 7f;

		private const float Frequency = 4f;

		private const float Damping = 7f;

		private const float SquashFrequency = 4f;

		private const float SquashDamping = 9f;

		private const float SquashSpread = 0.7f;

		private const float TintInTime = 0.05f;

		private const float TintHoldUntil = 0.16f;

		private const float TintTime = 0.4f;

		private static readonly Color Tint;

		public static Sequence Create(RoomItemView view)
		{
			return null;
		}

		private static Tween Over(float duration, Action<float> pose)
		{
			return null;
		}

		private static float Decay(float t, float duration, float damping)
		{
			return 0f;
		}

		private static float TintAmount(float t)
		{
			return 0f;
		}

		private static Vector2 Squashed(float squash)
		{
			return default(Vector2);
		}

		private static float OutQuad(float x)
		{
			return 0f;
		}
	}
}
