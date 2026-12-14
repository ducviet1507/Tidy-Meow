using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Proto.TidyRoom.Backend;
using TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.Managers;

namespace TidyRoom.SpecialOffer
{
	public class SpecialOfferContext : IManagerUnit, IInitializableUnit, ITickingUnit
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CProcessSpecialOffers_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SpecialOfferContext _003C_003E4__this;

			public bool shouldSync;

			private TaskAwaiter<GetUserSpecialOfferDataResponse> _003C_003Eu__1;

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
		private struct _003CRequestActiveSpecialOffers_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SpecialOfferContext _003C_003E4__this;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter<GetActiveSpecialOffersResponse> _003C_003Eu__2;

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
		private struct _003CRequestAndProcessSpecialOffers_003Ed__27 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SpecialOfferContext _003C_003E4__this;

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

		private const string LogTag = "[Offer]";

		private static readonly SpecialOfferType[] SupportedTypes;

		private static readonly Dictionary<SpecialOfferType, ASpecialOfferManager> Managers;

		private Dictionary<SpecialOfferType, ASpecialOfferData> _specialOfferData;

		private SpecialOfferDAO _specialOfferDAO;

		private SaveManager _saveManager;

		private CommandManager _commandManager;

		private SceneChangeManager _sceneChangeManager;

		private RemoteConfigManager _remoteConfigManager;

		private AppManager _appManager;

		public int Id => 0;

		public static bool IsInitialized { get; private set; }

		public static event Action OnSpecialOffersInitialized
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

		public static event Action OnSpecialOfferExpired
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

		public void ManualUpdate()
		{
		}

		public void Initialize()
		{
		}

		private void InitializeSpecialOffers()
		{
		}

		[AsyncStateMachine(typeof(_003CRequestAndProcessSpecialOffers_003Ed__27))]
		public Task RequestAndProcessSpecialOffers()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRequestActiveSpecialOffers_003Ed__28))]
		private Task RequestActiveSpecialOffers()
		{
			return null;
		}

		private void OnSceneChange(GameSceneType nextScene)
		{
		}

		private void OnApplicationFocus()
		{
		}

		private void CheckAllOffersEligibility()
		{
		}

		private ASpecialOfferManager CreateSpecialOfferManager(SpecialOfferType type)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CProcessSpecialOffers_003Ed__33))]
		private Task ProcessSpecialOffers(bool shouldSync)
		{
			return null;
		}

		private static void LogProcessedState(bool didSync)
		{
		}

		public static bool TryGetManager<T>(SpecialOfferType specialOfferType, out T manager) where T : ASpecialOfferManager
		{
			manager = null;
			return false;
		}

		public void RemoveSpecialOffer(SpecialOfferType specialOfferType, long specialOfferId)
		{
		}

		private bool TryRemoveExpiredSpecialOffer(SpecialOfferType specialOfferType, long specialOfferId, ASpecialOfferData specialOfferData, ASpecialOfferManager manager)
		{
			return false;
		}

		public bool TryGetSpecialOfferId(SpecialOfferType specialOfferType, out long id)
		{
			id = default(long);
			return false;
		}

		public static List<ASpecialOfferManager> GetActiveManagers()
		{
			return null;
		}
	}
}
