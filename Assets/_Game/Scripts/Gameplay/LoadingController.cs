using System.Collections;
using TidyMeow.View;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TidyMeow.Gameplay
{
    public static class SceneNames
    {
        public const string Loading = "Loading";
        public const string Gameplay = "Gameplay";
    }

    /// <summary>Loads the next scene in the background while the loading screen shows a smoothed progress.</summary>
    public class LoadingController : MonoBehaviour
    {
        [SerializeField] private LoadingScreen _screen;
        [SerializeField] private string _nextScene = SceneNames.Gameplay;
        [SerializeField] private float _minDuration = 1.5f;
        [SerializeField, TextArea] private string[] _tips =
        {
            "Only the item on top can be picked. Clear what covers it first!",
            "Boxes on the belt show what they need. Watch the next ones too.",
            "Running out of time? Items fly back to their old spot, so remember where they were.",
            "A full shelf ends the level. Only pick what a box needs.",
        };

        private IEnumerator Start()
        {
            Application.targetFrameRate = 60;
            ILoadingView view = _screen;
            if (_tips.Length > 0) view.SetTip(_tips[Random.Range(0, _tips.Length)]);
            view.SetProgress(0f);

            var op = SceneManager.LoadSceneAsync(_nextScene);
            op.allowSceneActivation = false;

            // Display never runs ahead of the real load nor faster than _minDuration.
            float shown = 0f, elapsed = 0f;
            while (shown < 1f)
            {
                elapsed += Time.unscaledDeltaTime;
                float real = Mathf.Clamp01(op.progress / 0.9f);
                float target = Mathf.Min(real, elapsed / _minDuration);
                shown = Mathf.MoveTowards(shown, target, Time.unscaledDeltaTime * 2f);
                view.SetProgress(shown);
                yield return null;
            }
            op.allowSceneActivation = true;
        }
    }
}
