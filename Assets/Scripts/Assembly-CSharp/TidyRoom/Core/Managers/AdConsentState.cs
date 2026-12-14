namespace TidyRoom.Core.Managers
{
	public readonly struct AdConsentState
	{
		public readonly bool GdprApplies;

		public readonly bool AdUserData;

		public readonly bool AdPersonalization;

		public readonly bool MaxHasUserConsent;

		public AdConsentState(bool gdprApplies, string purposeConsents)
		{
			GdprApplies = false;
			AdUserData = false;
			AdPersonalization = false;
			MaxHasUserConsent = false;
		}

		private static bool HasPurpose(string purposeConsents, int purpose)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
