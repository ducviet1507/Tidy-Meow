using System;
using Proto.TidyRoom.Backend;
using TidyRoom.Core.Shop.Offer;

namespace TidyRoom.SpecialOffer
{
	[Serializable]
	public abstract class ASpecialOfferData : ShopOfferData
	{
		public long SpecialOfferId;

		public DateTime StartTime;

		public DateTime EndTime;

		public bool IsPermanent;

		public abstract SpecialOfferType Type { get; }

		protected ASpecialOfferData(string offerId, string priceText, Proto.TidyRoom.Backend.SpecialOffer data)
			: base(null, null)
		{
		}

		public ASpecialOfferData()
			: base(null, null)
		{
		}

		protected ASpecialOfferData(string offerId, string priceText)
			: base(null, null)
		{
		}

		public virtual bool IsExpired()
		{
			return false;
		}

		public virtual bool IsActive()
		{
			return false;
		}
	}
}
