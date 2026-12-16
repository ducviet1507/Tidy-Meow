using TMPro;
using UnityEngine;

namespace TidyMeow.View
{
    /// <summary>Top bar on the original LevelNumber / CoinCount spots: level label left, shipped boxes right.</summary>
    public class HudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _level;
        [SerializeField] private TMP_Text _progress;

        public void SetLevel(int level) => _level.text = $"Level {level}";

        public void SetProgress(int shipped, int total) => _progress.text = $"{shipped}/{total}";
    }
}
