using TidyRoom.Analytics;
using TidyRoom.Core.Managers;
using TidyRoom.Managers;
using UnityEngine;

namespace TidyRoom.Scenes.Home.Page.Settings
{
	public class SettingsPage : BasePage
	{
		[SerializeField]
		private SpriteRenderer background;

		[SerializeField]
		private SpriteRenderer backgroundStars;

		[SerializeField]
		private SpriteRenderer headerBase;

		[SerializeField]
		private GameObject termsButtonsWithConsentsButtonContainer;

		[SerializeField]
		private GameObject termsButtonsWithoutConsentsButtonContainer;

		[SerializeField]
		private GameObject supportNotificationBadge;

		private const string LogTag = "[SettingsPage]";

		private const string SupportAddress = "support+tidyroom@circle.gs";

		private const string SupportAddressInMailto = "support%2Btidyroom@circle.gs";

		private const string SupportSubject = "Tidy Room Support Request";

		private const string DeleteAccountRequestTerm = "DELETE_ACCOUNT_SUPPORT_MESSAGE";

		private const string SupportLanguage = "English";

		private IAPManager _iapManager;

		private AdConsentManager _adConsentManager;

		private AnalyticsManager _analyticsManager;

		private HelpshiftManager _helpshiftManager;

		private DialogManager _dialogManager;

		private AppManager _appManager;

		private LoadingManager _loadingManager;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void SetSupportNotificationBadgeActive(bool active)
		{
		}

		public void OnConsentsButtonClicked()
		{
		}

		private void UpdateConsentsButtonVisibility(bool visible)
		{
		}

		public void OnRestorePurchaseClicked()
		{
		}

		public void OnLanguageClicked()
		{
		}

		private void OnLanguageSelected(string languageName, string code, string nativeName)
		{
		}

		private void ShowLoadingThenChangeLanguage(string languageName, string code)
		{
		}

		private void ChangeLanguage(string languageName, string code)
		{
		}

		public void OnSupportButtonClicked()
		{
		}

		public void OnDeleteAccountClicked()
		{
		}

		private void ShowDeleteAccountConfirm()
		{
		}

		private void SendDeleteAccountMail()
		{
		}

		private static string PlatformName()
		{
			return null;
		}

		private static void OpenMail(string url, string subject, string body)
		{
		}

		private static void ShowNoMailAppPopup()
		{
		}

		private void ShowEmailSupport()
		{
		}

		private static string EncodeUserIdForSupport()
		{
			return null;
		}

		public void OnTermsButtonClicked()
		{
		}

		public void OnPrivacyButtonClicked()
		{
		}
	}
}
