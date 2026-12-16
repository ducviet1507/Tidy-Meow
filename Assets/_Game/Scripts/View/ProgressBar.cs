using UnityEngine;
using UnityEngine.UI;

namespace TidyMeow.View
{
    /// <summary>Horizontal filled bar with an optional indicator riding its tip (same behaviour as Duet Cats' ProgressBar).</summary>
    public class ProgressBar : MonoBehaviour
    {
        [SerializeField] private Image _fill;
        [SerializeField] private RectTransform _indicator;

        public float Value { get; private set; }

        public void SetProgress(float value)
        {
            Value = Mathf.Clamp01(value);
            _fill.fillAmount = Value;
            if (_indicator == null) return;

            float width = _fill.rectTransform.rect.width;
            var pos = _indicator.anchoredPosition;
            pos.x = -width * 0.5f + width * Value;
            _indicator.anchoredPosition = pos;
        }
    }
}
