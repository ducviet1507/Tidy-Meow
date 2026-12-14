using System;

namespace TidyRoom.SocialSignIn.Native
{
	public static class AppleSignInHelper
	{
		private const string LogTag = "[AppleSignInHelper]";

		public const string CanceledErrorCode = "1001";

		private static Action<string, string> _onSuccess;

		private static Action<string, string> _onError;

		public static void SignIn(string hashedNonce, Action<string, string> onSuccess, Action<string, string> onError)
		{
		}
	}
}
