using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TidyMeow.View
{
    public interface ILoadingView
    {
        void SetProgress(float value);
        void SetTip(string tip);
    }

    /// <summary>Loading screen in the Duet Cats style: cream background, paw pattern, bobbing cat, tip and progress bar.</summary>
    public class LoadingScreen : MonoBehaviour, ILoadingView
    {
        [SerializeField] private ProgressBar _bar;
        [SerializeField] private Text _loadingText;
        [SerializeField] private Text _tip;
        [SerializeField] private RectTransform _cat;

        private const string LoadingLabel = "Loading";
        private Tween _bob;

        private void Start()
        {
            if (_cat == null) return;
            float baseY = _cat.anchoredPosition.y;
            _bob = DOTween.To(() => 0f, y => _cat.anchoredPosition = new Vector2(_cat.anchoredPosition.x, baseY + y), 25f, 0.8f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        private void Update()
        {
            if (_loadingText == null) return;
            int dots = (int)(Time.unscaledTime * 3f) % 4;
            _loadingText.text = LoadingLabel + new string('.', dots);
        }

        public void SetProgress(float value) => _bar.SetProgress(value);

        public void SetTip(string tip) => _tip.text = tip;

        private void OnDestroy() => _bob?.Kill();
    }
}
