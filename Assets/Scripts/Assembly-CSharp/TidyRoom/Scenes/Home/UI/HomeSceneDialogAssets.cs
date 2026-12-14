using TidyRoom.Core.UI.Common.NewLevelsAreAvailable;
using TidyRoom.Core.UI.Common.NewLevelsAreComingSoon;
using TidyRoom.Scenes.Home.Page.Settings.DeleteAccount;
using TidyRoom.Scenes.Home.Page.Settings.Language;
using TidyRoom.SpecialOffer.NoAds;
using UnityEngine;

namespace TidyRoom.Scenes.Home.UI
{
	[CreateAssetMenu(fileName = "HomeSceneDialogAssets", menuName = "Pixel Crush/Scenes/Home Scene Assets")]
	public class HomeSceneDialogAssets : ScriptableObject
	{
		public NoAdsOfferDialog NoAdsOfferDialog;

		public NewLevelsAreAvailableDialog NewLevelsAreAvailableDialog;

		public NewLevelsAreComingSoonDialog NewLevelsAreComingSoonDialog;

		public DeleteAccountInfoDialog DeleteAccountInfoDialog;

		public DeleteAccountConfirmDialog DeleteAccountConfirmDialog;

		public LanguageDialog LanguageDialog;

		public LanguageConfirmDialog LanguageConfirmDialog;
	}
}
