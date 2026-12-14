using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Metica;

namespace TidyRoom.Core.Managers
{
	public static class AdSdkStartup
	{
		private static class SessionConfig
		{
			public const string Session = "session";

			public const string Cached = "cached";

			public const string None = "none";
		}

		private static class SessionReason
		{
			public const string Editor = "editor";

			public const string Disabled = "disabled";

			public const string NoKeys = "no_keys";

			public const string TimeoutCached = "timeout_cached";

			public const string ChooseFailed = "choose_failed";

			public const string SetupFailed = "setup_failed";

			public const string SrOverride = "sr_override";

			public const string MeticaOk = "metica_ok";

			public const string InitTimeout = "init_timeout";

			public const string InitFailed = "init_failed";

			public const string MeticaLate = "metica_late";
		}

		private enum StartResult
		{
			Max = 0,
			Metica = 1,
			MeticaInitFailed = 2
		}

		[CompilerGenerated]
		private sealed class _003CReportMaxInit_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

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
			public _003CReportMaxInit_003Ed__19(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CRun_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RemoteConfigManager remoteConfigManager;

			private float _003CinitTimeoutSeconds_003E5__2;

			private float _003CloginWaitSeconds_003E5__3;

			private float _003CwaitStart_003E5__4;

			private bool _003CisRefetchRequested_003E5__5;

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
			public _003CRun_003Ed__18(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CWatchMeticaInit_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float timeoutSeconds;

			private float _003CwatchStart_003E5__2;

			private bool _003CisLateLogged_003E5__3;

			private bool _003CisPollErrorLogged_003E5__4;

			private float _003CnextPollAt_003E5__5;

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
			public _003CWatchMeticaInit_003Ed__24(int _003C_003E1__state)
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

		private const string LogTag = "[AdSdkStartup]";

		private const string MaxSdkKey = "oCPzofRX10oAvEhf7t4OPvTGVD9H_26npcEteAS2Q_U7902NuMu_37uBwzicZqhET2Dfasim3L0RM6_nTT5Iqm";

		private const float InitPollSeconds = 2f;

		private static bool _isLoginAbApplied;

		private static string _meticaInitUserId;

		private static float _meticaInitStartedAt;

		private static MeticaInitResponse _meticaInitResponse;

		private static int _maxInitAnswer;

		private static bool _isMaxInitReported;

		private static string _sentSessionReason;

		private static bool _isLateSessionEventSent;

		private static string _sessionConfig;

		public static void OnBootStarted()
		{
		}

		public static void OnLoginAbTestsApplied()
		{
		}

		public static bool TryChooseMaxAtBoot()
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CRun_003Ed__18))]
		public static IEnumerator Run(RemoteConfigManager remoteConfigManager)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CReportMaxInit_003Ed__19))]
		private static IEnumerator ReportMaxInit()
		{
			return null;
		}

		private static StartResult DecideAndStart(RemoteConfigManager remoteConfigManager, string groupsSource, bool isTimedOut)
		{
			return default(StartResult);
		}

		private static (AdSdk, string, string) ChooseSdk(MeticaConfigData config, string groupsSource)
		{
			return default((AdSdk, string, string));
		}

		private static void StartMax()
		{
		}

		private static StartResult TryStartMetica(string apiKey, string appId, string userId)
		{
			return default(StartResult);
		}

		[IteratorStateMachine(typeof(_003CWatchMeticaInit_003Ed__24))]
		private static IEnumerator WatchMeticaInit(float timeoutSeconds)
		{
			return null;
		}

		private static void ApplyMeticaInitResponse(MeticaInitResponse response)
		{
		}

		private static float MeticaInitSeconds()
		{
			return 0f;
		}

		private static void SendSessionEvent(string reason, float initSeconds = -1f, string meticaGroup = "none", string sdk = null)
		{
		}

		private static void SendLateSessionEvent(string meticaGroup)
		{
		}

		private static void LogSessionEvent(string sdk, string reason, float initSeconds, string meticaGroup, string config)
		{
		}
	}
}
