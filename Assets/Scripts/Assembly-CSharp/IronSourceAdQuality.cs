using System;
using UnityEngine;

[Obsolete("This class is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
public class IronSourceAdQuality : CodeGeneratedSingleton
{
	private static GameObject adQualityGameObject;

	private const string TAG = "IronSource AdQuality";

	private const bool DEBUG = false;

	protected override bool DontDestroySingleton => false;

	protected override void InitAfterRegisteringAsSingleInstance()
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static void Initialize(string appKey)
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static void Initialize(string appKey, ISAdQualityConfig adQualityConfig)
	{
	}

	public static void InitializeWithGameId(string gameId)
	{
	}

	public static void InitializeWithGameId(string gameId, ISAdQualityConfig adQualityConfig)
	{
	}

	private static void InitializeWithGameId(string gameId, string userId, bool userIdSet, bool testMode, ISAdQualityLogLevel logLevel, string initializationSource, bool coppa, ISAdQualityDeviceIdType deviceIdType, ISAdQualityInitCallback adQualityInitCallback)
	{
	}

	private static void Initialize(string appKey, string userId, bool userIdSet, bool testMode, ISAdQualityLogLevel logLevel, string initializationSource, bool coppa, ISAdQualityDeviceIdType deviceIdType, ISAdQualityInitCallback adQualityInitCallback)
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static void ChangeUserId(string userId)
	{
	}

	[Obsolete("This method has been deprecated and will be removed soon")]
	public static void SetUserConsent(bool userConsent)
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static void SendCustomMediationRevenue(ISAdQualityCustomMediationRevenue customMediationRevenue)
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static void setSegment(ISAdQualitySegment segment)
	{
	}
}
