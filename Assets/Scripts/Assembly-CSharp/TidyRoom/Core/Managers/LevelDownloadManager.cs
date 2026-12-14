using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Firebase.Storage;
using Newtonsoft.Json;
using TidyRoom.Analytics;
using TidyRoom.Core.Levels;
using TidyRoom.Core.Units;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class LevelDownloadManager : IManagerUnit
	{
		private enum ReleaseFileRead
		{
			Ok = 0,
			Unreadable = 1,
			PlainRejected = 2
		}

		private class StagedPack
		{
			public string Folder;

			public string Md5;
		}

		private class ArtGate
		{
			public string BuildCatalog;

			[JsonIgnore]
			public bool HasErrors;

			public HashSet<int> Missing;

			public HashSet<int> CatalogOnly;

			public bool Excludes(int index, bool roomArtDownloads)
			{
				return false;
			}
		}

		private class ReleaseFiles
		{
			public readonly string Name;

			public readonly LevelReleaseManifest Manifest;

			public readonly ArtGate ArtMissing;

			public readonly Dictionary<int, string> Files;

			public ReleaseFiles(string name, LevelReleaseManifest manifest, ArtGate artMissing, Dictionary<int, string> files)
			{
			}

			public bool Has(int index, bool roomArtDownloads)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass100_0
		{
			public LevelDownloadManager _003C_003E4__this;

			public CancellationToken cancellation;

			public string baseUrl;

			public string name;

			public long downloadedBytes;

			internal bool _003CFetchAsync_003Eb__0(LevelReleaseEntry entry)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass100_1
		{
			[StructLayout((LayoutKind)3)]
			private struct _003C_003CFetchAsync_003Eb__2_003Ed : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

				public LevelReleaseEntry entry;

				public _003C_003Ec__DisplayClass100_1 _003C_003E4__this;

				private _003C_003Ec__DisplayClass100_2 _003C_003E8__1;

				private TaskAwaiter _003C_003Eu__1;

				private TaskAwaiter<LevelReleaseHttp.Result> _003C_003Eu__2;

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

			public SemaphoreSlim slots;

			public bool offline;

			public int temporaryFailures;

			public string firstTemporaryError;

			public bool refused;

			public bool httpRefused;

			public _003C_003Ec__DisplayClass100_0 CS_0024_003C_003E8__locals1;

			[AsyncStateMachine(typeof(_003C_003CFetchAsync_003Eb__2_003Ed))]
			internal Task<bool> _003CFetchAsync_003Eb__2(LevelReleaseEntry entry)
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass100_2
		{
			public LevelReleaseEntry entry;

			internal string _003CFetchAsync_003Eb__3(byte[] data)
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass102_0
		{
			public LevelDownloadManager _003C_003E4__this;

			public LevelReleaseManifest manifest;

			public ArtGate gate;

			public int workers;

			internal void _003CFindLevelsWithoutArtAsync_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass166_0
		{
			public string tmpPath;

			public string zipPath;

			internal void _003CDownloadAndExtractPack_003Eb__0()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CContinueAfterPreviousPackFetch_003Ed__165 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Task previous;

			public LevelDownloadManager _003C_003E4__this;

			public string folder;

			private TaskAwaiter _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDownloadAndExtractPack_003Ed__166 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LevelDownloadManager _003C_003E4__this;

			public string folder;

			private _003C_003Ec__DisplayClass166_0 _003C_003E8__1;

			private int _003Cgeneration_003E5__2;

			private string _003CcachedChecksum_003E5__3;

			private bool _003ChasUsableCache_003E5__4;

			private StorageReference _003CstorageRef_003E5__5;

			private StorageMetadata _003Cmetadata_003E5__6;

			private TaskAwaiter<StorageMetadata> _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CEnsureReadyAsync_003Ed__88 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public LevelDownloadManager _003C_003E4__this;

			public float timeoutSeconds;

			private float _003CstartedAt_003E5__2;

			private int _003Cupcoming_003E5__3;

			private TaskAwaiter _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CFetchAsync_003Ed__100 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LevelDownloadManager _003C_003E4__this;

			public CancellationToken cancellation;

			public string baseUrl;

			public string name;

			private _003C_003Ec__DisplayClass100_1 _003C_003E8__1;

			private _003C_003Ec__DisplayClass100_0 _003C_003E8__2;

			private float _003CstartedAt_003E5__2;

			private LevelReleaseManifest _003Cmanifest_003E5__3;

			private List<LevelReleaseEntry> _003Cmissing_003E5__4;

			private string _003Curl_003E5__5;

			private TaskAwaiter<LevelReleaseHttp.Result> _003C_003Eu__1;

			private TaskAwaiter<bool[]> _003C_003Eu__2;

			private TaskAwaiter<ArtGate> _003C_003Eu__3;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CFindLevelsWithoutArtAsync_003Ed__102 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<ArtGate> _003C_003Et__builder;

			public LevelDownloadManager _003C_003E4__this;

			public LevelReleaseManifest manifest;

			private _003C_003Ec__DisplayClass102_0 _003C_003E8__1;

			public string release;

			private List<LevelReleaseEntry>.Enumerator _003C_003E7__wrap1;

			private LevelReleaseEntry _003Centry_003E5__3;

			private Awaitable.Awaiter _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRetryPackLaterAsync_003Ed__171 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LevelDownloadManager _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRetryWhenOfflineAsync_003Ed__95 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellation;

			public LevelDownloadManager _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitForFetchAsync_003Ed__91 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LevelDownloadManager _003C_003E4__this;

			public float timeoutSeconds;

			private TaskAwaiter<Task> _003C_003Eu__1;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitForTargetAsync_003Ed__90 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public LevelDownloadManager _003C_003E4__this;

			public float timeoutSeconds;

			private TaskAwaiter _003C_003Eu__1;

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

		private const string LogTag = "[LevelDownloadManager]";

		private const string LevelReleaseConfigKey = "LevelRelease";

		private const string LevelOverrideFolderConfigKey = "LevelOverrideFolder";

		private const int MaxParallelDownloads = 4;

		private const int OfflineRetrySeconds = 30;

		private const string ArtMissingSuffix = ".art-missing.json";

		private const string LegacyCachedFolderKey = "LevelDownloadManager_CachedFolder";

		private const string LegacyCachedFolderChecksumKey = "LevelDownloadManager_CachedFolderChecksum";

		public static readonly string DefaultLevelSource;

		public static string ReleaseOverride;

		public static string PackOverride;

		private ReleaseFiles _active;

		private string _pack;

		private string _targetName;

		private string _targetBaseUrl;

		private LevelReleaseConfig _lastValidConfig;

		private LevelReleaseManifest _targetManifest;

		private bool _targetManifestUnavailable;

		private ArtGate _targetArtMissing;

		private bool _indexMapUsesFiles;

		private RoomArtManager _roomArtManager;

		private bool _targetReady;

		private long _targetDownloadedBytes;

		private float _targetFetchSeconds;

		private bool _targetFileUnavailable;

		private Task _fetchTask;

		private string _fetchName;

		private CancellationTokenSource _fetchCancellation;

		private bool _started;

		private bool _isResumingSavedLevel;

		private readonly HashSet<string> _reportedReadErrors;

		private readonly HashSet<string> _reportedDownloadErrors;

		private const string TemporaryErrorKey = "temporary";

		private readonly HashSet<int> _undecodableLevels;

		private readonly HashSet<string> _unreadableBundledLevels;

		private readonly HashSet<string> _bundledWithoutCdnCopy;

		private RemoteConfigManager _remoteConfigManager;

		private AnalyticsManager _analyticsManager;

		private SceneChangeManager _sceneChangeManager;

		private SaveManager _saveManager;

		private string _dataPath;

		private string _filesPath;

		private string _releasesPath;

		private string _appliedBundledRelease;

		private readonly HashSet<string> _loggedUnplayableReleases;

		private const string PackStagedMarkerFile = "level_override_next.json";

		private string _packTarget;

		private StagedPack _stagedPack;

		private string _packVerified;

		private bool _packFirebaseDown;

		private bool _packRefused;

		private int _packGeneration;

		private bool _isPackDownloading;

		private readonly HashSet<string> _reportedPackErrors;

		private readonly CancellationTokenSource _packRetryCancellation;

		private bool _isPackRetryPending;

		private Task _packFetchTask;

		private string _packFetchFolder;

		private static Task _packFetchBeforeRestart;

		public int Id => 0;

		public bool IndexMapUsesFiles => false;

		public bool IsTargetUnavailable => false;

		public bool HasOverride => false;

		public string BundledRelease => null;

		public string OverrideFolder => null;

		public string ActiveRelease => null;

		public LevelReleaseManifest ActiveManifest => null;

		public string BaseUrl => null;

		public string TargetFolder => null;

		public string TargetRelease => null;

		public bool IsReady => false;

		public bool IsBundledOnlyInUse => false;

		private bool IsBundledCdnCopyUnusable => false;

		private bool IsFetching => false;

		public string PackPath => null;

		public string LevelsPath => null;

		public string Status => null;

		public bool IsMissingRequestedLevels => false;

		private bool IsPackUnavailable => false;

		private string PackTmpPath => null;

		private string PackNextPath => null;

		private string PackStagedMarkerPath => null;

		private bool IsPackFetching => false;

		private bool IsPackOnDisk => false;

		public event Action OnActiveReleaseChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private static string CdnCopyKey(string baseUrl, string release)
		{
			return null;
		}

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		private static void MigrateCacheFromPlayerPrefs()
		{
		}

		public void StartBackgroundDownload(bool resumesSavedLevel)
		{
		}

		[AsyncStateMachine(typeof(_003CEnsureReadyAsync_003Ed__88))]
		public Task<bool> EnsureReadyAsync(float timeoutSeconds)
		{
			return null;
		}

		private int UpcomingLevelIndex()
		{
			return 0;
		}

		[AsyncStateMachine(typeof(_003CWaitForTargetAsync_003Ed__90))]
		public Task<bool> WaitForTargetAsync(float timeoutSeconds)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CWaitForFetchAsync_003Ed__91))]
		private Task WaitForFetchAsync(float timeoutSeconds)
		{
			return null;
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		private void OnConfigUpdated(string configKey)
		{
		}

		public void RequestFetch()
		{
		}

		[AsyncStateMachine(typeof(_003CRetryWhenOfflineAsync_003Ed__95))]
		private Task RetryWhenOfflineAsync(CancellationToken cancellation)
		{
			return null;
		}

		private void UpdateTarget()
		{
		}

		private void SetTargetRelease(string name, string baseUrl)
		{
		}

		private bool IsComplete(ReleaseFiles release)
		{
			return false;
		}

		private void TryLoadTargetFromDisk()
		{
		}

		[AsyncStateMachine(typeof(_003CFetchAsync_003Ed__100))]
		private Task FetchAsync(string name, string baseUrl, CancellationToken cancellation)
		{
			return null;
		}

		private void MarkBundledCdnCopyUnusable(string name, string baseUrl, string error)
		{
		}

		[AsyncStateMachine(typeof(_003CFindLevelsWithoutArtAsync_003Ed__102))]
		private Task<ArtGate> FindLevelsWithoutArtAsync(string release, LevelReleaseManifest manifest)
		{
			return null;
		}

		private ArtGate FindLevelsWithoutArt(string release, LevelReleaseManifest manifest)
		{
			return null;
		}

		private static void PrepareParallelClassify()
		{
		}

		private void ClassifyParallel(LevelReleaseManifest manifest, ArtGate gate, int maxWorkers)
		{
		}

		private void Classify(LevelReleaseManifest manifest, LevelReleaseEntry entry, ArtGate gate)
		{
		}

		private void ReportArtMissing(string release, ArtGate gate)
		{
		}

		public void SwitchAtPlay()
		{
		}

		private void SwitchToTarget(string reason, bool allowBundledDrop = true)
		{
		}

		private void ApplyBundledReleaseChange(string reason)
		{
		}

		private void RaiseLevelsChanged()
		{
		}

		private void SwitchActive(string reason, bool allowBundledDrop)
		{
		}

		private void RestoreActive()
		{
		}

		private ReleaseFiles BuildActive(string name, LevelReleaseManifest manifest, ArtGate artMissing)
		{
			return null;
		}

		private void CollectGarbage()
		{
		}

		public void ClearReleaseCache()
		{
		}

		public bool HasOverrideLevel(int levelIndex)
		{
			return false;
		}

		private bool HasBundledLevel(int levelIndex)
		{
			return false;
		}

		public bool TryReadOverrideLevel(int levelIndex, out string json, out string source)
		{
			json = null;
			source = null;
			return false;
		}

		private static ReleaseFileRead ReadReleaseFile(int levelIndex, string path, out string json)
		{
			json = null;
			return default(ReleaseFileRead);
		}

		private static ReleaseFileRead DecodeReleaseFile(int levelIndex, byte[] data, out string json)
		{
			json = null;
			return default(ReleaseFileRead);
		}

		private static bool TryDecodePack(int levelIndex, string path, out string json)
		{
			json = null;
			return false;
		}

		private void ReportReadError(string source, int levelIndex, string path, bool notEncrypted)
		{
		}

		private void ReportPackReadError(int levelIndex, string path)
		{
		}

		private void ReportDownloadError(string release, string stage, string key, string error)
		{
		}

		private void ReportError(string release, string stage, string error)
		{
		}

		public void RefreshCampaignSize()
		{
		}

		public bool IsWaitingForLevel(int levelIndex)
		{
			return false;
		}

		private int HighestLoadableLevel(int limit)
		{
			return 0;
		}

		private void UpdatePackTarget()
		{
		}

		private static string NormalizeFolder(string levelFolder)
		{
			return null;
		}

		public void RecheckPack(bool forceDownload)
		{
		}

		private void RequestPackFetch()
		{
		}

		private Task StartOrJoinPackFetch(string folder)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CContinueAfterPreviousPackFetch_003Ed__165))]
		private Task ContinueAfterPreviousPackFetch(Task previous, string folder)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDownloadAndExtractPack_003Ed__166))]
		private Task DownloadAndExtractPack(string folder)
		{
			return null;
		}

		private void OnPackFetched(string folder)
		{
		}

		private void OnPackFetchFailed(string folder, Exception e)
		{
		}

		private static StorageException FindStorageException(Exception e)
		{
			return null;
		}

		private static bool IsRefusal(StorageException storage)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CRetryPackLaterAsync_003Ed__171))]
		private Task RetryPackLaterAsync()
		{
			return null;
		}

		private static void DeletePackDownload(string tmpPath, string zipPath)
		{
		}

		private void SwitchToPack(string reason)
		{
		}

		private bool PromoteStagedPack()
		{
			return false;
		}

		private string FindPack()
		{
			return null;
		}

		private StagedPack LoadStagedPack()
		{
			return null;
		}

		private string FindPackFile(int levelIndex)
		{
			return null;
		}

		private void DeleteStagedPack()
		{
		}

		private void DeletePack()
		{
		}

		private string FilePath(LevelReleaseEntry entry)
		{
			return null;
		}

		private string ManifestPath(string release)
		{
			return null;
		}

		private LevelReleaseManifest LoadCachedManifest(string release)
		{
			return null;
		}

		private ArtGate LoadArtGate(string release, LevelReleaseManifest manifest)
		{
			return null;
		}

		private void WriteArtMissing(string release, ArtGate gate)
		{
		}

		private static void WriteAtomic(string path, byte[] data)
		{
		}

		private static string CheckFile(LevelReleaseEntry entry, byte[] data)
		{
			return null;
		}
	}
}
