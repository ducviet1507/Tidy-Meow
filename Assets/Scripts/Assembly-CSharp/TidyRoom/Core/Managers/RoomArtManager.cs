using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TidyRoom.Analytics;
using TidyRoom.Core.Levels;
using TidyRoom.Core.Localization;
using TidyRoom.Core.RoomArt;
using TidyRoom.Core.Save;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Level.Data;
using TidyRoom.Scenes.Level.Room;
using Unity.Collections;
using UnityEngine;

namespace TidyRoom.Core.Managers
{
	public class RoomArtManager : IManagerUnit
	{
		private struct FileResult
		{
			public bool Ok;

			public long Bytes;

			public string Error;

			public bool IsConnectionError;
		}

		private readonly struct WantedFile
		{
			public readonly bool IsCategory;

			public readonly string Id;

			public readonly RoomArtCatalogEntry Entry;

			public readonly Source Source;

			public WantedFile(bool isCategory, string id, RoomArtCatalogEntry entry, Source source)
			{
				IsCategory = false;
				Id = null;
				Entry = null;
				Source = default(Source);
			}
		}

		public enum LevelArtAvailability
		{
			InBuild = 0,
			CatalogOnly = 1,
			Missing = 2
		}

		public enum LevelArtResult
		{
			Ready = 0,
			Offline = 1,
			Unavailable = 2
		}

		private sealed class TestLevelArtSource : IRoomArtSource
		{
			public Sprite Background(string background)
			{
				return null;
			}

			public Sprite Item(string itemId)
			{
				return null;
			}

			public RoomItemShape Shape(string itemId)
			{
				return null;
			}
		}

		public enum Source
		{
			Build = 0,
			File = 1,
			Fallback = 2,
			Missing = 3
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass43_0
		{
			[StructLayout((LayoutKind)3)]
			private struct _003C_003CDownloadBatchAsync_003Eb__4_003Ed : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder<FileResult> _003C_003Et__builder;

				public _003C_003Ec__DisplayClass43_0 _003C_003E4__this;

				public WantedFile file;

				private TaskAwaiter _003C_003Eu__1;

				private TaskAwaiter<FileResult> _003C_003Eu__2;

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

			public RoomArtManager _003C_003E4__this;

			[AsyncStateMachine(typeof(_003C_003CDownloadBatchAsync_003Eb__4_003Ed))]
			internal Task<FileResult> _003CDownloadBatchAsync_003Eb__4(WantedFile file)
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass46_0
		{
			public RoomArtCatalogEntry entry;

			public LevelReleaseHttp.Result response;

			public byte kind;

			public WantedFile file;

			public string path;

			public CancellationToken cancellation;

			internal string _003CDownloadAndStoreUnsafeAsync_003Eb__0(byte[] data)
			{
				return null;
			}

			internal string _003CDownloadAndStoreUnsafeAsync_003Eb__1()
			{
				return null;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDownloadAndStoreAsync_003Ed__45 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<FileResult> _003C_003Et__builder;

			public RoomArtManager _003C_003E4__this;

			public WantedFile file;

			public string path;

			private TaskAwaiter<FileResult> _003C_003Eu__1;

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
		private struct _003CDownloadAndStoreUnsafeAsync_003Ed__46 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<FileResult> _003C_003Et__builder;

			public WantedFile file;

			public string path;

			public RoomArtManager _003C_003E4__this;

			private _003C_003Ec__DisplayClass46_0 _003C_003E8__1;

			private TaskAwaiter<LevelReleaseHttp.Result> _003C_003Eu__1;

			private TaskAwaiter<string> _003C_003Eu__2;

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
		private struct _003CDownloadBatchAsync_003Ed__43 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public RoomArtManager _003C_003E4__this;

			public List<WantedFile> files;

			public string trigger;

			public int level;

			private _003C_003Ec__DisplayClass43_0 _003C_003E8__1;

			private Stopwatch _003Cwatch_003E5__2;

			private string _003Crelease_003E5__3;

			private TaskAwaiter<FileResult[]> _003C_003Eu__1;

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
		private struct _003CEnsureLevelArtAsync_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<LevelArtResult> _003C_003Et__builder;

			public RoomArtManager _003C_003E4__this;

			public LevelData level;

			private TaskAwaiter<bool> _003C_003Eu__1;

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
		private struct _003CEnsureLevelArtAsync_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<LevelArtResult> _003C_003Et__builder;

			public RoomArtManager _003C_003E4__this;

			public LevelData level;

			public float timeoutSeconds;

			private Task<LevelArtResult> _003Cgate_003E5__2;

			private TaskAwaiter<Task> _003C_003Eu__1;

			private TaskAwaiter<LevelArtResult> _003C_003Eu__2;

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
		private struct _003CPrefetch_003Ed__40 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RoomArtManager _003C_003E4__this;

			public string trigger;

			private TaskAwaiter<bool> _003C_003Eu__1;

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
		private struct _003CPrefetchWindowAsync_003Ed__41 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public RoomArtManager _003C_003E4__this;

			public string trigger;

			private SaveData _003Csave_003E5__2;

			private int _003CreleaseSwitches_003E5__3;

			private int _003Cahead_003E5__4;

			private List<WantedFile> _003Cfiles_003E5__5;

			private HashSet<string> _003Cseen_003E5__6;

			private HashSet<string> _003Cwindow_003E5__7;

			private int _003Ci_003E5__8;

			private Awaitable.Awaiter _003C_003Eu__1;

			private TaskAwaiter<bool> _003C_003Eu__2;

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
		private struct _003CScheduleRetry_003Ed__42 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RoomArtManager _003C_003E4__this;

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

		private const int MaxParallelDownloads = 4;

		private const int FileTimeoutSeconds = 30;

		private const int RetryDelayMs = 30000;

		private const string PinsFile = "pins.json";

		private const string FileExtension = ".traf";

		private const string TempSuffix = ".tmp";

		private const int MaxReasonLength = 100;

		private static readonly Regex StoredFileRegex;

		private SceneChangeManager _sceneChangeManager;

		private AnalyticsManager _analyticsManager;

		private SaveManager _saveManager;

		private bool _isStarted;

		private bool _isPrefetching;

		private bool _prefetchAgain;

		private bool _isRetryScheduled;

		private readonly CancellationTokenSource _clearCancellation;

		private readonly Dictionary<string, Task<FileResult>> _downloads;

		private readonly HashSet<string> _reportedUnreadableFiles;

		private Dictionary<string, List<string>> _pins;

		private HashSet<string> _windowBackgrounds;

		private int _releaseSwitches;

		private const string LogTag = "[RoomArtManager]";

		public const string ConfigKey = "RoomArtConfig";

		public const string ItemsPath = "RoomItems/";

		public const string UseFilesInEditorKey = "Debug.RoomArtUseFiles";

		public static IRoomArtSource TestSource;

		private RemoteConfigManager _remoteConfigManager;

		private LevelDownloadManager _levelDownloadManager;

		private RoomArtConfig _config;

		private string _configSource;

		private byte[] _buffer;

		private NativeArray<byte> _native;

		private readonly HashSet<string> _checkedFiles;

		private bool IsCleared => false;

		public string Status => null;

		public int Id => 0;

		public RoomArtBuildCatalog BuildCatalog { get; private set; }

		public string ArtPath { get; private set; }

		public RoomArtConfig Config => null;

		public bool UsesFiles => false;

		public LevelReleaseManifest Catalog => null;

		public bool LevelsUseFiles => false;

		public event Action<string, string, string> OnFileError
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

		private void BindDownloads()
		{
		}

		private void ClearDownloads()
		{
		}

		private void OnActiveReleaseChanged()
		{
		}

		private void OnSceneReady(GameSceneType scene)
		{
		}

		private void OnConfigUpdated(string key)
		{
		}

		private List<WantedFile> WantedFiles(LevelData level)
		{
			return null;
		}

		private void AddWanted(List<WantedFile> files, bool isCategory, string id, ICollection<string> needed)
		{
		}

		public bool HasLevelArt(LevelData level)
		{
			return false;
		}

		public LevelArtAvailability LevelAvailability(LevelReleaseManifest manifest, LevelData level)
		{
			return default(LevelArtAvailability);
		}

		private bool BuildCatalogHas(bool isCategory, string id, ICollection<string> needed)
		{
			return false;
		}

		public LevelData UpcomingLevel(int offset = 0)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CEnsureLevelArtAsync_003Ed__38))]
		public Task<LevelArtResult> EnsureLevelArtAsync(LevelData level)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CEnsureLevelArtAsync_003Ed__39))]
		public Task<LevelArtResult> EnsureLevelArtAsync(LevelData level, float timeoutSeconds)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CPrefetch_003Ed__40))]
		public void Prefetch(string trigger)
		{
		}

		[AsyncStateMachine(typeof(_003CPrefetchWindowAsync_003Ed__41))]
		private Task<bool> PrefetchWindowAsync(string trigger)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CScheduleRetry_003Ed__42))]
		private void ScheduleRetry()
		{
		}

		[AsyncStateMachine(typeof(_003CDownloadBatchAsync_003Ed__43))]
		private Task<bool> DownloadBatchAsync(List<WantedFile> files, string trigger, int level)
		{
			return null;
		}

		private Task<FileResult> DownloadFileAsync(WantedFile file)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDownloadAndStoreAsync_003Ed__45))]
		private Task<FileResult> DownloadAndStoreAsync(WantedFile file, string path)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDownloadAndStoreUnsafeAsync_003Ed__46))]
		private Task<FileResult> DownloadAndStoreUnsafeAsync(WantedFile file, string path)
		{
			return null;
		}

		private static string Store(byte[] data, RoomArtCatalogEntry entry, byte kind, string id, string path, CancellationToken cancellation)
		{
			return null;
		}

		private static void TryDelete(string path)
		{
		}

		private bool IsDownloading(string path)
		{
			return false;
		}

		private static string Sha256(byte[] data)
		{
			return null;
		}

		private void DeleteOtherVersions(bool isCategory, string id, string keepHash)
		{
		}

		public void CollectGarbage()
		{
		}

		public void OnLevelArtLoaded(LevelData level, RoomLevelArt art)
		{
		}

		private void WritePins()
		{
		}

		private string PinnedHash(bool isCategory, string id, ICollection<string> needed)
		{
			return null;
		}

		private Dictionary<string, List<string>> LoadPins()
		{
			return null;
		}

		public void ClearCache()
		{
		}

		private void LogDownload(string result, int files, int failed, long bytes, Stopwatch watch, string reason, string trigger, int level, string release)
		{
		}

		private void ReportUnreadableFile(bool isCategory, string id, string file, string error, string outcome)
		{
		}

		private void LogFileError(string stage, string file, string error)
		{
		}

		private static string Truncate(string text)
		{
			return null;
		}

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public string FilePath(bool isCategory, string id, string hash)
		{
			return null;
		}

		public RoomArtCatalogEntry WantedEntry(bool isCategory, string id)
		{
			return null;
		}

		public Source Resolve(bool isCategory, string id, ICollection<string> needed, out RoomArtCatalogEntry wanted)
		{
			wanted = null;
			return default(Source);
		}

		public Source Resolve(bool isCategory, string id, ICollection<string> needed, out RoomArtCatalogEntry wanted, out string fileHash)
		{
			wanted = null;
			fileHash = null;
			return default(Source);
		}

		private RoomArtBuildCatalog.BuildEntry BuildEntry(bool isCategory, string id)
		{
			return null;
		}

		public static Dictionary<string, List<string>> ItemsByCategory(LevelData level)
		{
			return null;
		}

		public static string CategoryOf(string itemId)
		{
			return null;
		}

		public RoomLevelArt LoadLevel(LevelData level)
		{
			return null;
		}

		private Sprite LoadBackground(string background, RoomLevelArt art)
		{
			return null;
		}

		private void LoadCategory(string category, List<string> ids, RoomLevelArt art)
		{
		}

		private static RoomItemNameTerms.Change UseBuildNames(string category)
		{
			return default(RoomItemNameTerms.Change);
		}

		private static void LogNameChange(string category, RoomItemNameTerms.Change change, string fileHash)
		{
		}

		private static void LoadFromBuild(string itemId, RoomLevelArt art)
		{
		}

		private void Count(Source source, RoomArtCatalogEntry wanted, RoomLevelArt art)
		{
		}

		private RoomArtFile Open(bool isCategory, string id, ICollection<string> needed, ref string fileHash, ref Source source)
		{
			return null;
		}

		private bool IsStored(bool isCategory, string id, string hash)
		{
			return false;
		}

		private bool TryOpenStored(bool isCategory, string id, string hash, out RoomArtFile file)
		{
			file = null;
			return false;
		}

		private Sprite CreateSprite(RoomArtFile file, RoomArtTexture texture, RoomLevelArt art)
		{
			return null;
		}
	}
}
