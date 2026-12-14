using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace TidyRoom.Core.Native.TrackingAuthorization
{
	public static class TrackingAuthorizationHelper
	{
		public enum AuthorizationStatus
		{
			NotDetermined = 0,
			Restricted = 1,
			Denied = 2,
			Authorized = 3
		}

		[CompilerGenerated]
		private sealed class _003CRequestTrackingAuthorizationRoutine_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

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
			public _003CRequestTrackingAuthorizationRoutine_003Ed__6(int _003C_003E1__state)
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

		public static string NullAdvertisingId;

		public static AuthorizationStatus GetAuthorizationStatus()
		{
			return default(AuthorizationStatus);
		}

		public static string GetAndroidAdvertiserId()
		{
			return null;
		}

		public static void RequestTrackingAuthorization(Action<AuthorizationStatus> callback = null)
		{
		}

		public static bool HasUserConsent()
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CRequestTrackingAuthorizationRoutine_003Ed__6))]
		public static IEnumerator RequestTrackingAuthorizationRoutine(Action<AuthorizationStatus> callback = null)
		{
			return null;
		}

		public static string GetAdvertisingId()
		{
			return null;
		}
	}
}
