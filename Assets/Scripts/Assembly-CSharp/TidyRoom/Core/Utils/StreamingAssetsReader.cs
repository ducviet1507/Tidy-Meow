using System;
using UnityEngine.Networking;

namespace TidyRoom.Core.Utils
{
	public static class StreamingAssetsReader
	{
		private const string LogTag = "[StreamingAssetsReader]";

		private const float TimeoutSeconds = 10f;

		public static string ReadAllText(string relativePath)
		{
			return null;
		}

		public static byte[] ReadAllBytes(string relativePath)
		{
			return null;
		}

		private static T Read<T>(string relativePath, Func<string, T> readFile, Func<DownloadHandler, T> extract) where T : class
		{
			return null;
		}

		private static T ReadFile<T>(string relativePath, string path, Func<string, T> readFile) where T : class
		{
			return null;
		}

		private static T ReadWithWebRequest<T>(string relativePath, string uri, Func<DownloadHandler, T> extract) where T : class
		{
			return null;
		}
	}
}
