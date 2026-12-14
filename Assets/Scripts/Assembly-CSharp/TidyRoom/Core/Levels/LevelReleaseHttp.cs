using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace TidyRoom.Core.Levels
{
	public static class LevelReleaseHttp
	{
		public class Result
		{
			public byte[] Data;

			public string Error;

			public bool IsConnectionError;

			public bool IsRefused;

			public bool IsTemporary;

			public bool Succeeded => false;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_0
		{
			public Func<byte[], string> validate;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass4_0
		{
			public TaskCompletionSource<bool> done;

			public UnityWebRequest request;

			internal void _003CGetOnceAsync_003Eb__0(AsyncOperation _)
			{
			}

			internal void _003CGetOnceAsync_003Eb__1()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGetAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Result> _003C_003Et__builder;

			public Func<byte[], string> validate;

			public CancellationToken cancellation;

			public string url;

			public long maxBytes;

			public int timeoutSeconds;

			private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

			public bool validateOnWorker;

			private Result _003Cresult_003E5__2;

			private int _003Cattempt_003E5__3;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<Result> _003C_003Eu__2;

			private TaskAwaiter<string> _003C_003Eu__3;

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
		private struct _003CGetOnceAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Result> _003C_003Et__builder;

			public string url;

			public int timeoutSeconds;

			public CancellationToken cancellation;

			private _003C_003Ec__DisplayClass4_0 _003C_003E8__1;

			public long maxBytes;

			private CancellationTokenRegistration _003C_003E7__wrap1;

			private TaskAwaiter<bool> _003C_003Eu__1;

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

		public const int TimeoutSeconds = 10;

		private static readonly int[] RetryDelaysMs;

		[AsyncStateMachine(typeof(_003CGetAsync_003Ed__3))]
		public static Task<Result> GetAsync(string url, long maxBytes, Func<byte[], string> validate, CancellationToken cancellation, int timeoutSeconds = 10, bool validateOnWorker = false)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetOnceAsync_003Ed__4))]
		private static Task<Result> GetOnceAsync(string url, long maxBytes, int timeoutSeconds, CancellationToken cancellation)
		{
			return null;
		}
	}
}
