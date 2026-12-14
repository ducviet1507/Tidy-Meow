using Proto.TidyRoom.Backend;
using TidyRoom.Core.Managers;

namespace TidyRoom.SpecialOffer
{
	public class SpecialOfferDAO
	{
		private readonly SaveManager _saveManager;

		private SpecialOfferDataModel Data => null;

		public SpecialOfferDAO(SaveManager saveManager)
		{
		}

		public void SetId(SpecialOfferType offerType, long id)
		{
		}

		public bool TryGetId(SpecialOfferType offerType, out long value)
		{
			value = default(long);
			return false;
		}
	}
}
