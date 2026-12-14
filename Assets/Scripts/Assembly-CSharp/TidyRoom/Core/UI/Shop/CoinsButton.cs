using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI.Common;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;

namespace TidyRoom.Core.UI.Shop
{
	public class CoinsButton : CustomButton
	{
		[CompilerGenerated]
		private sealed class _003CBufferedCoinsCoroutine_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CoinsButton _003C_003E4__this;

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
			public _003CBufferedCoinsCoroutine_003Ed__21(int _003C_003E1__state)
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

		private SaveManager _saveManager;

		private InventoryManager _inventoryManager;

		private SceneChangeManager _sceneChangeManager;

		private ItemFactory _itemFactory;

		private DialogManager _dialogManager;

		public Coroutine BufferCoroutine;

		public int BufferedCoinsCount;

		private int _registeredBufferCoinsCount;

		private int _targetCoinsCount;

		private int _shownCoinsCount;

		public SpriteRenderer CoinIcon;

		public Transform PlusBadge;

		public TextMeshPro Text;

		[SerializeField]
		private bool ForcePopUp;

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void IncreaseBufferedCoins(int amount)
		{
		}

		public void DecreaseBufferedCoins(int amount)
		{
		}

		public void ClearBufferedCoins()
		{
		}

		public void StartBufferedCoinsCoroutine(int addAmount)
		{
		}

		public void StopBufferedCoinsCoroutine()
		{
		}

		[IteratorStateMachine(typeof(_003CBufferedCoinsCoroutine_003Ed__21))]
		public IEnumerator BufferedCoinsCoroutine()
		{
			return null;
		}

		public void ResetRegisteredBufferCoinsCount()
		{
		}

		public void UpdateCoinsText()
		{
		}

		public void OnButtonClick()
		{
		}

		public void PlayHitAnimation()
		{
		}
	}
}
