using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Home
{
	public class HomePage : BasePage
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnPlayButtonClicked_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HomePage _003C_003E4__this;

			private int _003CnextLevel_003E5__2;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter<RoomArtManager.LevelArtResult> _003C_003Eu__2;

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

		private SceneChangeManager _sceneChangeManager;

		private LevelManager _levelManager;

		private SaveManager _saveManager;

		private RemoteConfigManager _remoteConfigManager;

		private DialogManager _dialogManager;

		private LevelDownloadManager _levelDownloadManager;

		private RoomArtManager _roomArtManager;

		private const float LevelReleaseWaitSeconds = 4f;

		private const float LevelStartArtWaitSeconds = 10f;

		private bool _isWaitingForLevelRelease;

		[Header("Level release wait text")]
		[SerializeField]
		private Vector3 levelReleaseWaitTextOffset;

		[SerializeField]
		private float levelReleaseWaitTextDuration;

		private void Awake()
		{
		}

		[AsyncStateMachine(typeof(_003COnPlayButtonClicked_003Ed__13))]
		public void OnPlayButtonClicked()
		{
		}

		private static bool IsHomeUp()
		{
			return false;
		}

		private void ShowLevelReleaseOfflineDialog()
		{
		}

		private void ShowNextLevelsDialog(bool isInstant = false)
		{
		}

		public void PlayCurrentLevel()
		{
		}
	}
}
