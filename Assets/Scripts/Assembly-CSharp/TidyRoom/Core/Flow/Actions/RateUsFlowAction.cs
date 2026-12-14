using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Google.Play.Common;
using Google.Play.Review;
using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Home.Managers;
using UnityEngine;

namespace TidyRoom.Core.Flow.Actions
{
	public class RateUsFlowAction : FlowAction
	{
		[CompilerGenerated]
		private sealed class _003CRequestReviewInfo_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RateUsFlowAction _003C_003E4__this;

			private PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> _003CrequestFlowOperation_003E5__2;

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
			public _003CRequestReviewInfo_003Ed__18(int _003C_003E1__state)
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
		private sealed class _003CRequestStoreReviewRoutine_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RateUsFlowAction _003C_003E4__this;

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
			public _003CRequestStoreReviewRoutine_003Ed__16(int _003C_003E1__state)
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
		private sealed class _003CWaitForReview_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RateUsFlowAction _003C_003E4__this;

			private PlayAsyncOperation<VoidResult, ReviewErrorCode> _003ClaunchFlowOperation_003E5__2;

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
			public _003CWaitForReview_003Ed__17(int _003C_003E1__state)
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

		private readonly HomeInputManager _homeInputManager;

		private readonly SaveManager _saveManager;

		private readonly RemoteConfigManager _remoteConfigManager;

		private readonly AnalyticsManager _analyticsManager;

		private bool _shownSuccessfully;

		private Coroutine _reviewPopUpRoutine;

		private PlayReviewInfo _playReviewInfo;

		private ReviewManager _reviewManager;

		public override GameSceneType SceneType => default(GameSceneType);

		public override bool AllowMultiple => false;

		public override int Type => 0;

		public override void Execute()
		{
		}

		[IteratorStateMachine(typeof(_003CRequestStoreReviewRoutine_003Ed__16))]
		private IEnumerator RequestStoreReviewRoutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWaitForReview_003Ed__17))]
		private IEnumerator WaitForReview()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CRequestReviewInfo_003Ed__18))]
		private IEnumerator RequestReviewInfo()
		{
			return null;
		}

		public override void Kill()
		{
		}

		public override void Complete()
		{
		}
	}
}
