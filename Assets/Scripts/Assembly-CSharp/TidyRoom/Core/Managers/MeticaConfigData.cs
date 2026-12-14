using System;
using Newtonsoft.Json;

namespace TidyRoom.Core.Managers
{
	[Serializable]
	public class MeticaConfigData
	{
		private const string LogTag = "[MeticaConfigData]";

		private const float MinLoginWaitSeconds = 1f;

		private const float MaxLoginWaitSeconds = 30f;

		private const float MinInitTimeoutSeconds = 5f;

		private const float MaxInitTimeoutSeconds = 120f;

		public bool Enabled;

		public float LoginWaitSeconds;

		public float InitTimeoutSeconds;

		public string ApiKeyIos;

		public string ApiKeyAndroid;

		public string AppIdIos;

		public string AppIdAndroid;

		public string ExperimentId;

		[JsonIgnore]
		public string ApiKey => null;

		[JsonIgnore]
		public string AppId => null;

		[JsonIgnore]
		public bool HasKeys => false;

		public static MeticaConfigData Parse(string json)
		{
			return null;
		}

		private void Validate()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
