using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Google.Protobuf;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend.Command;
using UnityEngine;

namespace TidyRoom.Backend
{
	public class RequestSender
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass12_0<TRequest, TResponse> where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			public int commandId;

			public BackendCommand<TRequest, TResponse> command;

			internal bool _003CTryRetryRequest_003Eb__0(RequestRetryInfo r)
			{
				return false;
			}

			internal bool _003CTryRetryRequest_003Eb__1(RequestRetryInfo r)
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSendRequest_003Ed__9<TRequest, TResponse> : IAsyncStateMachine where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResponse> _003C_003Et__builder;

			public RequestSender _003C_003E4__this;

			public BackendCommand<TRequest, TResponse> command;

			public int commandId;

			public CancellationToken cancellationToken;

			private CancellationTokenSource _003CtimeoutCts_003E5__2;

			private CancellationTokenSource _003ClinkedCts_003E5__3;

			private bool _003Csent_003E5__4;

			private string _003Cos_003E5__5;

			private string _003CdetailedOs_003E5__6;

			private string _003Cmodel_003E5__7;

			private string _003Cversion_003E5__8;

			private HttpResponseMessage _003ChttpResponse_003E5__9;

			private MainThreadAwaitable _003C_003Eu__1;

			private BackgroundThreadAwaitable _003C_003Eu__2;

			private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__3;

			private TaskAwaiter<byte[]> _003C_003Eu__4;

			private TaskAwaiter<string> _003C_003Eu__5;

			private TaskAwaiter<TResponse> _003C_003Eu__6;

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
		private struct _003CTryRetryRequest_003Ed__12<TRequest, TResponse> : IAsyncStateMachine where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResponse> _003C_003Et__builder;

			public int commandId;

			public BackendCommand<TRequest, TResponse> command;

			private _003C_003Ec__DisplayClass12_0<TRequest, TResponse> _003C_003E8__1;

			public RequestSender _003C_003E4__this;

			private MainThreadAwaitable _003C_003Eu__1;

			private TaskAwaiter<TResponse> _003C_003Eu__2;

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

		private const int MaxRetryCount = 3;

		private const int HttpClientTimeoutCeilingSeconds = 31;

		private readonly HttpClient _httpClient;

		private const string BaseUrl = "https://tidy-room.prod.circlegames.net";

		private bool _requestSenderDisabled;

		private readonly List<RequestRetryInfo> _requestsToRetry;

		private readonly CancellationTokenSource _clearedCts;

		public void Clear()
		{
		}

		[AsyncStateMachine(typeof(_003CSendRequest_003Ed__9<, >))]
		public Task<TResponse> SendRequest<TRequest, TResponse>(BackendCommand<TRequest, TResponse> command, int commandId, CancellationToken cancellationToken) where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			return null;
		}

		private bool DropAnswerIfCleared<TRequest, TResponse>(BackendCommand<TRequest, TResponse> command, int commandId) where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			return false;
		}

		public void SetToken(string token)
		{
		}

		[AsyncStateMachine(typeof(_003CTryRetryRequest_003Ed__12<, >))]
		private Task<TResponse> TryRetryRequest<TRequest, TResponse>(BackendCommand<TRequest, TResponse> command, int commandId) where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			return null;
		}

		private static bool IsConnectionFailure(Exception e)
		{
			return false;
		}

		private static CancellationTokenSource CreateTimeoutSource(TimeSpan timeout)
		{
			return null;
		}

		private void RemoveRetryRequestAfterSuccess<TRequest, TResponse>(BackendCommand<TRequest, TResponse> command, int commandId) where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
		}

		private void Log(string message, RequestAction action, int commandId, string additionalInfo = null)
		{
		}

		private void LogWarning(string message, RequestAction action, int commandId, string additionalInfo = null)
		{
		}

		private void LogError(string message, RequestAction action, int commandId, string additionalInfo = null, bool checkAction = true)
		{
		}
	}
}
