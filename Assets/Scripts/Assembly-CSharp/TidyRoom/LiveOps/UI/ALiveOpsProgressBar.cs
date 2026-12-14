using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Proto.TidyRoom.Backend;
using TMPro;
using TidyRoom.Core.Inventory;
using TidyRoom.Core.Managers;
using TidyRoom.Core.UI;
using TidyRoom.Core.UI.Common;
using TidyRoom.Core.UI.Tooltip;
using TidyRoom.LiveOps.Interface;
using TidyRoom.Scenes.Level.Managers;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.LiveOps.UI
{
	public abstract class ALiveOpsProgressBar<TManager, TStepData> : ALiveOpsIcon where TManager : ALiveOpsManager where TStepData : EventStep
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass64_0
		{
			public ALiveOpsProgressBar<TManager, TStepData> _003C_003E4__this;

			public ItemFactory itemFactory;

			public UIHitParticle particle;

			internal void _003CAnimateReward_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass65_0
		{
			public ALiveOpsProgressBar<TManager, TStepData> _003C_003E4__this;

			public int value;

			internal Vector2 _003CAnimateProgress_003Eb__0()
			{
				return default(Vector2);
			}

			internal void _003CAnimateProgress_003Eb__1(Vector2 x)
			{
			}

			internal int _003CAnimateProgress_003Eb__2()
			{
				return 0;
			}

			internal void _003CAnimateProgress_003Eb__3(int x)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CAddProgress_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ALiveOpsProgressBar<TManager, TStepData> _003C_003E4__this;

			public int amount;

			private TStepData[] _003Csteps_003E5__2;

			private bool _003CisFirstStep_003E5__3;

			private TStepData _003Cstep_003E5__4;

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
			public _003CAddProgress_003Ed__63(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CAnimateProgress_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ALiveOpsProgressBar<TManager, TStepData> _003C_003E4__this;

			public int start;

			public int total;

			public int target;

			public Ease ease;

			private _003C_003Ec__DisplayClass65_0 _003C_003E8__1;

			private Sequence _003Cseq_003E5__2;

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
			public _003CAnimateProgress_003Ed__65(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CAnimateReward_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ALiveOpsProgressBar<TManager, TStepData> _003C_003E4__this;

			private _003C_003Ec__DisplayClass64_0 _003C_003E8__1;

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
			public _003CAnimateReward_003Ed__64(int _003C_003E1__state)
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

		public SpriteRenderer ProgressBar;

		public TextMeshPro ProgressText;

		public GenericRewardView GenericRewardView;

		protected Vector3? GenericRewardViewDefaultScale;

		public CustomButton DescriptionButton;

		public TooltipView DescriptionTooltip;

		public CustomButton StageButton;

		public TooltipView StageTooltip;

		public CountdownTimer CountdownTimer;

		public Transform IconTransform;

		public SortingGroup SortingGroup;

		protected bool IsCompleted;

		protected bool IsActive;

		protected int CurrentProgress;

		protected int CurrentStage;

		protected int DeltaProgress;

		protected TStepData CurrentStepData;

		protected DateTime EndTime;

		protected float ProgressBarLength;

		protected TManager Manager;

		protected AudioManager AudioManager;

		protected InventoryManager InventoryManager;

		protected DialogManager DialogManager;

		protected float? ProgressBarDefaultSize;

		protected InventoryAssets Assets => null;

		protected abstract string LocalizationKeyPrefix { get; }

		protected abstract LiveOpsType LiveOpsType { get; }

		protected abstract int UnlockLevel { get; }

		protected abstract bool IsManagerActive { get; }

		public event Action OnClick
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

		protected abstract void SubscribeToManagerEvents();

		protected abstract void UnsubscribeFromManagerEvents();

		protected abstract bool TryGetManager(out TManager manager);

		protected abstract TStepData[] GetStepData();

		protected abstract TStepData GetCurrentStepData();

		protected abstract DateTime GetEndTime();

		protected abstract int GetCurrentProgress();

		protected abstract int GetCurrentStage();

		protected abstract int GetBeforeProgress();

		protected abstract int GetBeforeStage();

		protected abstract int GetDeltaProgress();

		protected abstract bool IsManagerFinished();

		protected abstract bool IsManagerEligible();

		protected abstract void ClaimStage(int amount);

		protected abstract void InvokeOnActivate();

		protected abstract void OnManagerNotEligible();

		public virtual float GetHeight()
		{
			return 0f;
		}

		protected virtual void Awake()
		{
		}

		protected virtual void Start()
		{
		}

		public virtual void OnBarClicked()
		{
		}

		public virtual void OnRewardClicked()
		{
		}

		protected void SetStage(int currentStage, int totalStageCount)
		{
		}

		public void SetupProgressBar()
		{
		}

		protected virtual void SetProgressBar(int amount, int total)
		{
		}

		protected virtual void SetupCountdownTimer()
		{
		}

		public void AddProgressInstantly(int amount)
		{
		}

		[IteratorStateMachine(typeof(ALiveOpsProgressBar<, >._003CAddProgress_003Ed__63))]
		public IEnumerator AddProgress(int amount)
		{
			return null;
		}

		[IteratorStateMachine(typeof(ALiveOpsProgressBar<, >._003CAnimateReward_003Ed__64))]
		protected virtual IEnumerator AnimateReward()
		{
			return null;
		}

		[IteratorStateMachine(typeof(ALiveOpsProgressBar<, >._003CAnimateProgress_003Ed__65))]
		protected IEnumerator AnimateProgress(int start, int target, int total, Ease ease = Ease.InOutQuad)
		{
			return null;
		}

		public Coroutine PlayAnimation()
		{
			return null;
		}

		protected void OnLiveOpsCleared()
		{
		}

		protected virtual void OnDestroy()
		{
		}
	}
}
