using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.UI.Common.Scroll;
using UnityEngine;

namespace TidyRoom.Core.Profile.UI
{
	public class EditProfileDialog : BaseDialog
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnSaveClicked_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public EditProfileDialog _003C_003E4__this;

			private bool _003Csuccess_003E5__2;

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

		[Header("Profile References")]
		[SerializeField]
		private CustomButton closeButton;

		[SerializeField]
		private CustomButton changeNameButton;

		[SerializeField]
		private CustomButton saveButton;

		[SerializeField]
		private TextMeshPro nameText;

		[SerializeField]
		private SpriteRenderer selectedAvatarRenderer;

		[Header("Avatar Grid")]
		[SerializeField]
		private VerticalScrollArea avatarScrollArea;

		[SerializeField]
		private EditProfileAvatarItem avatarItemPrefab;

		[SerializeField]
		private int columns;

		[SerializeField]
		private Vector2 cellSpacing;

		private ProfileManager _profileManager;

		private SaveManager _saveManager;

		private readonly List<EditProfileAvatarItem> _items;

		private string _selectedAvatarKey;

		private bool _gridBuilt;

		private ProfileManager ProfileManager => null;

		private SaveManager SaveManager => null;

		protected override void Awake()
		{
		}

		public void Initialize(bool isTutorial)
		{
		}

		public override void Close()
		{
		}

		public void OnChangeNameClicked()
		{
		}

		[AsyncStateMachine(typeof(_003COnSaveClicked_003Ed__22))]
		public void OnSaveClicked()
		{
		}

		private void BuildGrid()
		{
		}

		private void OnAvatarSelected(string avatarKey)
		{
		}

		private void RefreshSelection()
		{
		}

		private void RefreshName()
		{
		}

		private void OnProfileUpdated()
		{
		}
	}
}
