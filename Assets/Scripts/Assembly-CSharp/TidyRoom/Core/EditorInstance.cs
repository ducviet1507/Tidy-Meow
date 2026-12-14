namespace TidyRoom.Core
{
	public static class EditorInstance
	{
		public const string EnvironmentVariable = "TIDYROOM_INSTANCE";

		public static readonly string Id;

		public static readonly string DataPath;

		static EditorInstance()
		{
		}
	}
}
