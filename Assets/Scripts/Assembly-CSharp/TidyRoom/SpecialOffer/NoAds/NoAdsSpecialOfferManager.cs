using System;
using System.Runtime.CompilerServices;
using Proto.TidyRoom.Backend;
using TidyRoom.Core.Managers;
using TidyRoom.Scenes.Home.Page.Shop;

namespace TidyRoom.SpecialOffer.NoAds
{
	public class NoAdsSpecialOfferManager : ASpecialOfferManager
	{
		private NoAdsSpecialOfferData _currentData;

		private SaveManager _saveManager;

		private AdManager _adManager;

		private NoAdsSpecialOfferDAO _dao;

		public override string ProductId => null;

		public NoAdsSpecialOfferData Data => null;

		public override int Id => 0;

		public override SpecialOfferType Type => default(SpecialOfferType);

		public static event Action OnOfferActivated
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

		public static event Action OnOfferPurchased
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

		public override void Bind()
		{
		}

		public override void Clear()
		{
		}

		public override void Initialize()
		{
		}

		public override bool ShouldShowInShop()
		{
			return false;
		}

		public override bool ShouldShowInMainScene()
		{
			return false;
		}

		public override void SetNewData<T>(T data)
		{
		}

		public override void UpdateData<T>(T data)
		{
		}

		public override ASpecialOfferData GetOfferData()
		{
			return null;
		}

		public override void SyncData<T>(T data)
		{
		}

		public override AOfferView InstantiateOfferEntryContainer(ShopOrigin origin)
		{
			return null;
		}

		public override long LoadLocalData()
		{
			return 0L;
		}

		public override bool IsEligible()
		{
			return false;
		}

		public override bool CheckOfferExpired()
		{
			return false;
		}

		public override void Expire()
		{
		}

		public override void Activate()
		{
		}

		public bool IsAvailable()
		{
			return false;
		}

		public static bool TryGetAvailable(out NoAdsSpecialOfferManager manager)
		{
			manager = null;
			return false;
		}

		public void OnPurchaseSuccess()
		{
		}
	}
}
