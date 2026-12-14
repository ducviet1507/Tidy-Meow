using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

namespace TidyRoom.Core.Utils
{
	public static class UnusedAssetUnloader
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRun_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public string reason;

			private int _003CstartFrame_003E5__2;

			private Stopwatch _003Cstopwatch_003E5__3;

			private Awaitable.Awaiter _003C_003Eu__1;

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

		private const string LogTag = "[UnusedAssetUnloader]";

		private const string LowMemoryKey = "low_memory_warnings";

		private const float ResumeQuietSeconds = 1f;

		private static Task _running;

		private static int _lowMemoryCount;

		private static float _focusedAt;

		public static void ListenForLowMemory()
		{
		}

		private static void OnLowMemory()
		{
		}

		private static void OnFocusChanged(bool hasFocus)
		{
		}

		public static Task Unload(string reason)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRun_003Ed__10))]
		private static Task Run(string reason)
		{
			return null;
		}
	}
}
