using System;
using System.Collections.Generic;

[Obsolete("This class is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
public class ISAdQualitySegment
{
	[Obsolete("This field is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public string name;

	[Obsolete("This field is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public int age;

	[Obsolete("This field is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public string gender;

	[Obsolete("This field is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public int level;

	[Obsolete("This field is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public int isPaying;

	[Obsolete("This field is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public double inAppPurchasesTotal;

	[Obsolete("This field is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public long userCreationDate;

	[Obsolete("This field is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public Dictionary<string, string> customs;

	[Obsolete("This constructor is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public ISAdQualitySegment()
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public void setCustom(string key, string value)
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public Dictionary<string, string> getSegmentAsDict()
	{
		return null;
	}
}
