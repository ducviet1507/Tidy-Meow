using System;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Save;
using TidyRoom.Scenes.Level.Data;
using UnityEngine;

namespace TidyRoom.Scenes.Level.PlayTest
{
	public class LevelPlayTest : MonoBehaviour
	{
		public const string SessionKey = "TidyRoom.LevelPlayTest.Json";

		public const string Source = "PlayTest";

		private const float ReferenceHeight = 1280f;

		private const float PanelWidth = 520f;

		private const float PanelHeight = 360f;

		private const float ButtonHeight = 90f;

		private const float ButtonGap = 20f;

		private static string _levelJson;

		private static string _levelName;

		private static LevelPlayTest _instance;

		private static ActiveLevelData _suspendedActiveLevel;

		public static Func<string, bool> InGameLevelCheck;

		private string _result;

		private GUIStyle _titleStyle;

		private GUIStyle _buttonStyle;

		private GUIStyle _badgeStyle;

		public static bool IsInGameSession { get; private set; }

		public static bool IsActive => false;

		public static int LevelNumber { get; private set; }

		public static bool HasResult => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ConsumePendingLevel()
		{
		}

		public static LevelData ParseLevel(string json)
		{
			return null;
		}

		public static LevelData CreateLevelData()
		{
			return null;
		}

		public static void BeginInGame(string levelJson, string levelName)
		{
		}

		public static void EndInGame()
		{
		}

		private static void OnSceneChange(GameSceneType nextScene)
		{
		}

		public static void PlayInGame()
		{
		}

		public static bool PlayCollectionStep(int delta)
		{
			return false;
		}

		public static void Play()
		{
		}

		public static void ShowResult(string result)
		{
		}

		public static void ClearResult()
		{
		}

		private static void Exit()
		{
		}

		private void OnGUI()
		{
		}

		private static Rect NextButtonRect(Rect panel, ref float y)
		{
			return default(Rect);
		}

		private void EnsureStyles()
		{
		}
	}
}
