using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using TidyRoom.Analytics;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public abstract class AdUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRetryAfterDelay_003Ed__118 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public double delaySeconds;

			public AdUnit _003C_003E4__this;

			public int chainId;

			private TaskAwaiter _003C_003Eu__1;

			private MainThreadAwaitable _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const string LogTag = "[Ad]";

		private const double RetryDelayCapSeconds = 64.0;

		private const double NoFillRetryDelayBaseSeconds = 5.0;

		private const double NoFillRetryDelayCapSeconds = 300.0;

		private static readonly TimeSpan PassiveRestartCooldown;

		private static readonly TimeSpan LostLoadTimeout;

		private static readonly TimeSpan ShowRequestMaxRetryWait;

		private static readonly TimeSpan StaleShowTimeout;

		private static readonly TimeSpan LoadLatencySlack;

		private readonly string _iosId;

		private readonly string _androidId;

		private string _unitId;

		private int _chainId;

		private DateTime _stoppedAt;

		private bool _isStopReported;

		private DateTime _loadRequestedAt;

		private DateTime _retryDueAt;

		public bool IsReady;

		private DateTime _showStartedAt;

		private string _givenUpUnitId;

		private bool _isLoadDuringGivenUpShow;

		private DateTime _loadLatencyBaseline;

		private bool _isLentShow;

		private bool _isShowGiveUpLogged;

		private bool _isDisplayPending;

		private bool _isOutcomePending;

		private bool _isRevenuePending;

		protected readonly AdManager Manager;

		public abstract AdUnitId AdUnitId { get; }

		public int RetryAttempt { get; private set; }

		public AdLoadState LoadState { get; private set; }

		public AdLoadFailure LastLoadFailure { get; private set; }

		public bool IsLoadPending => false;

		private bool IsLoadLost => false;

		internal bool IsLoadInFlight => false;

		public bool IsShowing { get; protected set; }

		internal bool IsShowingFresh => false;

		public string Placement { get; private set; }

		public MaxSdkBase.AdInfo LoadedAdInfo { get; private set; }

		internal AdUnit SharedUnit { get; set; }

		internal bool IsSharedUnit { get; set; }

		internal bool HasBeenShared { get; set; }

		public AdUnit AdSource => null;

		internal AdUnit Borrower { get; private set; }

		internal AdFloorSlot BorrowedFloorSlot { get; set; }

		internal AdFloorLoad FloorLoad { get; private set; }

		internal string LoadedFloorLoadId { get; set; }

		internal AdFloorLoad LoadedFloorLoad { get; set; }

		public string BuiltInUnitId => null;

		public string Format => null;

		protected virtual bool CanLoad => false;

		internal string MaxPlacement { get; private set; }

		public AdUnit(string iosId, string androidId, AdManager adManager)
		{
		}

		public string GetUnitId()
		{
			return null;
		}

		public bool IsCurrentUnitId(string maxAdUnitId)
		{
			return false;
		}

		internal void ApplyWantedUnitId(string wantedUnitId)
		{
		}

		private static double GetRetryDelaySeconds(int failCount, MaxSdkBase.ErrorCode code)
		{
			return 0.0;
		}

		public bool SetReady(MaxSdkBase.AdInfo adInfo)
		{
			return false;
		}

		protected abstract void RequestLoad(string maxAdUnitId);

		public bool TryLoad(string reason)
		{
			return false;
		}

		protected void LoadForShow()
		{
		}

		private bool TryLoad(string reason, bool isShowRequest)
		{
			return false;
		}

		private void IssueLoad(string reason)
		{
		}

		private void GiveUpStaleShow()
		{
		}

		private void LogShowGivenUp(string trigger)
		{
		}

		private void MarkShowGivenUp()
		{
		}

		internal void ReloadAfterGivenUpShow(string maxAdUnitId, string reason, bool isReloadOn)
		{
		}

		public string OnLoadFailed(MaxSdkBase.ErrorInfo errorInfo, int maxConsecutiveFails, AdLoadFailure failure)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRetryAfterDelay_003Ed__118))]
		private Task RetryAfterDelay(double delaySeconds, int chainId)
		{
			return null;
		}

		private void DeferOffline()
		{
		}

		public bool TryShowAd(string placement, string maxPlacement = null)
		{
			return false;
		}

		protected abstract bool TryShow();

		internal string LendLoadedAd(AdUnit borrower)
		{
			return null;
		}

		internal void RegisterOwnShowForSharing()
		{
		}

		internal MaxSdkBase.AdInfo HandOverLoadedAd()
		{
			return null;
		}

		internal void TakeBackLoadedAd(MaxSdkBase.AdInfo adInfo)
		{
		}

		internal void StopOwnLoadChain()
		{
		}

		public void GiveUpShow(string reason)
		{
		}

		protected void EndSharedShow(bool isShowGivenUp = false)
		{
		}

		public bool TryConsumeDisplay()
		{
			return false;
		}

		public bool TryConsumeOutcome()
		{
			return false;
		}

		public bool TryConsumeRevenue()
		{
			return false;
		}

		private static bool TryConsume(ref bool isPending)
		{
			return false;
		}
	}
}
