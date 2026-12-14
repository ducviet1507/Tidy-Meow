using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Google.Protobuf;
using Proto.TidyRoom.Backend;
using TidyRoom.Analytics;
using TidyRoom.Backend;
using TidyRoom.Backend.Command;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.SocialSignIn.UI;

namespace TidyRoom.SocialSignIn
{
	public class SocialSignInManager : IManagerUnit, IInitializableUnit
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass38_0
		{
			public SocialSignInType type;

			public long oldUserId;

			internal void _003COnCredentialReceived_003Eb__2(SocialSignInManager manager)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass38_1
		{
			public SocialSignInRequest request;

			public string result;

			public _003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals1;

			internal BackendCommand<SocialSignInRequest, SocialSignInResponse> _003COnCredentialReceived_003Eb__1()
			{
				return null;
			}

			internal void _003COnCredentialReceived_003Eb__0(SocialSignInManager manager)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass39_0
		{
			public SocialSignInType type;

			public long oldUserId;

			internal void _003CSignOutWith_003Eb__2(SocialSignInManager manager)
			{
			}

			internal void _003CSignOutWith_003Eb__0(SocialSignInManager manager)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass39_1
		{
			public SocialSignOutRequest request;

			public _003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals1;

			internal BackendCommand<SocialSignOutRequest, SocialSignOutResponse> _003CSignOutWith_003Eb__1()
			{
				return null;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnCredentialReceived_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SocialSignInCredential credential;

			public SocialSignInManager _003C_003E4__this;

			private _003C_003Ec__DisplayClass38_1 _003C_003E8__1;

			private _003C_003Ec__DisplayClass38_0 _003C_003E8__2;

			private TaskAwaiter<(SocialSignInResponse response, bool sessionEnded)> _003C_003Eu__1;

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
		private struct _003CSendAccountChange_003Ed__40<TRequest, TResponse> : IAsyncStateMachine where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<(TResponse response, bool sessionEnded)> _003C_003Et__builder;

			public Func<BackendCommand<TRequest, TResponse>> createCommand;

			public SocialSignInManager _003C_003E4__this;

			public Action<SocialSignInManager> afterRecoveredSwitch;

			private bool _003CanswerLost_003E5__2;

			private int _003Cattempt_003E5__3;

			private BackendCommand<TRequest, TResponse> _003Ccommand_003E5__4;

			private TaskAwaiter<TResponse> _003C_003Eu__1;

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
		private struct _003CSignOutWith_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SocialSignInType type;

			public SocialSignInManager _003C_003E4__this;

			private _003C_003Ec__DisplayClass39_1 _003C_003E8__1;

			private _003C_003Ec__DisplayClass39_0 _003C_003E8__2;

			private TaskAwaiter<(SocialSignOutResponse response, bool sessionEnded)> _003C_003Eu__1;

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

		private const string LogTag = "[SocialSignInManager]";

		private const string AssetsResourcePath = "SocialSignInDialogAssets";

		private static Action<SocialSignInManager> _afterRestart;

		private SaveManager _saveManager;

		private CommandManager _commandManager;

		private AnalyticsManager _analyticsManager;

		private DialogManager _dialogManager;

		private FlowManager _flowManager;

		private RemoteConfigManager _remoteConfigManager;

		private SocialSignInDialogAssets _assets;

		private const float BusyTimeoutSeconds = 120f;

		private float? _busySince;

		private bool _cleared;

		public int Id => 0;

		private bool IsBusy => false;

		public bool IsActive => false;

		public bool IsOffered => false;

		public event Action OnSocialSignInDataChanged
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

		public event Action OnSignInSucceeded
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

		public void Initialize()
		{
		}

		private void RunAfterRestartIfLoggedIn()
		{
		}

		public bool IsSignedInWith(SocialSignInType type)
		{
			return false;
		}

		public int ConnectedSocialAccountCount()
		{
			return 0;
		}

		public bool ShowNoNetworkDialogIfOffline()
		{
			return false;
		}

		public void SignInWith(SocialSignInType type)
		{
		}

		private void StartProviderSignIn(SocialSignInType type, SignInNonce nonce)
		{
		}

		public void OnProviderError(SocialSignInType type, string code, string message)
		{
		}

		private static bool IsUserCancellation(string code)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COnCredentialReceived_003Ed__38))]
		private void OnCredentialReceived(SocialSignInCredential credential)
		{
		}

		[AsyncStateMachine(typeof(_003CSignOutWith_003Ed__39))]
		public void SignOutWith(SocialSignInType type)
		{
		}

		[AsyncStateMachine(typeof(_003CSendAccountChange_003Ed__40<, >))]
		private Task<(TResponse, bool)> SendAccountChange<TRequest, TResponse>(Func<BackendCommand<TRequest, TResponse>> createCommand, Action<SocialSignInManager> afterRecoveredSwitch) where TRequest : IMessage<TRequest> where TResponse : class, IMessage, new()
		{
			return null;
		}

		public void ForgetLinksLocally()
		{
		}

		public void DebugWipeAndRestart(SocialSignInType type)
		{
		}

		private static void WipeAndRestart(Action<SocialSignInManager> afterRestart)
		{
		}

		public void SetLinkedLocally(SocialSignInType type, bool linked)
		{
		}

		private static SocialProvider ToProto(SocialSignInType type)
		{
			return default(SocialProvider);
		}

		private void ShowAfterHomeLoaded(Action<Action> show)
		{
		}

		public void ShowSaveProgressDialog()
		{
		}

		public void ShowAreYouSureDialog(SocialSignInType type)
		{
		}

		public void ShowFailedDialog(SocialSignInType type, Action onClose = null)
		{
		}

		public void ShowSuccessDialog(SocialSignInType type, Action onClose = null)
		{
		}

		public void ShowSignOutSuccessDialog(SocialSignInType type, Action onClose = null)
		{
		}

		public void ShowSignOutFailedDialog(SocialSignInType type, Action onClose = null)
		{
		}

		private static void ShowDialog<T>(T asset, SocialSignInType type, Action onClose) where T : SocialSignInCommonDialog
		{
		}
	}
}
