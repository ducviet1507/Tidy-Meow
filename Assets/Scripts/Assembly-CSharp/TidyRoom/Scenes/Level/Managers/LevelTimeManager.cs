using System;
using System.Runtime.CompilerServices;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;

namespace TidyRoom.Scenes.Level.Managers
{
	public class LevelTimeManager : IManagerUnit, ITickingUnit
	{
		public const float DefaultFreezeDuration = 10f;

		private LevelManager _levelManager;

		private GameStateManager _gameStateManager;

		private SaveManager _saveManager;

		private float _timer;

		private float _maxTime;

		private int _lastIntegerTime;

		private float _playTime;

		private float _freezeTimer;

		private bool _isFrozen;

		private bool _isTimerStarted;

		private int _countdownHolds;

		public int Id => 0;

		public float PlayTime => 0f;

		public float Timer => 0f;

		public float MaxTime => 0f;

		public bool IsFrozen => false;

		public bool IsTimerStarted => false;

		public bool IsCountdownHeld => false;

		public bool HasTimeLimit => false;

		public event Action<float> OnTimerChanged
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

		public event Action<float> OnTimerIntegerChanged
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

		public event Action<float> OnTimeAdded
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

		public event Action<bool> OnFreezeStateChanged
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

		public event Action<float> OnFreezeTimerUpdated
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

		public void SetTimer(float time)
		{
		}

		public SavedTimerState Capture()
		{
			return null;
		}

		public void Restore(SavedTimerState state)
		{
		}

		public void ManualUpdate()
		{
		}

		public void AddTime(float time)
		{
		}

		public void Freeze(float duration = 10f)
		{
		}

		private void EndFreeze()
		{
		}

		public bool IsTimerFinished()
		{
			return false;
		}

		public void StartTimer()
		{
		}

		public void HoldCountdown()
		{
		}

		public void ReleaseCountdown()
		{
		}

		private void SyncTimeLeft()
		{
		}
	}
}
