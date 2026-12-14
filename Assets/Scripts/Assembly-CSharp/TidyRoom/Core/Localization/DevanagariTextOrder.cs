using TMPro;

namespace TidyRoom.Core.Localization
{
	public class DevanagariTextOrder : ITextPreprocessor
	{
		public static readonly DevanagariTextOrder Instance;

		public static readonly DevanagariTextOrder RightToLeft;

		private const char VowelSignI = '\u093f';

		private const char Nukta = '\u093c';

		private readonly bool _reversed;

		private DevanagariTextOrder(bool reversed)
		{
		}

		public static bool ContainsDevanagari(string text)
		{
			return false;
		}

		public string PreprocessText(string text)
		{
			return null;
		}

		private static string MoveSignsBeforeConsonants(string text)
		{
			return null;
		}

		private static string MoveSignsAfterConsonants(string text)
		{
			return null;
		}

		private static bool IsConsonant(char c)
		{
			return false;
		}
	}
}
