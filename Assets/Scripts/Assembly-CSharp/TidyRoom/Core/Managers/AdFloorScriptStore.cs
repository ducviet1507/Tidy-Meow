using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using TidyRoom.Core.Levels;

namespace TidyRoom.Core.Managers
{
	public sealed class AdFloorScriptStore
	{
		public enum DownloadStatus
		{
			None = 0,
			Downloading = 1,
			Waiting = 2,
			Ready = 3,
			Stopped = 4
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDownloadAsync_003Ed__56 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AdFloorScriptStore _003C_003E4__this;

			public string url;

			public string trigger;

			public AdFloorScriptConfig script;

			public int generation;

			private string _003Csha256_003E5__2;

			private LevelReleaseHttp.Result _003Cresult_003E5__3;

			private TaskAwaiter<LevelReleaseHttp.Result> _003C_003Eu__1;

			private TaskAwaiter<string> _003C_003Eu__2;

			private TaskAwaiter _003C_003Eu__3;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string LogTag = "[Ad] [FloorScript]";

		public const long MaxScriptBytes = 65536L;

		private const string HashMismatchError = "sha256 mismatch";

		private const string LastVerifiedKey = "AD_FLOOR_SCRIPT_LAST";

		private const string BakedResourcePath = "AdFloor/median_band";

		private const int KeptCacheFiles = 4;

		private static readonly double[] RetryDelaySeconds;

		private readonly string _cacheDirectory;

		private readonly CancellationToken _lifetime;

		private readonly Action<string> _onScriptReady;

		private readonly Dictionary<string, AdFloorScript> _scripts;

		private readonly HashSet<string> _verified;

		private readonly Dictionary<string, string> _loadErrors;

		private AdFloorScript _baked;

		private bool _isBakedTried;

		private int _generation;

		private int _failures;

		private string _stoppedSource;

		private string _configSource;

		private const string RetryTrigger = "download retry";

		public static string DevicePlatform => null;

		public AdFloorScriptConfig Wanted { get; private set; }

		public string WantedUrl { get; private set; }

		public DownloadStatus Status { get; private set; }

		public string LastError { get; private set; }

		public DateTime RetryAt { get; private set; }

		public string BakedError { get; private set; }

		public AdFloorScript Baked => null;

		private static string LoadKey(string sha256, string paramsJson)
		{
			return null;
		}

		public AdFloorScriptStore(string cacheDirectory, CancellationToken lifetime, Action<string> onScriptReady)
		{
		}

		public void Want(AdFloorScriptConfig script, string baseUrl, string configSource, string trigger)
		{
		}

		public AdFloorScript GetWanted()
		{
			return null;
		}

		public (AdFloorScript, AdFloorScriptConfig) GetLastVerified()
		{
			return default((AdFloorScript, AdFloorScriptConfig));
		}

		public static byte[] LoadBakedBytes()
		{
			return null;
		}

		private void CancelDownload()
		{
		}

		[AsyncStateMachine(typeof(_003CDownloadAsync_003Ed__56))]
		private Task DownloadAsync(AdFloorScriptConfig script, string url, int generation, string trigger)
		{
			return null;
		}

		public void Retry(string trigger)
		{
		}

		private void OnDownloaded(AdFloorScriptConfig script, byte[] data)
		{
		}

		private void Stop(string error, string configSource)
		{
		}

		private AdFloorScript TryLoadCached(string sha256, string paramsJson)
		{
			return null;
		}

		private bool IsVerified(AdFloorScript script, string paramsJson)
		{
			return false;
		}

		private string CachePath(string sha256)
		{
			return null;
		}

		private void PruneCache(string keep)
		{
		}

		private static void TryDelete(string path)
		{
		}

		private static void SaveLastVerified(AdFloorScriptConfig script)
		{
		}

		private static AdFloorScriptConfig ReadLastVerified()
		{
			return null;
		}
	}
}
