using System;

[Obsolete("This interface is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
public interface ISAdQualityInitCallback
{
	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	void adQualitySdkInitSuccess();

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	void adQualitySdkInitFailed(ISAdQualityInitError adQualityInitError, string errorMessage);
}
