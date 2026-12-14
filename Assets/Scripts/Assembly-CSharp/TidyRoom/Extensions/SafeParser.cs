namespace TidyRoom.Extensions
{
	public static class SafeParser
	{
		public static bool TryParse<T>(string input, out T result)
		{
			result = default(T);
			return false;
		}
	}
}
