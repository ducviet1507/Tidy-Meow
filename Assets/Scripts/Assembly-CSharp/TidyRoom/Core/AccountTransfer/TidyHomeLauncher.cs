using System.Collections.Generic;
using UnityEngine;

namespace TidyRoom.Core.AccountTransfer
{
	public static class TidyHomeLauncher
	{
		public enum Result
		{
			TransferActivity = 0,
			LaunchedWithoutCode = 1,
			SignerRefused = 2,
			StoreWithReferrer = 3,
			StorePage = 4,
			EditorOnly = 5
		}

		private const string LogTag = "[TidyHomeLauncher]";

		public const string Package = "com.CircleGames.TidyHome";

		private const string TransferAction = "com.CircleGames.TidyHome.action.ACCOUNT_TRANSFER";

		private const string TransferCodeExtra = "com.CircleGames.TidyHome.extra.TRANSFER_CODE";

		private const string ReferrerKey = "tidyroom_transfer_code";

		public const string PlayStorePackage = "com.android.vending";

		private const int FlagActivityNewTask = 268435456;

		private const int SignatureMatch = 0;

		private const int CertInputSha256 = 1;

		public static string StorePageUrl => null;

		public static bool CarriesCode(Result result)
		{
			return false;
		}

		public static Result OpenWithCode(string code, IReadOnlyList<string> allowedCertSha256)
		{
			return default(Result);
		}

		public static Result Open()
		{
			return default(Result);
		}

		private static bool IsAllowedSigner(AndroidJavaObject activity, IReadOnlyList<string> allowedCertSha256)
		{
			return false;
		}

		private static sbyte[] ParseSha256(string hex)
		{
			return null;
		}

		private static string JavaExceptionClass(AndroidJavaException e)
		{
			return null;
		}

		private static AndroidJavaObject CurrentActivity()
		{
			return null;
		}

		private static void Chain(AndroidJavaObject intent, string method, params object[] args)
		{
		}

		private static bool TryStart(AndroidJavaObject activity, AndroidJavaObject intent)
		{
			return false;
		}

		private static bool TryStartLauncher(AndroidJavaObject activity)
		{
			return false;
		}

		private static bool TryStartStore(AndroidJavaObject activity, string url)
		{
			return false;
		}
	}
}
