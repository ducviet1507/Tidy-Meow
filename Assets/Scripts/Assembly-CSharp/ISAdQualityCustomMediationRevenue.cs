using System;

[Obsolete("This class is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
public class ISAdQualityCustomMediationRevenue
{
	private ISAdQualityMediationNetwork mediationNetwork;

	private ISAdQualityAdType adType;

	private double revenue;

	private string placement;

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public ISAdQualityMediationNetwork MediationNetwork
	{
		get
		{
			return default(ISAdQualityMediationNetwork);
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public ISAdQualityAdType AdType
	{
		get
		{
			return default(ISAdQualityAdType);
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public double Revenue
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public string Placement
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[Obsolete("This constructor is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public ISAdQualityCustomMediationRevenue()
	{
	}
}
