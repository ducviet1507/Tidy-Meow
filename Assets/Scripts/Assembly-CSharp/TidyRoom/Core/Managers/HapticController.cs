using System.Collections.Generic;
using TidyRoom.Core.Database;

namespace TidyRoom.Core.Managers
{
	public static class HapticController
	{
		private const string LogTag = "[HapticController]";

		private static Dictionary<HapticType, string> _ahap;

		private static Dictionary<HapticType, float> _hapticStartTimeDict;

		private static DatabaseService _databaseService;

		private static RemoteConfigManager _remoteConfigManager;

		private static string _ahapOverrideSource;

		public static bool Enabled;

		private static readonly string AhapFileTemplate;

		private static bool? _isSupported;

		private static bool _isInitialized;

		private static float _lastHapticTime;

		private static readonly float HAPTIC_RATE_LIMIT;

		private static bool _hasPendingHaptic;

		private static int _pendingFrame;

		private static HapticType _pendingHapticType;

		private static float _pendingOffset;

		private static int _playedFrame;

		private static int _playedHardness;

		public static bool IsSupported => false;

		private static int MaxStartFailures => 0;

		public static int StartFailures => 0;

		public static bool IsOffForSession => false;

		public static string EngineStateName => null;

		static HapticController()
		{
		}

		public static void SyncHapticSettings()
		{
		}

		public static bool IsHapticActive()
		{
			return false;
		}

		public static void ActiveHaptic()
		{
		}

		public static void DeactivateHaptic()
		{
		}

		public static bool Initialize()
		{
			return false;
		}

		public static void CacheDefaultHaptics()
		{
		}

		private static void Load(HapticType hapticType)
		{
		}

		private static bool CanPlayHaptic(HapticType hapticType, float offset)
		{
			return false;
		}

		private static int GetHardness(HapticType hapticType)
		{
			return 0;
		}

		public static void Play(HapticType hapticType, float offset = 0.04f)
		{
		}

		public static void Flush()
		{
		}

		private static void PlayImmediate(HapticType hapticType, float offset)
		{
		}

		private static void PlayAndroidHaptic(HapticType hapticType)
		{
		}

		public static void Shutdown()
		{
		}

		private static void OnApplicationFocusChanged(bool hasFocus)
		{
		}
	}
}
