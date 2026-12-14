namespace TidyRoom.SocialSignIn
{
	public readonly struct SignInNonce
	{
		public readonly string Raw;

		public readonly string Hashed;

		private SignInNonce(string raw, string hashed)
		{
			Raw = null;
			Hashed = null;
		}

		public static SignInNonce Create()
		{
			return default(SignInNonce);
		}

		private static string ToHex(byte[] bytes)
		{
			return null;
		}
	}
}
