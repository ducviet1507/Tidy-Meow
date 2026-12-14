using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AdjustSdk;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Marketing;
using UnityEngine;

namespace TidyRoom.Analytics
{
	public class AdjustInitialization : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass43_0
		{
			public CommandManager commandManager;

			internal bool _003CFetchDataMarketing_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CFallbackToSdkData_003Ed__46 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AdjustInitialization _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CFetchDataMarketing_003Ed__43 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AdjustInitialization _003C_003E4__this;

			private _003C_003Ec__DisplayClass43_0 _003C_003E8__1;

			private MarketingData _003CmarketingData_003E5__2;

			private CancellationTokenSource _003CtimeoutCts_003E5__3;

			private CancellationTokenSource _003ClinkedCts_003E5__4;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<GetDataMarketingResponse> _003C_003Eu__2;

			private TaskAwaiter<UpdateMarketingResponse> _003C_003Eu__3;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnSaveLoaded_003Ed__44 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AdjustInitialization _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CTryUpdateMarketingDataFromSdk_003Ed__47 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AdjustInitialization _003C_003E4__this;

			private MarketingData _003CmarketingData_003E5__2;

			private TaskAwaiter<UpdateMarketingResponse> _003C_003Eu__1;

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

		public const string OrganicStatus = "Organic";

		public const string NonOrganicStatus = "Non-organic";

		private const string OrganicNetwork = "Organic";

		private const string UserIdParameter = "user_id";

		private const string DeviceIdParameter = "device_id";

		private const int MaxPendingActions = 200;

		private static readonly Regex TrailingIdPattern;

		private static readonly Regex CombinedCampaignPattern;

		private static readonly Queue<Action> PendingActions;

		private static readonly object PendingLock;

		private static bool _isSdkReady;

		private static string _userId;

		private static bool _pendingOverflowReported;

		public static AdjustInitialization Instance;

		private AdjustAttribution _sdkAttribution;

		private bool _isSaveLoaded;

		private bool _triedGettingDataFromDataDB;

		public static bool IsStarted { get; private set; }

		public static string Adid { get; private set; }

		private static AdjustEnvironment Environment => default(AdjustEnvironment);

		public static event Action<string> OnAdidResolved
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

		private void Awake()
		{
		}

		public void StartSdk()
		{
		}

		public static void SetUserId(long userId)
		{
		}

		public static void TrackEvent(AdjustEvent adjustEvent)
		{
		}

		public static void TrackAdRevenue(AdjustAdRevenue adRevenue)
		{
		}

		public static void TrackConsent(bool gdprApplies, bool adPersonalization, bool adUserData)
		{
		}

		public static string ToCampaignName(string campaign)
		{
			return null;
		}

		public static string ToCampaignId(string campaign)
		{
			return null;
		}

		private static string ExtractTrailingId(string value)
		{
			return null;
		}

		private static void Run(Action action)
		{
		}

		private static void FlushPendingActions()
		{
		}

		private void OnContextReady()
		{
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		[AsyncStateMachine(typeof(_003CFetchDataMarketing_003Ed__43))]
		private void FetchDataMarketing()
		{
		}

		[AsyncStateMachine(typeof(_003COnSaveLoaded_003Ed__44))]
		private void OnSaveLoaded()
		{
		}

		private void OnAttributionChanged(AdjustAttribution attribution)
		{
		}

		[AsyncStateMachine(typeof(_003CFallbackToSdkData_003Ed__46))]
		private void FallbackToSdkData()
		{
		}

		[AsyncStateMachine(typeof(_003CTryUpdateMarketingDataFromSdk_003Ed__47))]
		private Task TryUpdateMarketingDataFromSdk()
		{
			return null;
		}

		private static bool IsSameAttribution(MarketingData existing, MarketingData candidate)
		{
			return false;
		}

		private static void RefetchRemoteConfigs()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
