using Google.Protobuf;
using Proto.TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Core.Units;
using TidyRoom.Scenes.Home.Page.Shop;

namespace TidyRoom.SpecialOffer
{
	public abstract class ASpecialOfferManager : IManagerUnit, IInitializableUnit
	{
		private string _lastEligibilityReason;

		public bool IsExpiredAfterShown { get; protected set; }

		public bool IsActive { get; protected set; }

		public abstract string ProductId { get; }

		public abstract int Id { get; }

		public abstract SpecialOfferType Type { get; }

		protected string LogTag => null;

		protected bool NotEligible(string reason)
		{
			return false;
		}

		protected bool Eligible()
		{
			return false;
		}

		public abstract void Bind();

		public abstract void Clear();

		public abstract void Initialize();

		public abstract bool ShouldShowInShop();

		public abstract bool ShouldShowInMainScene();

		public abstract void SetNewData<T>(T data) where T : ASpecialOfferData;

		public abstract void UpdateData<T>(T data) where T : ASpecialOfferData;

		public abstract void SyncData<T>(T data) where T : IMessage;

		public abstract ASpecialOfferData GetOfferData();

		public abstract AOfferView InstantiateOfferEntryContainer(ShopOrigin origin);

		public abstract long LoadLocalData();

		public abstract bool IsEligible();

		public abstract bool CheckOfferExpired();

		public abstract void Expire();

		public abstract void Activate();
	}
}
