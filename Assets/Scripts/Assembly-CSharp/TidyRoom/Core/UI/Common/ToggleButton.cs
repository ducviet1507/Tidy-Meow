using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TidyRoom.Core.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace TidyRoom.Core.UI.Common
{
	public class ToggleButton : MonoBehaviour
	{
		private enum EInteractionType
		{
			MouseDown = 0,
			MouseUp = 1
		}

		[CompilerGenerated]
		private sealed class _003CInteraction_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ToggleButton _003C_003E4__this;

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
			public _003CInteraction_003Ed__28(int _003C_003E1__state)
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

		[Header("References")]
		[SerializeField]
		private Transform movableTransform;

		[SerializeField]
		public Collider interactionCollider;

		[Header("Callbacks")]
		public UnityEvent onClick;

		[Header("Custom Settings")]
		[SerializeField]
		protected bool isInteractable;

		private int _disabled;

		[SerializeField]
		private Vector2 offPosition;

		[SerializeField]
		private Vector2 onPosition;

		[SerializeField]
		private EInteractionType interactionType;

		[SerializeField]
		private bool isAnimated;

		[SerializeField]
		private float animationSpeed;

		[SerializeField]
		protected bool silentButton;

		[SerializeField]
		private bool isOn;

		internal Coroutine InteractionCoroutine;

		protected AudioManager _audioManager;

		private Tween moveTween;

		public bool IsOn
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Tween MoveTween
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsInteractable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected virtual void Awake()
		{
		}

		private void OnMouseDown()
		{
		}

		private void OnMouseUp()
		{
		}

		[IteratorStateMachine(typeof(_003CInteraction_003Ed__28))]
		protected virtual IEnumerator Interaction()
		{
			return null;
		}

		protected virtual void MoveToggle(bool? forceMove = null)
		{
		}

		protected virtual void UpdateState(bool state)
		{
		}

		public void SetInteractable(bool interactable)
		{
		}

		public void Reset()
		{
		}

		public void EnableButton()
		{
		}

		public void DisableButton()
		{
		}
	}
}
