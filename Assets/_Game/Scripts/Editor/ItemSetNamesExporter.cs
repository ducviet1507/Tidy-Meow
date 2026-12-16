using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using TidyMeow.Services;
using UnityEditor;
using UnityEngine;

namespace TidyMeow.Editor
{
    /// <summary>
    /// Pulls the English item set names ("ROOM_ITEM_1383" -> "Fruit") out of the original I2Languages.asset
    /// into Resources/ItemSetNames.json, so the runtime needs no I2 Localization code.
    /// </summary>
    public static class ItemSetNamesExporter
    {
        private const string SourcePath = "Assets/Resources/I2Languages.asset";
        private const string OutputPath = "Assets/_Game/Resources/" + ResourcesItemCatalog.SetNamesResource + ".json";
        private const string TermPrefix = "- Term: ROOM_ITEM_";

        [MenuItem("Tidy Meow/Export Item Set Names")]
        public static void Export()
        {
            if (!File.Exists(SourcePath))
            {
                Debug.LogError($"[Tidy Meow] {SourcePath} not found, box labels will show set ids.");
                return;
            }

            // Each term: "- Term: X", "TermType", "Languages:", then one "- value" line per language; English is first.
            var names = new SortedDictionary<string, string>();
            var lines = File.ReadAllLines(SourcePath);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (!line.StartsWith(TermPrefix)) continue;
                string set = line.Substring(TermPrefix.Length).Trim();
                for (int j = i + 1; j < lines.Length && j < i + 5; j++)
                {
                    string value = lines[j].Trim();
                    if (!value.StartsWith("- ")) continue;
                    names[set] = Unquote(value.Substring(2).Trim());
                    break;
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            string json = JsonConvert.SerializeObject(names, Formatting.Indented);
            if (File.Exists(OutputPath) && File.ReadAllText(OutputPath) == json) return;
            File.WriteAllText(OutputPath, json);
            AssetDatabase.ImportAsset(OutputPath);
            Debug.Log($"[Tidy Meow] Exported {names.Count} item set names to {OutputPath}.");
        }

        private static string Unquote(string value) =>
            value.Length >= 2 && (value[0] == '\'' || value[0] == '"') && value[value.Length - 1] == value[0]
                ? value.Substring(1, value.Length - 2).Replace("''", "'")
                : value;
    }
}
