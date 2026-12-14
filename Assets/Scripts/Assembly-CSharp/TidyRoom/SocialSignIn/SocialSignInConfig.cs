namespace TidyRoom.SocialSignIn
{
	public static class SocialSignInConfig
	{
		public const string GoogleWebClientIdDev = "1032477485981-97bt2f2s7ajvc1v6s1c698lriiv0tc84.apps.googleusercontent.com";

		public const string GoogleWebClientIdProd = "84610642332-45sbdu8f295umjdhi91m1p8rfach50ck.apps.googleusercontent.com";

		public const string GoogleIosClientIdDev = "1032477485981-e2t2d3b09h8d5om8egnicok3g8g4aru6.apps.googleusercontent.com";

		public const string GoogleIosClientIdProd = "84610642332-lqbvb3bvq2v9ct8jjlq5j3u1bcf3r4vo.apps.googleusercontent.com";

		public static readonly bool AppleSignInEnabled;

		public static string GoogleWebClientId => null;

		public static string GoogleIosClientId => null;

		public static bool AnyProviderAvailable()
		{
			return false;
		}

		public static bool IsProviderAvailable(SocialSignInType type)
		{
			return false;
		}
	}
}
