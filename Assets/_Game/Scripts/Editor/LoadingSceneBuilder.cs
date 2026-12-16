using TidyMeow.Gameplay;
using TidyMeow.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static TidyMeow.Editor.EditorBuildUtil;

namespace TidyMeow.Editor
{
    /// <summary>Loading scene laid out like the Duet Cats loading screen (art copied to _Game/Art/Loading).</summary>
    public static class LoadingSceneBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/" + SceneNames.Loading + ".unity";
        private const string ArtFolder = "Assets/_Game/Art/Loading/";
        private static readonly Color Cream = new Color(1f, 0.9216f, 0.8314f);
        private static readonly Color PawTint = new Color(0.55f, 0.38f, 0.3f, 0.08f);

        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(Cream);

            var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            var canvas = CreateCanvas();
            var root = new GameObject("LoadingScreen", typeof(RectTransform));
            Stretch(root.GetComponent<RectTransform>(), canvas.transform);
            var screen = root.AddComponent<LoadingScreen>();

            Stretch(CreateImage("Background", root.transform, null, Cream).rectTransform, root.transform);
            CreatePawPattern(root.transform);

            var cat = CreateImage("Cat", root.transform, Load("LoadingCat"), Color.white);
            cat.preserveAspect = true;
            Place(cat.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 226f), new Vector2(700f, 628f));

            var tip = CreateText("Tip", root.transform, font, 52, TextBrown);
            tip.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            tip.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            tip.rectTransform.anchoredPosition = new Vector2(0f, -356f);
            tip.rectTransform.sizeDelta = new Vector2(-200f, 260f);

            var bar = CreateBar(root.transform, font, out var loadingText);

            Set(screen, "_bar", bar);
            Set(screen, "_loadingText", loadingText);
            Set(screen, "_tip", tip);
            Set(screen, "_cat", cat.rectTransform);

            var controller = new GameObject("Loading").AddComponent<LoadingController>();
            Set(controller, "_screen", screen);

            EditorSceneManager.SaveScene(scene, ScenePath);
            SetBuildIndex(ScenePath, 0);
        }

        // Same hierarchy/sizes as the Duet Cats "Loading Bar": 865x85 anchored bottom, bg 870x50, fill 865x45.
        private static ProgressBar CreateBar(Transform parent, Font font, out Text loadingText)
        {
            var root = new GameObject("Loading Bar", typeof(RectTransform));
            root.transform.SetParent(parent, false);
            Place(root.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 170f), new Vector2(865f, 85f));
            var bar = root.AddComponent<ProgressBar>();

            var bg = CreateImage("Background", root.transform, Load("LoadingBarBg"), Color.white);
            Place(bg.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(870f, 50f));

            var fill = CreateImage("Progress", root.transform, Load("LoadingBarFill"), Color.white);
            Place(fill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(865f, 45f));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 0f;

            loadingText = CreateText("Loading Text", root.transform, font, 64, TextBrown);
            Stretch(loadingText.rectTransform, root.transform);
            loadingText.rectTransform.anchoredPosition = new Vector2(0f, 108f);
            loadingText.text = "Loading";

            Set(bar, "_fill", fill);
            return bar;
        }

        private static void CreatePawPattern(Transform parent)
        {
            var paw = Load("Paw");
            var pattern = new GameObject("Pattern", typeof(RectTransform));
            Stretch(pattern.GetComponent<RectTransform>(), parent);

            var rng = new System.Random(7);
            const int cols = 5, rows = 9;
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                var image = CreateImage("Paw", pattern.transform, paw, PawTint);
                float offset = y % 2 == 0 ? 0f : 0.5f;
                var anchor = new Vector2((x + 0.25f + offset) / cols, (y + 0.5f) / rows);
                Place(image.rectTransform, anchor, Vector2.zero, new Vector2(110f, 110f));
                image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rng.Next(-35, 35));
            }
        }

        private static Sprite Load(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + name + ".png");
    }
}
