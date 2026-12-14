using System;

[Obsolete("This class is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
public class ISAdQualityConfig
{
	private string userId;

	private bool userIdSet;

	private bool testMode;

	private ISAdQualityInitCallback adQualityInitCallback;

	private ISAdQualityLogLevel logLevel;

	private string initializationSource;

	private bool coppa;

	private ISAdQualityDeviceIdType deviceIdType;

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public string UserId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool UserIdSet => false;

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public bool TestMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public ISAdQualityLogLevel LogLevel
	{
		get
		{
			return default(ISAdQualityLogLevel);
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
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

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public string InitializationSource
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public bool Coppa
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public ISAdQualityDeviceIdType DeviceIdType
	{
		get
		{
			return default(ISAdQualityDeviceIdType);
		}
		set
		{
		}
	}

	[Obsolete("This constructor is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public ISAdQualityConfig()
	{
	}
}
