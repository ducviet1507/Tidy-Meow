using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend;
using TidyRoom.Core.Database;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Profile;
using TidyRoom.Core.UI.Common.EnterName;
using TidyRoom.Core.UI.Leaderboard;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Leaderboard
{
	public class LeaderboardPage : BasePage
	{
		[CompilerGenerated]
		private sealed class _003CCheckLeaderboardReady_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LeaderboardPage _003C_003E4__this;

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
			public _003CCheckLeaderboardReady_003Ed__36(int _003C_003E1__state)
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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGetLeaderboardRecordList_003Ed__37 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LeaderboardPage _003C_003E4__this;

			private Task<GetLeaderboardResponse> _003CglobalLeaderboardResponseTask_003E5__2;

			private Task<GetLeaderboardResponse> _003ClocalLeaderboardResponseTask_003E5__3;

			private TaskAwaiter<GetLeaderboardResponse[]> _003C_003Eu__1;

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

		[SerializeField]
		private SpriteRenderer background;

		[SerializeField]
		private SpriteRenderer backgroundStars;

		[SerializeField]
		private SpriteRenderer headerBase;

		[SerializeField]
		private GameObject noInternetConnectionPanel;

		[SerializeField]
		private SpriteRenderer backgroundSpriteRenderer;

		[SerializeField]
		private SpriteRenderer backgroundPatternSpriteRenderer;

		[SerializeField]
		private SpriteRenderer headerSpriteRenderer;

		[SerializeField]
		private SpriteRenderer tabBackgroundSpriteRenderer;

		[SerializeField]
		private SpriteRenderer tabBottomSpriteRenderer;

		[SerializeField]
		protected BoxCollider headerCollider;

		[SerializeField]
		private GameObject loadingIcon;

		[Space(10f)]
		[SerializeField]
		private NameInputController enterNamePopUp;

		[SerializeField]
		private GameObject[] regionButtons;

		[Space(10f)]
		[SerializeField]
		private LeaderboardEntry defaultLeaderboardEntryPrefab;

		[SerializeField]
		private LeaderboardEntry selfLeaderboardEntryPrefab;

		[SerializeField]
		private LeaderboardEntry overlayLeaderboardEntryPrefab;

		[SerializeField]
		private GameObject globalLeaderboardButtonActiveParent;

		[SerializeField]
		private GameObject localLeaderboardButtonActiveParent;

		[SerializeField]
		private GameObject globalLeaderboardButtonInactiveParent;

		[SerializeField]
		private GameObject localLeaderboardButtonInactiveParent;

		[SerializeField]
		private LeaderboardPageScrollArea globalLeaderboardScrollArea;

		[SerializeField]
		private LeaderboardPageScrollArea localLeaderboardScrollArea;

		[SerializeField]
		private Transform scrollButtonsContainer;

		[SerializeField]
		private Canvas enterNameCanvas;

		private LeaderboardType _currentLeaderboardType;

		private SaveManager _saveManager;

		private DatabaseService _databaseService;

		private CommandManager _commandManager;

		private ProfileManager _profileManager;

		private List<LeaderboardRecord> _globalLeaderboardRecordList;

		private List<LeaderboardRecord> _localLeaderboardRecordList;

		private bool _isLeaderboardsReady;

		private void Start()
		{
		}

		private void Initialize()
		{
		}

		private void OnNameEntered()
		{
		}

		private void InitializeLeaderboards()
		{
		}

		[IteratorStateMachine(typeof(_003CCheckLeaderboardReady_003Ed__36))]
		private IEnumerator CheckLeaderboardReady()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetLeaderboardRecordList_003Ed__37))]
		private void GetLeaderboardRecordList()
		{
		}

		public void ShowGlobalLeaderboard()
		{
		}

		public void ShowLocalLeaderboard()
		{
		}

		public void OnTopButtonClicked()
		{
		}

		public void OnBottomButtonClicked()
		{
		}

		private void UpdateLeaderboard()
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		private void ResizeElements(Vector2 cameraSize)
		{
		}
	}
}
