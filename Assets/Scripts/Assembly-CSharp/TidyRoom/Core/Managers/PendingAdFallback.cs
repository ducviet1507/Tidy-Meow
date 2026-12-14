using TidyRoom.Managers;

namespace TidyRoom.Core.Managers
{
	public class PendingAdFallback
	{
		public const float DefaultDisplayTimeoutSeconds = 5f;

		private const float CloseAfterResumeTimeoutSeconds = 2f;

		private const float MaxPendingSeconds = 120f;

		private readonly AppManager _appManager;

		private readonly bool _resumeClosesAd;

		private float _displayTimeoutSeconds;

		private float _displayWaitSince;

		private float _pendingSince;

		private float? _displayedAt;

		private bool _isOutOfFocus;

		private float? _resumedAt;

		public PendingAdFallback(AppManager appManager, bool resumeClosesAd)
		{
		}

		public void Start(float displayTimeoutSeconds = 5f)
		{
		}

		public void Stop()
		{
		}

		public void OnDisplayed()
		{
		}

		private void OnFocusOut()
		{
		}

		private void OnPause()
		{
		}

		private void OnResume()
		{
		}

		private void OnFocusIn()
		{
		}

		public string GetFallbackReason()
		{
			return null;
		}
	}
}
