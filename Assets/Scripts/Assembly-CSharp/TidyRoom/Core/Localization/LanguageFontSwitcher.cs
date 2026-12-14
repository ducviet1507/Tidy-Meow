using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace TidyRoom.Core.Localization
{
	public static class LanguageFontSwitcher
	{
		private const string LogTag = "[LanguageFont]";

		private const string FontTerm = "DEFAULT_FONT";

		private const string DefaultFontPath = "TextMaterials/Bango Pro SDF";

		private const int SamplingPointSize = 48;

		private const int AtlasPadding = 7;

		private const int AtlasSize = 2048;

		private const int PreviewAtlasSize = 512;

		private static readonly HashSet<string> DigitsOnlyLanguages;

		private static readonly Dictionary<string, float> FontScales;

		private static readonly Dictionary<string, TMP_FontAsset> ScriptFonts;

		private static readonly Dictionary<string, TMP_FontAsset> LanguageFonts;

		private static readonly HashSet<TMP_FontAsset> LanguageFontSet;

		private static readonly HashSet<TMP_Text> PendingLookup;

		private static readonly List<TMP_Text> Pending;

		private static readonly ConditionalWeakTable<TMP_Text, object> Unkerned;

		private static readonly ConditionalWeakTable<TMP_Text, object> Previews;

		private static readonly Dictionary<string, TMP_FontAsset> PreviewScriptFonts;

		private static readonly Dictionary<string, TMP_FontAsset> PreviewLanguageFonts;

		private static readonly HashSet<TMP_Text> Applying;

		private static readonly ConditionalWeakTable<TMP_Text, object> ReportedStuck;

		private static TMP_FontAsset _defaultFont;

		private static List<TMP_FontAsset> _defaultFallbacks;

		private static TMP_FontAsset _currentFont;

		private static TMP_FontAsset _currentScriptFont;

		private static string _languageCode;

		public static void Initialize()
		{
		}

		private static void Shutdown()
		{
		}

		private static void OnPreWillRenderCanvases()
		{
		}

		private static void OnTextChanged(Object obj)
		{
		}

		private static void OnBeginContextRendering(ScriptableRenderContext context, List<Camera> cameras)
		{
		}

		private static void Apply(TMP_Text text)
		{
		}

		private static void ReportIfStuck(TMP_Text text)
		{
		}

		private static bool NeedsFont(TMP_Text text)
		{
			return false;
		}

		private static bool NeedsKerningSwitch(TMP_Text text)
		{
			return false;
		}

		private static bool NeedsDevanagariOrder(TMP_Text text)
		{
			return false;
		}

		private static void SwitchKerning(TMP_Text text)
		{
		}

		private static TMP_FontAsset CurrentFont()
		{
			return null;
		}

		private static bool SyncLanguage()
		{
			return false;
		}

		public static void SetPreviewFont(TMP_Text text, string languageName, string code)
		{
		}

		public static void SetMixedPreviewFont(TMP_Text text, string languageName, string code)
		{
		}

		private static TMP_FontAsset PreviewLanguageFont(string languageName, string code)
		{
			return null;
		}

		public static void ReleasePreviewFonts()
		{
		}

		private static TMP_FontAsset LanguageFont(string languageName, string code)
		{
			return null;
		}

		private static TMP_FontAsset LanguageScriptFont(string languageName, bool preview)
		{
			return null;
		}

		private static TMP_FontAsset BuildLanguageFont(string languageName, string code, bool preview)
		{
			return null;
		}

		private static TMP_FontAsset ScriptFont(string path, bool preview)
		{
			return null;
		}
	}
}
