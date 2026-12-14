using TidyRoom.Analytics;
using TidyRoom.Core.Managers;

namespace TidyRoom.Scenes.Level.UI.Dialog.Unlock
{
	public class TrayUnlockDialog : BaseUnlockDialog
	{
		public override string Placement => null;

		public override string AdStatsPlacement => null;

		public override AdUnitId RewardedAdUnitId => default(AdUnitId);

		protected override SpendSourceType SpendSource => default(SpendSourceType);
	}
}
