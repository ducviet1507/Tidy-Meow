using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend;
using TidyRoom.Core.Managers;

namespace TidyRoom.Marketing
{
	public static class InterstitialCpmTracker
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPush_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CommandManager commandManager;

			public MarketingData marketing;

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

		public const string WindowInitial = "initial";

		public const string WindowLast = "last";

		public const string WindowLastDays = "last_days";

		public const string WindowTotal = "total";

		public static void RecordSample(double cpm, ConfigData config)
		{
		}

		public static void SeedInitialFromSyncedCpm(long syncedCpm)
		{
		}

		public static bool TryComputeRoundedCpm(ConfigData config, out long roundedCpm)
		{
			roundedCpm = default(long);
			return false;
		}

		public static void PushIfChanged(long roundedCpm, CommandManager commandManager)
		{
		}

		public static long PreserveExistingCpm()
		{
			return 0L;
		}

		[AsyncStateMachine(typeof(_003CPush_003Ed__9))]
		private static Task Push(MarketingData marketing, CommandManager commandManager)
		{
			return null;
		}

		private static InterstitialCpmHistory Load()
		{
			return null;
		}

		private static string ResolveWindow(string window)
		{
			return null;
		}

		private static double? LastRecordedCpm(InterstitialCpmHistory history)
		{
			return null;
		}

		private static double? AverageRecent(InterstitialCpmHistory history, int days)
		{
			return null;
		}

		private static void Prune(InterstitialCpmHistory history, int days, long nowUnixSeconds)
		{
		}

		private static long ToUnixSeconds(DateTime time)
		{
			return 0L;
		}
	}
}
