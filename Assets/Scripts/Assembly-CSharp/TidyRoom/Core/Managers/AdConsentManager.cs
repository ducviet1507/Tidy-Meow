using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TidyRoom.Core.Units;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class AdConsentManager : IManagerUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CApplyConsentOnMainThread_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AdConsentManager _003C_003E4__this;

			private MainThreadAwaitable _003C_003Eu__1;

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

		private const string GdprAppliesKey = "IABTCF_gdprApplies";

		private const string PurposeConsentsKey = "IABTCF_PurposeConsents";

		private const string TcStringKey = "IABTCF_TCString";

		public int Id => 0;

		public static bool CanRequestAds => false;

		public static bool IsPrivacyOptionsRequired => false;

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void GatherConsent(Action<string> onComplete)
		{
		}

		public void ShowPrivacyOptionsForm(Action<string> onComplete)
		{
		}

		public void ClearConsentState()
		{
		}

		public AdConsentState ApplyConsent()
		{
			return default(AdConsentState);
		}

		[AsyncStateMachine(typeof(_003CApplyConsentOnMainThread_003Ed__15))]
		public void ApplyConsentOnMainThread()
		{
		}

		public static AdConsentState ReadConsentState()
		{
			return default(AdConsentState);
		}

		private void LogConsentDetails()
		{
		}

		private static int ReadInt(string key)
		{
			return 0;
		}

		private static string ReadString(string key)
		{
			return null;
		}

		private static AndroidJavaObject GetDefaultSharedPreferences()
		{
			return null;
		}
	}
}
