using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
[Obsolete("This class is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
public class ISAdQualityAndroidInitHandler : AndroidJavaProxy
{
	private const string IRON_SOURCE_AD_QUALITY_CLASS = "com.ironsource.adqualitysdk.sdk.unity.IronSourceAdQuality";

	private const string UNITY_IS_AD_QUALITY_INIT_LISTENER = "com.ironsource.adqualitysdk.sdk.unity.UnityISAdQualityInitListener";

	public event Action OnAdQualitySdkInitSuccess
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<ISAdQualityInitError, string> OnAdQualitySdkInitFailed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public ISAdQualityAndroidInitHandler()
		: base((string)null)
	{
	}

	[Preserve]
	public void adQualitySdkInitSuccess()
	{
	}

	[Preserve]
	public void adQualitySdkInitFailed(int adQualitySdkInitError, string errorMessage)
	{
	}
}
