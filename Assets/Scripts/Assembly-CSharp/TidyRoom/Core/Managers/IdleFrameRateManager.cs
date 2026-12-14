using System.Collections.Generic;
using DG.Tweening;
using TidyRoom.Core.Units;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class IdleFrameRateManager : IManagerUnit, ITickingUnit
	{
		private const string LogTag = "[IdleFrameRate]";

		private const float LongActiveLogSeconds = 10f;

		public static readonly object TimerOnly;

		private static bool _isIdle;

		private static float _lastActivityTime;

		private static float _phaseStartTime;

		private static float _lastInputTime;

		private static bool _loggedLongActive;

		private static bool _loggedCannotDrop;

		private static bool _loggedMode;

		private static bool _loggedEnabled;

		private static float _loggedDelay;

		private static int _loggedFrameRate;

		private static readonly List<(ParticleSystem System, int Frame)> WatchedParticles;

		private static readonly List<(Animator Animator, int Frame)> WatchedAnimators;

		private static readonly List<ParticleSystem> ParticleBuffer;

		private readonly List<Tween> _tweens;

		private RemoteConfigManager _remoteConfigManager;

		private LoadingManager _loadingManager;

		public int Id => 0;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public static void MarkActive(string reason)
		{
		}

		public static void KeepFullRateWhileAlive(ParticleSystem system)
		{
		}

		public static void KeepFullRateWhilePlaying(Animator animator)
		{
		}

		private static void Watch<T>(List<(T Target, int Frame)> list, T target) where T : Object
		{
		}

		public void ManualUpdate()
		{
		}

		private string GetActivity()
		{
			return null;
		}

		private static bool HasLiveParticles()
		{
			return false;
		}

		private static bool HasPlayingAnimator()
		{
			return false;
		}

		private static bool IsPlayingOnce(Animator animator)
		{
			return false;
		}

		private static void RemoveSwap<T>(List<T> list, int index)
		{
		}

		private bool HasAnimatingTween()
		{
			return false;
		}

		private static bool IsAnimating(Tween tween)
		{
			return false;
		}

		private void SetIdle(int idleFrameRate)
		{
		}

		private static void SetFullRate()
		{
		}

		private static void StartPhase()
		{
		}

		private static int GetTargetFrameRate()
		{
			return 0;
		}

		private static bool LogModeIfChanged(IdleFrameRateConfigData config)
		{
			return false;
		}

		private void LogLongActive(float now)
		{
		}

		private static string DescribeTween(Tween tween)
		{
			return null;
		}
	}
}
