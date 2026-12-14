using System.Collections.Concurrent;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Newtonsoft.Json;
using TidyRoom.Core.Managers;
using UnityEngine;

namespace TidyRoom.Core
{
	public static class GameLogger
	{
		private sealed class LogContext
		{
			public static readonly LogContext Empty;

			public readonly string Scene;

			public readonly int? Level;

			public readonly int? Try;

			public LogContext(string scene, int? level, int? tryCount)
			{
			}
		}

		private class LogEntry
		{
			[JsonProperty("t")]
			public string Timestamp { get; set; }

			[JsonProperty("l")]
			public string Level { get; set; }

			[JsonProperty("f")]
			public string File { get; set; }

			[JsonProperty("li")]
			public int? Line { get; set; }

			[JsonProperty("m")]
			public string Message { get; set; }

			[JsonProperty("s")]
			public string StackTrace { get; set; }

			[JsonProperty("scn")]
			public string Scene { get; set; }

			[JsonProperty("lvl")]
			public int? LevelNumber { get; set; }

			[JsonProperty("tr")]
			public int? Try { get; set; }
		}

		private const int DefaultMaxSizeMB = 10;

		private const float DefaultTrimRatio = 0.2f;

		private static int _maxSizeMB;

		private static float _trimRatio;

		private static readonly ConcurrentQueue<LogEntry> Queue;

		private static readonly ManualResetEventSlim Signal;

		private static readonly ManualResetEventSlim Drained;

		private static readonly object DrainStateLock;

		private static readonly JsonSerializerSettings SerializerSettings;

		private static readonly JsonSerializer Serializer;

		private static readonly StringBuilder LineBuilder;

		private static Thread _workerThread;

		private static bool _stopping;

		private static string _logPath;

		private static string _tmpPath;

		private static string _bakPath;

		private static string[] _headerLines;

		private static LogContext _context;

		private static readonly Regex FrameRegex;

		private static long MaxSizeBytes => 0L;

		public static string LogFilePath => null;

		public static void UpdateRuntimeConfig(int maxSizeMB, float trimRatio)
		{
		}

		public static void SetScene(GameSceneType sceneType)
		{
		}

		public static void SetLevel(int levelNumber, int tryCount)
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Initialize()
		{
		}

		private static void OnLogReceived(string condition, string stackTrace, LogType logType)
		{
		}

		private static void Enqueue(LogEntry entry)
		{
		}

		public static void LogSessionInfo(string message)
		{
		}

		private static void EnqueueSessionHeader()
		{
		}

		private static void EnqueueHeaderEntry(string message)
		{
		}

		private static string BuildSessionHeaderMessage()
		{
			return null;
		}

		public static void Flush(int timeoutMs = 2000)
		{
		}

		private static void WorkerLoop()
		{
		}

		private static void TrySignalDrained()
		{
		}

		private static void DrainQueue()
		{
		}

		private static void TrimIfNeeded()
		{
		}

		private static void OnQuitting()
		{
		}

		private static string MapLevel(LogType logType)
		{
			return null;
		}

		private static string MapScene(GameSceneType sceneType)
		{
			return null;
		}

		private static void ParseSourceLocation(string stackTrace, out string file, out int? line)
		{
			file = null;
			line = null;
		}
	}
}
