using System;
using System.Collections.Generic;
using Proto.TidyRoom.Backend;

namespace TidyRoom.SpecialOffer
{
	[Serializable]
	public class SpecialOfferDataModel
	{
		public Dictionary<SpecialOfferType, long> ActiveSpecialOffers;

		public void SetId(SpecialOfferType type, long id)
		{
		}
	}
}
