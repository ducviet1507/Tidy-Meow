using System.Runtime.CompilerServices;
using TMPro;

namespace TidyRoom.Core.Localization
{
	public class ScriptTextOrder : ITextPreprocessor
	{
		public static readonly ScriptTextOrder Instance;

		public static readonly ScriptTextOrder RightToLeft;

		private const string LogTag = "[ScriptTextOrder]";

		private const string ClustersPath = "LanguageFonts/Clusters";

		private static ClusterTable _clusters;

		private readonly bool _reversed;

		private readonly ConditionalWeakTable<string, string> _results;

		private static ClusterTable Clusters => null;

		private ScriptTextOrder(bool reversed)
		{
		}

		public static bool Contains(string text)
		{
			return false;
		}

		public string PreprocessText(string text)
		{
			return null;
		}
	}
}
