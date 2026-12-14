using System;

namespace TidyRoom.Analytics
{
	public sealed class TidyRoomException : Exception
	{
		public override string StackTrace => null;

		public override string Message => null;

		public TidyRoomException(string logString, string stackTrace)
		{
		}
	}
}
