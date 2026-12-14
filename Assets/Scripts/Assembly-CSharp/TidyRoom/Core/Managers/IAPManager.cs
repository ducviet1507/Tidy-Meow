using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TidyRoom.Analytics;
using TidyRoom.Backend;
using TidyRoom.Core.Shop.Offer;
using TidyRoom.Core.Units;
using TidyRoom.Managers;
using UnityEngine;
using UnityEngine.Purchasing;

namespace TidyRoom.Core.Managers
{
	public class IAPManager : IManagerUnit, IInitializableUnit, ITickingUnit
	{
		private enum PurchaseHandlingResult
		{
			Confirm = 0,
			Defer = 1,
			PendingAsync = 2
		}

		public struct ReceiptResponse
		{
			public string Payload;

			public string Store;

			public string TransactionID;

			[JsonIgnore]
			public string OrderId;

			[JsonIgnore]
			public string AnalyticsTransactionId;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGrantRecoveredPurchaseIfValid_003Ed__101 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public string incomingTransactionId;

			public string redeliveredProductId;

			public IAPManager _003C_003E4__this;

			public bool userInitiated;

			public ShopOfferData offer;

			public decimal price;

			public string currency;

			public ReceiptResponse receiptData;

			public PendingOrder order;

			public string trigger;

			private string _003CgrantKey_003E5__2;

			private string _003CspecialOfferIdStr_003E5__3;

			private PurchaseVerificationResult _003Cverification_003E5__4;

			private TaskAwaiter<PurchaseVerificationResult> _003C_003Eu__1;

			private MainThreadAwaitable _003C_003Eu__2;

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
		private struct _003CInitializeAsync_003Ed__72 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public IAPManager _003C_003E4__this;

			private int _003Cattempt_003E5__2;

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
		private struct _003CInitializeProducts_003Ed__74 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public IAPManager _003C_003E4__this;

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

		[CompilerGenerated]
		private sealed class _003CInitializeProductsRoutine_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public IAPManager _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CInitializeProductsRoutine_003Ed__73(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CPurchaseWhenStoreReadyRoutine_003Ed__96 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public IAPManager _003C_003E4__this;

			public ShopOfferData offer;

			public Action onFail;

			public Action onPurchaseStatusClosed;

			public Action onSuccess;

			private Task _003CloginTask_003E5__2;

			private bool _003CkickedInitDuringWait_003E5__3;

			private float _003Cdeadline_003E5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CPurchaseWhenStoreReadyRoutine_003Ed__96(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CStoreInitRetryRoutine_003Ed__90 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delaySeconds;

			public IAPManager _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CStoreInitRetryRoutine_003Ed__90(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const string LogTag = "[IAPManager]";

		public static IAPTrigger CurrentTrigger;

		private StoreController _controller;

		private bool _storeReady;

		private bool _isStoreConnecting;

		private bool _isStoreConnected;

		private bool _purchasesFetchRequested;

		private bool _purchasesFetchAwaitingSaveLoad;

		private bool _isFetchingProducts;

		private bool _pendingProductFetch;

		private bool _storeInitRetryScheduled;

		private int _storeInitRetryAttempt;

		private Coroutine _storeInitRetryCoroutine;

		private const float StoreInitRetryBaseSeconds = 2f;

		private const float StoreInitRetryMaxSeconds = 60f;

		private bool _purchaseAwaitingStoreReady;

		private Coroutine _purchaseAwaitingStoreReadyCoroutine;

		private bool _skipPurchasePreconditionsWait;

		private const float PurchaseStoreReadyWaitSeconds = 8f;

		private readonly TaskCompletionSource<bool> _isServicesInitialized;

		private ShopOfferData _activeOffer;

		private Action _onPurchaseSuccess;

		private Action _onPurchaseFailed;

		private Action _onPurchaseStatusClosed;

		private readonly HashSet<string> _processedTransactionIds;

		private readonly Dictionary<string, PendingOrder> _unresolvedRedeliveredOrders;

		private readonly HashSet<string> _recoveryGrantsInFlight;

		private bool _purchaseInFlight;

		private bool _awaitingIndeterminateResolution;

		private bool _measuringIndeterminateResolution;

		private bool _indeterminateTimedOut;

		private DateTime _indeterminateWaitStartedAtUtc;

		private DateTime _indeterminateWaitDeadlineUtc;

		private string _indeterminateOfferId;

		private string _indeterminateReason;

		private const int FallbackIndeterminateTimeoutSeconds = 10;

		private readonly Dictionary<string, ShopOfferData> _productIds;

		private ShopManager _shopManager;

		private SaveManager _saveManager;

		private AnalyticsManager _analyticsManager;

		private CommandManager _commandManager;

		private AppManager _appManager;

		private DialogManager _dialogManager;

		private SceneChangeManager _sceneChangeManager;

		private bool _restoreInProgress;

		private const string Environment = "production";

		public int Id => 0;

		public PurchaseUiFailKind LastPurchaseUiFailKind { get; private set; }

		public static string LastPurchasedProductId { get; private set; }

		public bool IsStoreReady => false;

		public event Action OnIAPInitialized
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

		public static event Action OnPurchaseSuccess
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

		public event Action OnIndeterminateWaitStarted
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

		public void Bind()
		{
		}

		public void Clear()
		{
		}

		public void Initialize()
		{
		}

		private void OnSceneChange(GameSceneType nextSceneType)
		{
		}

		[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__72))]
		private void InitializeAsync()
		{
		}

		[IteratorStateMachine(typeof(_003CInitializeProductsRoutine_003Ed__73))]
		private IEnumerator InitializeProductsRoutine()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CInitializeProducts_003Ed__74))]
		private void InitializeProducts()
		{
		}

		private void RequestProductFetch()
		{
		}

		private List<ProductDefinition> BuildProductDefinitions()
		{
			return null;
		}

		private void AttachStoreHandlers()
		{
		}

		private void DetachStoreHandlers()
		{
		}

		private void OnProductsFetched(List<Product> products)
		{
		}

		private void RequestPurchasesFetchAfterSaveLoaded()
		{
		}

		private void OnSaveLoadedRunPurchasesFetch()
		{
		}

		private void RetryUnresolvedRedeliveredOrders()
		{
		}

		private void OnProductsFetchFailed(ProductFetchFailed failure)
		{
		}

		private void OnPurchasesFetched(Orders orders)
		{
		}

		private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure)
		{
		}

		private void OnPurchaseConfirmed(Order order)
		{
		}

		private void OnStoreDisconnected(StoreConnectionFailureDescription failure)
		{
		}

		private bool IsStoreInitInProgress()
		{
			return false;
		}

		private void ScheduleStoreInitRetry(bool immediate = false)
		{
		}

		[IteratorStateMachine(typeof(_003CStoreInitRetryRoutine_003Ed__90))]
		private IEnumerator StoreInitRetryRoutine(float delaySeconds)
		{
			return null;
		}

		private void StopStoreInitRetryCoroutine()
		{
		}

		private void StopPurchaseAwaitingStoreReadyCoroutine()
		{
		}

		private void OnApplicationFocusInRetryStoreInit()
		{
		}

		private void FailStoreNotReady(ShopOfferData offer, Action onFail, Action onPurchaseStatusClosed)
		{
		}

		private void FailNoNetwork(ShopOfferData offer, Action onFail)
		{
		}

		[IteratorStateMachine(typeof(_003CPurchaseWhenStoreReadyRoutine_003Ed__96))]
		private IEnumerator PurchaseWhenStoreReadyRoutine(ShopOfferData offer, Action onSuccess, Action onFail, Action onPurchaseStatusClosed)
		{
			return null;
		}

		private void OnPurchaseDeferred(DeferredOrder order)
		{
		}

		private void OnPurchasePending(PendingOrder order)
		{
		}

		private PurchaseHandlingResult HandleProcessPurchase(PendingOrder order)
		{
			return default(PurchaseHandlingResult);
		}

		private PurchaseHandlingResult ProcessRedeliveredPurchase(PendingOrder order, string redeliveredProductId, string incomingTransactionId)
		{
			return default(PurchaseHandlingResult);
		}

		[AsyncStateMachine(typeof(_003CGrantRecoveredPurchaseIfValid_003Ed__101))]
		private void GrantRecoveredPurchaseIfValid(PendingOrder order, ShopOfferData offer, string redeliveredProductId, string incomingTransactionId, string currency, decimal price, ReceiptResponse receiptData, string trigger, bool userInitiated = false)
		{
		}

		private void ConfirmRecoveredOrder(PendingOrder order)
		{
		}

		private void CompleteUserInitiatedDeferredPurchase(bool granted)
		{
		}

		private void ReleaseUserInitiatedDeferredPurchase()
		{
		}

		private void TryRecoverConfirmedOrder(Order order)
		{
		}

		private bool IsAlreadyOwned(string productId)
		{
			return false;
		}

		private void RecordRecentPurchase(Order order)
		{
		}

		private static long GetPurchaseMs(Order order)
		{
			return 0L;
		}

		private static long? TryReadPurchaseMs(string source, Func<long?> read)
		{
			return null;
		}

		private static long? GetGooglePurchaseMs(string receipt)
		{
			return null;
		}

		private static long? GetApplePurchaseMs(string jws)
		{
			return null;
		}

		private static ReceiptResponse BuildReceipt(Order order, string transactionId)
		{
			return default(ReceiptResponse);
		}

		private static void SetOrderIds(ref ReceiptResponse receipt, Order order)
		{
		}

		private static string GetAnalyticsTransactionId(Order order)
		{
			return null;
		}

		private static string GetGoogleOrderId(Order order)
		{
			return null;
		}

		private static string GetSpecialOfferIdString(ShopOfferData offer, string productIdFallback = null)
		{
			return null;
		}

		private static long GetSpecialOfferIdLong(ShopOfferData offer, string productIdFallback = null)
		{
			return 0L;
		}

		private void OnPurchaseFailed(FailedOrder failedOrder)
		{
		}

		public void Purchase(ShopOfferData offer, Action onSuccess, Action onFail, Action onPurchaseStatusClosed = null)
		{
		}

		private bool TryResolveDeferredPurchaseForOffer(ShopOfferData offer, Action onSuccess, Action onFail, Action onPurchaseStatusClosed)
		{
			return false;
		}

		public void ClearCallbacksOfOwner(object owner)
		{
		}

		private static Action GuardAgainstDestroyedTarget(Action callback)
		{
			return null;
		}

		public void RestorePurchases()
		{
		}

		private void CompleteRestoreIfInProgress(bool success)
		{
		}

		public ShopOfferData GetActiveOffer()
		{
			return null;
		}

		public IReadOnlyList<Product> GetAllProducts()
		{
			return null;
		}

		public Product GetProduct(string productId)
		{
			return null;
		}

		public void ManualUpdate()
		{
		}

		private static Product GetOrderProduct(Order order)
		{
			return null;
		}

		private static string GetOrderProductId(Order order)
		{
			return null;
		}

		private static bool IsIndeterminateFailure(PurchaseFailureReason reason)
		{
			return false;
		}

		private void BeginIndeterminateResolutionWait(string offerId, string reason)
		{
		}

		private int GetIndeterminateTimeoutSeconds()
		{
			return 0;
		}

		private void ReleaseIndeterminateWaitAsFailed()
		{
		}
	}
}
