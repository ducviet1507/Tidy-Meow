using System;
using UnityEngine;

[Obsolete("This class is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
public class ISAdQualityInitCallbackWrapper : MonoBehaviour
{
	private ISAdQualityInitCallback mCallback;

	private ISAdQualityAndroidInitHandler adQualityAndroidInitHandler;

	public ISAdQualityInitCallback AdQualityInitCallback
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void adQualitySdkInitSuccess()
	{
	}

	private void onAdQualitySdkInitFailed(ISAdQualityInitError sdkInitError, string errorMsg)
	{
	}

	private void registerAdQualityAndroidInitEvents()
	{
	}
}
