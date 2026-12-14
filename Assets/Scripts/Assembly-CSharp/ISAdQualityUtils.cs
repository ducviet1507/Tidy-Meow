using System;

[Obsolete("This class is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
public static class ISAdQualityUtils
{
	private static bool isDebugBuild;

	private static bool isDebugBuildSet;

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static void LogDebug(string tag, string message)
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static void LogError(string tag, string message)
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static void LogWarning(string tag, string message)
	{
	}

	[Obsolete("This method is deprecated and will be removed in version 10.0.0. A replacement API will be introduced in an upcoming minor release.")]
	public static string GetClassName(object target)
	{
		return null;
	}
}
