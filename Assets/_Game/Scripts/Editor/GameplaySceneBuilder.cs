using System.Collections.Generic;
using TidyMeow.Data;
using TidyMeow.Gameplay;
using TidyMeow.Input;
using TidyMeow.Services;
using TidyMeow.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static TidyMeow.Editor.EditorBuildUtil;

namespace TidyMeow.Editor
{
    /// <summary>Creates theme/level assets and the gameplay scene from the original game's assets.</summary>
    public static class GameplaySceneBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/" + SceneNames.Gameplay + ".unity";
        private const string DataFolder = "Assets/_Game/Data";
        private const string ThemePath = DataFolder + "/GameTheme.asset";
        private const string LevelPath = DataFolder + "/Level_CatCafe.asset";
        private const string SpriteFolder = "Assets/Sprite/";
        private const string AudioFolder = "Assets/AudioClip/";

        public static void Build()
        {
            // NewScene unloads unused assets, so load the data assets after it.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var theme = LoadOrCreate<GameTheme>(ThemePath, FillTheme);
            FillTheme(theme);
            EditorUtility.SetDirty(theme);
            var level = LoadOrCreate<LevelConfig>(LevelPath, FillCatCafeLevel);
            FillCatCafeLevel(level);
            EditorUtility.SetDirty(level);
            ItemSetNamesExporter.Export();

            var camera = CreateCamera(theme.BackgroundColor);
            camera.orthographicSize = 5f;
            var root = new GameObject("Gameplay");
            var controller = root.AddComponent<GameplayController>();
            var input = root.AddComponent<PointerInput>();
            var audio = CreateAudio(root.transform);

            var room = new GameObject("Room").AddComponent<RoomView>();
            var content = new GameObject("Content").transform;
            content.SetParent(room.transform, false);
            var background = new GameObject("Background").AddComponent<SpriteRenderer>();
            background.transform.SetParent(content, false);
            Set(room, "_content", content);
            Set(room, "_background", background);

            // Original RoomHud: scale 1.5416, baskets at y -0.641, tray at y -1.189.
            var hudRoot = new GameObject("Hud").transform;
            hudRoot.localScale = Vector3.one * 1.5416f;
            var conveyor = new GameObject("Conveyor").AddComponent<ConveyorView>();
            conveyor.transform.SetParent(hudRoot, false);
            conveyor.transform.localPosition = new Vector3(0f, -0.641f, 0f);
            var shelf = new GameObject("Shelf").AddComponent<ShelfView>();
            shelf.transform.SetParent(hudRoot, false);
            shelf.transform.localPosition = new Vector3(0f, -1.189f, 0f);

            var hud = CreateTopBar(theme);
            // World-space dialog built at runtime from the theme (original LevelLose/WinDialog layout).
            var result = new GameObject("ResultPanel").AddComponent<ResultPanel>();

            Set(controller, "_level", level);
            Set(controller, "_theme", theme);
            Set(controller, "_camera", camera);
            Set(controller, "_input", input);
            Set(controller, "_audio", audio);
            Set(controller, "_room", room);
            Set(controller, "_conveyor", conveyor);
            Set(controller, "_shelf", shelf);
            Set(controller, "_hud", hudRoot);
            Set(controller, "_hudView", hud);
            Set(controller, "_top", hud.transform);
            Set(controller, "_result", result);

            EditorSceneManager.SaveScene(scene, ScenePath);
            SetBuildIndex(ScenePath, 1);
        }

        private static AudioService CreateAudio(Transform parent)
        {
            var go = new GameObject("Audio");
            go.transform.SetParent(parent, false);
            var service = go.AddComponent<AudioService>();
            var sfx = go.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            var music = go.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.volume = 0.5f;
            Set(service, "_sfxSource", sfx);
            Set(service, "_musicSource", music);
            return service;
        }

        // Original "Top": LevelNumber at (-1.57, 0.27), CoinCount at (1.51, 0.27); frames are GameplayLevelFrameHalf.
        private static HudView CreateTopBar(GameTheme theme)
        {
            var hud = new GameObject("Top").AddComponent<HudView>();
            var level = CreateLabel("LevelNumber", hud.transform, theme, new Vector2(-1.57f, 0.27f), 0.54f, 0f);
            var progress = CreateLabel("Progress", hud.transform, theme, new Vector2(1.51f, 0.27f), 0.6f, 0.12f);

            var icon = new GameObject("Icon").transform;
            icon.SetParent(progress.transform.parent, false);
            icon.localPosition = new Vector3(-0.42f, 0f, 0f);
            icon.localScale = Vector3.one * 0.42f;
            CreateHalf("Left", theme.BoxHalf, false, icon, LabelOrder + 2);
            CreateHalf("Right", theme.BoxHalf, true, icon, LabelOrder + 2);

            Set(hud, "_level", level);
            Set(hud, "_progress", progress);
            return hud;
        }

        private const int LabelOrder = 2900;

        private static TMPro.TMP_Text CreateLabel(string name, Transform parent, GameTheme theme, Vector2 pos, float halfWidth, float textX)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            foreach (var flip in new[] { false, true })
            {
                var sr = CreateHalf(flip ? "Right" : "Left", theme.LabelHalf, flip, root, LabelOrder);
                sr.drawMode = SpriteDrawMode.Sliced;
                sr.size = new Vector2(halfWidth, 0.36f);
            }
            // Original LevelNumber text: Bango Pro 1.75 at root scale 0.876, "Dark Blue Outline 2" material.
            float textWidth = halfWidth * 2f - 0.16f - Mathf.Abs(textX) * 2f;
            return TextFactory.CreateTmp("Text", root, theme.DisplayFont, theme.HudTextMaterial, "",
                new Vector3(textX, 0f, 0f), new Vector2(textWidth, 0.3f), 2.1f, Color.white, LabelOrder + 1);
        }

        private static SpriteRenderer CreateHalf(string name, Sprite sprite, bool flip, Transform parent, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(parent, false);
            sr.sprite = sprite;
            sr.flipX = flip;
            sr.sortingOrder = order;
            return sr;
        }

        private static void FillTheme(GameTheme theme)
        {
            theme.BoxHalf = LoadSprite("GameplayBlueBoxHalf");
            theme.BoxCoverHalf = LoadSprite("GameplayBlueBoxCoverHalf");
            theme.SlotHalf = LoadSprite("GameplayItemFrameHalf");
            theme.TrayHalf = LoadSprite("ItemBackground");
            theme.LabelHalf = LoadSprite("GameplayLevelFrameHalf");
            theme.Font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            theme.BoxPlateColor = new Color(0.86f, 0.94f, 1f);
            theme.BoxTextColor = new Color(0.11f, 0.23f, 0.47f);
            theme.Header = LoadSprite("MainHeaderBackgroundBlue");
            theme.RoundedRect = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            theme.Pixel = LoadSprite("1x1");
            theme.DialogGlow = LoadSprite("fx_glow_small");
            theme.LoseIcon = LoadSprite("BrokenHeartLevelEnd");
            theme.ButtonGreen = LoadSprite("PlayButton");
            theme.ButtonBackground = LoadSprite("PlayButtonBackground");
            theme.ButtonFrame = LoadSprite("PlayButtonFrame");
            DisplayFontBuilder.Fill(theme);
            theme.Music = LoadClip("InGameMusic");
            theme.Sfx = new[]
            {
                Clip(Sfx.Tap, "ShooterClickSFX"),
                Clip(Sfx.Blocked, "ShooterMisclickSFX"),
                Clip(Sfx.ToBox, "PixelHitSFX"),
                Clip(Sfx.ToShelf, "ButtonClickSFX"),
                Clip(Sfx.Ship, "RewardClaimSFX"),
                Clip(Sfx.Recycle, "ObstacleShrinkSFX"),
                Clip(Sfx.Win, "LevelWinSFX"),
                Clip(Sfx.Lose, "LevelLoseSFX"),
            };
        }

        // Drop zones traced on roombackgrounds/cat_cafe (1440x1560): rug, floor, sofa seat, counter top.
        private static void FillCatCafeLevel(LevelConfig level)
        {
            level.Background = "cat_cafe";
            level.Zones = new List<Rect>
            {
                new Rect(-450f, -600f, 700f, 300f),
                new Rect(150f, -420f, 350f, 200f),
                new Rect(-150f, -150f, 300f, 150f),
                new Rect(-650f, -80f, 350f, 150f),
                new Rect(230f, 170f, 320f, 90f),
            };
            // Boxes pick BoxCount of these sets; the rest only give decoys.
            level.ItemSets = new List<string>
            {
                "1383", "1384", "1085", "1091", "1106", "1176", "1231", "1240", // Fruit, Vegetable, Cushion, Book, Binoculars, Snack Bag, Vase, Tray
                "1053", "1054", "1056", "1087", "1292", "1333", "1336", "1162", // Donut, Cupcake, Cookie, Candle, Yarn Ball, Mug, Teapot, Flower Pot
            };
            level.BoxCount = 8;
            level.ItemsPerBox = 3;
            level.DecoyCount = 16;
        }

        private static Sprite LoadSprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + name + ".asset");

        private static AudioClip LoadClip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + name + ".ogg");

        private static SfxClip Clip(Sfx id, string name) => new SfxClip { Id = id, Clip = LoadClip(name) };
    }
}
