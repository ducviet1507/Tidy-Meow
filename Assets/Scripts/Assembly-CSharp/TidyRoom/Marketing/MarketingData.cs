using System;
using Proto.TidyRoom.Backend;

namespace TidyRoom.Marketing
{
	[Serializable]
	public class MarketingData
	{
		public string SiteId;

		public string Campaign;

		public string CampaignId;

		public string AdName;

		public string AdId;

		public string AdType;

		public string Adset;

		public string Channel;

		public string AfStatus;

		public string MediaSource;

		public DateTime InstallTime;

		public DateTime ClickTime;

		public ShowInterstitialOverride InterstitialOverride;

		public bool ReceivedFromDataDb;

		public long InterstitialCpm;

		public void ApplyAttribution(Proto.TidyRoom.Backend.Marketing stored)
		{
		}
	}
}
