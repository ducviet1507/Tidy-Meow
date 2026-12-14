using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using TidyRoom.Analytics;
using TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Home.Context;
using UnityEngine;

namespace TidyRoom.Core.Profile
{
	public class ProfileManager : IManagerUnit, IInitializableUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CConfirmNameChangeAsync_003Ed__57 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public ProfileManager _003C_003E4__this;

			public string userName;

			private int _003Ccost_003E5__2;

			private bool _003CisPaid_003E5__3;

			private string _003ColdUserName_003E5__4;

			private bool _003Csuccess_003E5__5;

			private CancellationTokenSource _003Ccts_003E5__6;

			private TaskAwaiter<bool> _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSaveAvatar_003Ed__48 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public ProfileManager _003C_003E4__this;

			public string avatarKey;

			private ProfileInfo _003Cinfo_003E5__2;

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

		public const string UsernameSelectedKey = "USERNAME_SELECTED";

		public const string TutorialKey = "PROFILE_TUTORIAL";

		private const int NameChangeTimeoutMs = 10000;

		private SaveManager _saveManager;

		private CommandManager _commandManager;

		private RemoteConfigManager _remoteConfigManager;

		private InventoryManager _inventoryManager;

		private AnalyticsManager _analyticsManager;

		private FlowManager _flowManager;

		private SceneChangeManager _sceneChangeManager;

		private DialogManager _dialogManager;

		private HomeSceneContext _homeSceneContext;

		private ProfileAssets _assets;

		public int Id => 0;

		public ProfileAvatarCollection AvatarCollection => null;

		public bool IsOffline => false;

		public bool HasName => false;

		public bool IsProfileTutorialActive { get; set; }

		public bool HasChosenAvatar => false;

		public string CurrentAvatarKey => null;

		public bool IsNextNameChangeFree => false;

		private bool IsTutorialShown => false;

		public static event Action OnProfileUpdated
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

		public ProfileInfo GetProfileInfo()
		{
			return null;
		}

		private void SaveProfileInfo(ProfileInfo info)
		{
		}

		public Sprite GetAvatarSprite(string key)
		{
			return null;
		}

		public Sprite GetCurrentAvatarSprite()
		{
			return null;
		}

		public string GetDefaultAvatarKey()
		{
			return null;
		}

		public string GetDefaultAvatarKey(string identity)
		{
			return null;
		}

		public Sprite GetAvatarSpriteForUser(long userId, string userName, string avatarKey = null)
		{
			return null;
		}

		private static uint StableHash(string value)
		{
			return 0u;
		}

		public void OpenProfile()
		{
		}

		private void ShowEditProfile(bool isTutorial)
		{
		}

		public void OpenChangeName()
		{
		}

		public void OpenAreYouSure(string userName)
		{
		}

		private void ShowNameChangeSuccess()
		{
		}

		[AsyncStateMachine(typeof(_003CSaveAvatar_003Ed__48))]
		public Task<bool> SaveAvatar(string avatarKey)
		{
			return null;
		}

		public int GetNameChangeCount()
		{
			return 0;
		}

		public ProfileConfigData GetConfig()
		{
			return null;
		}

		public int GetNameChangeCost()
		{
			return 0;
		}

		public bool IsCurrentName(string userName)
		{
			return false;
		}

		public bool IsNameValid(string text, out string errorMessage)
		{
			errorMessage = null;
			return false;
		}

		public bool TryStartNameChange(string userName)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CConfirmNameChangeAsync_003Ed__57))]
		public Task<bool> ConfirmNameChangeAsync(string userName)
		{
			return null;
		}

		public void MarkTutorialShown()
		{
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		private void ShowToast(string message)
		{
		}

		public void LogNameEnter(string userName, ProfileNameSource source)
		{
		}

		private void LogNameChange(string oldUserName, string newUserName, int value)
		{
		}

		private void LogEvent(AdjustEventName eventName, Dictionary<string, object> eventParams)
		{
		}

		public static void NotifyProfileUpdated()
		{
		}
	}
}
