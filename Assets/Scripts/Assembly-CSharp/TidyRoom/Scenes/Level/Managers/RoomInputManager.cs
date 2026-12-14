using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Room;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Managers
{
	public class RoomInputManager : IManagerUnit, ITickingUnit
	{
		private const float TapSlopRatio = 1f / 130f;

		private const float WheelZoomRate = 0.1f;

		private static readonly RaycastHit[] HudHits;

		private LevelManager _levelManager;

		private GameStateManager _gameStateManager;

		private CollectManager _collectManager;

		private bool _isPressed;

		private bool _isBlocked;

		private bool _isMoved;

		private int _pointerCount;

		private Vector2 _pressPosition;

		private Vector2 _lastPosition;

		private float _pinchStartDistance;

		private float _pinchStartZoom;

		private int _gestureLocks;

		public int Id => 0;

		public bool IsGestureLocked => false;

		public event Action OnZoomed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void LockGestures()
		{
		}

		public void UnlockGestures()
		{
		}

		public void ManualUpdate()
		{
		}

		private void TouchDown()
		{
		}

		private void TouchActive(RoomView room)
		{
		}

		private void TouchUp(RoomView room)
		{
		}

		private void UpdatePinch(RoomView room, Vector2 first, Vector2 second)
		{
		}

		private static Vector2 GetPointerPosition()
		{
			return default(Vector2);
		}

		private bool IsBeyondTapSlop(Vector2 position)
		{
			return false;
		}

		private void ResetGesture()
		{
		}

		public static bool IsOverHud(Vector2 screenPosition)
		{
			return false;
		}

		public static bool IsUnderLevelHud(Vector2 screenPosition)
		{
			return false;
		}
	}
}
