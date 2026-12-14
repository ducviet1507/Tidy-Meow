using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Data;
using UnityEngine;

namespace TidyRoom.Scenes.Level.Managers
{
	public class GameStateManager : IManagerUnit
	{
		[CompilerGenerated]
		private sealed class _003CGameEndRoutine_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameStateManager _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGameEndRoutine_003Ed__41(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const string FtueRewardClaimedKey = "FTUE_REWARD_CLAIMED";

		private GameState _gameState;

		private FailReason _failReason;

		private DateTime? _hasOperationSince;

		private Coroutine _gameWinOrLoseCoroutine;

		private LevelManager _levelManager;

		private FlowManager _flowManager;

		private LevelOperationManager _levelOperationManager;

		private SaveManager _saveManager;

		private AnalyticsManager _analyticsManager;

		private InventoryManager _inventoryManager;

		private RemoteConfigManager _remoteConfigManager;

		private AdManager _adManager;

		private EgoManager _egoManager;

		private LevelStateSaveManager _levelStateSaveManager;

		private LevelTutorialManager _levelTutorialManager;

		private FailReason _resumedFailReason;

		private bool _isTimeout;

		private bool _isTrayFull;

		private bool _isWin;

		public int Id => 0;

		public bool IsLevelEnded => false;

		public GameState State => default(GameState);

		public FailReason FailReason => default(FailReason);

		private ActiveLevelData ActiveLevelData => null;

		public event Action OnLevelEnded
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

		public void Reset()
		{
		}

		public void Bind()
		{
		}

		public void SetResumedFailReason(FailReason failReason)
		{
		}

		public void Clear()
		{
		}

		public void CheckGameState()
		{
		}

		private void TimeOutFail()
		{
		}

		private void TrayFullFail()
		{
		}

		private void Win()
		{
		}

		[IteratorStateMachine(typeof(_003CGameEndRoutine_003Ed__41))]
		private IEnumerator GameEndRoutine()
		{
			return null;
		}

		private void StartLevelFailFlow()
		{
		}

		private void StartLevelWinFlow()
		{
		}

		private void TryGrantFtueReward()
		{
		}

		public void SetGameStatePlay(FailReason failReason)
		{
		}

		public void SetGameStateTimeoutFail()
		{
		}

		public void SetGameStateTrayFullFail()
		{
		}

		public void SetGameStateLose()
		{
		}

		public void SetGameStateWin()
		{
		}

		public void LevelQuit()
		{
		}
	}
}
