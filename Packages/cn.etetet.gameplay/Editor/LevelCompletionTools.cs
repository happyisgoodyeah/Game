using System.IO;
using PuzzleGame;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace PuzzleGameEditor
{
    /// <summary>生成可在 Inspector 中调整的原生 uGUI 通关预制体，不修改 YIUI 生成绑定。</summary>
    public static class LevelCompletionTools
    {
        public const string Folder = "Packages/cn.etetet.gameplay/Resources/UI";
        public const string PrefabPath = Folder + "/LevelCompletion.prefab";
        private static readonly Color Ink = new Color32(49, 78, 66, 255);
        private static readonly Color Green = new Color32(79, 126, 103, 255);
        private static readonly Color Cream = new Color32(255, 250, 237, 255);

        [MenuItem("ET/Puzzle/Build completion UI")]
        public static void Build()
        {
            Directory.CreateDirectory(Folder);
            Sprite rounded = CreateRoundedSprite();
            Font font = AssetDatabase.LoadAssetAtPath<Font>(
                "Packages/cn.etetet.gameplay/Assets/GameRes/Font/AlibabaPuHuiTi-3-95-ExtraBold.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject root = new GameObject("LevelCompletion", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            try
            {
                root.layer = 5;
                Canvas canvas = root.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 30000;
                CanvasScaler scaler = root.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1280, 720);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
                Image dimmer = Image("InputBlocker", root.transform, null, Color.clear);
                Stretch(dimmer.rectTransform);
                dimmer.raycastTarget = true;
                RectTransform safe = Rect("SafeArea", root.transform);
                Stretch(safe);
                RectTransform result = Rect("Result", safe);
                result.sizeDelta = Vector2.zero;
                CanvasGroup group = result.gameObject.AddComponent<CanvasGroup>();
                Image shadow = Image("CardShadow", result, rounded, new Color32(24, 46, 35, 55));
                shadow.rectTransform.sizeDelta = new Vector2(628, 568);
                shadow.rectTransform.anchoredPosition = new Vector2(0, -9);
                Image card = Image("CompletionCard", result, rounded, Cream);
                card.rectTransform.sizeDelta = new Vector2(620, 560);
                // 点缀仅参与显示，不阻挡按钮或场景射线。
                Tile("PeachTile", card.transform, rounded, new Color32(241, 190, 149, 255), new Vector2(-231, 189), -16);
                Tile("MintTile", card.transform, rounded, new Color32(178, 207, 177, 255), new Vector2(233, 151), 18);
                Tile("ButterTile", card.transform, rounded, new Color32(235, 209, 133, 255), new Vector2(207, 217), -9);
                Image badge = Image("CompletionBadge", card.transform, rounded, new Color32(221, 236, 213, 255));
                badge.rectTransform.sizeDelta = new Vector2(88, 88);
                badge.rectTransform.anchoredPosition = new Vector2(0, 188);
                Image checkShort = Image("CheckShort", badge.transform, rounded, Green);
                checkShort.rectTransform.sizeDelta = new Vector2(13, 29);
                checkShort.rectTransform.anchoredPosition = new Vector2(-12, -4);
                checkShort.rectTransform.localRotation = Quaternion.Euler(0, 0, 43);
                Image checkLong = Image("CheckLong", badge.transform, rounded, Green);
                checkLong.rectTransform.sizeDelta = new Vector2(13, 48);
                checkLong.rectTransform.anchoredPosition = new Vector2(9, 3);
                checkLong.rectTransform.localRotation = Quaternion.Euler(0, 0, -40);
                Text title = Label("Title", card.transform, font, "拼图完成！", 42, Ink, new Vector2(0, 111), new Vector2(560, 65));
                Image pill = Image("LevelPill", card.transform, rounded, new Color32(241, 230, 206, 255));
                pill.rectTransform.sizeDelta = new Vector2(218, 38);
                pill.rectTransform.anchoredPosition = new Vector2(0, 54);
                Text level = Label("LevelLabel", pill.transform, font, "第 01 关 · 完成", 18, Ink, Vector2.zero, new Vector2(210, 36));
                Text body = Label("Description", card.transform, font, "每一块，都找到了自己的位置。", 21,
                    new Color32(113, 115, 96, 255), new Vector2(0, 1), new Vector2(560, 46));
                Text save = Label("SaveStatus", card.transform, font, "进度已保存", 17, Green,
                    new Vector2(0, -40), new Vector2(540, 36));
                Button next = Button("NextLevel", card.transform, rounded, font, "下一关  ›", Green, Cream, -116, 64);
                Button back = Button("ReturnToLevels", card.transform, rounded, font, "返回选关", new Color32(237, 233, 218, 255), Ink, -187, 50);
                Button retry = Button("RetrySave", card.transform, rounded, font, "重新保存", new Color32(250, 223, 198, 255), Ink, -238, 36);
                retry.GetComponentInChildren<Text>().fontSize = 17;
                Navigation(next, back, retry);
                Image wipe = Image("RightwardPage", root.transform, null, new Color32(224, 235, 211, 255));
                Stretch(wipe.rectTransform);
                wipe.raycastTarget = true;
                Image wipeTile = Image("PageMotif", wipe.transform, rounded, new Color32(193, 214, 178, 255));
                wipeTile.rectTransform.sizeDelta = new Vector2(160, 160);
                wipeTile.rectTransform.anchoredPosition = new Vector2(0, 100);
                wipeTile.rectTransform.localRotation = Quaternion.Euler(0, 0, 12);
                Text loading = Label("NextLevelMessage", wipe.transform, font, "新的拼图，正在等你", 36, Ink,
                    new Vector2(0, -22), new Vector2(600, 150));
                LevelCompletionView view = root.AddComponent<LevelCompletionView>();
                view.Bind(safe, card.rectTransform, group, title, level, body, save, next.GetComponentInChildren<Text>(),
                    next, back, retry, wipe.rectTransform, loading, dimmer);
                retry.gameObject.SetActive(false);
                wipe.gameObject.SetActive(false);
                root.SetActive(false);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                AssetDatabase.SaveAssets();
                Debug.Log("已生成通关界面：" + PrefabPath);
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static void Navigation(Button next, Button back, Button retry)
        {
            next.navigation = new Navigation { mode = UnityEngine.UI.Navigation.Mode.Explicit, selectOnDown = back, selectOnUp = back };
            back.navigation = new Navigation { mode = UnityEngine.UI.Navigation.Mode.Explicit, selectOnUp = next, selectOnDown = retry };
            retry.navigation = new Navigation { mode = UnityEngine.UI.Navigation.Mode.Explicit, selectOnUp = back, selectOnDown = back };
        }

        private static void Tile(string name, Transform parent, Sprite sprite, Color color, Vector2 position, float angle)
        {
            Image tile = Image(name, parent, sprite, color);
            tile.rectTransform.sizeDelta = new Vector2(37, 37);
            tile.rectTransform.anchoredPosition = position;
            tile.rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
        }

        private static RectTransform Rect(string name, Transform parent)
        {
            RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.gameObject.layer = 5;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            return rect;
        }

        private static Image Image(string name, Transform parent, Sprite sprite, Color color)
        {
            Image image = Rect(name, parent).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = sprite != null ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text Label(string name, Transform parent, Font font, string text, int size, Color color, Vector2 position, Vector2 dimensions)
        {
            Text label = Rect(name, parent).gameObject.AddComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAnchor.MiddleCenter;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.raycastTarget = false;
            label.rectTransform.anchoredPosition = position;
            label.rectTransform.sizeDelta = dimensions;
            return label;
        }

        private static Button Button(string name, Transform parent, Sprite sprite, Font font, string text, Color background, Color foreground, float y, float height)
        {
            Image image = Image(name, parent, sprite, background);
            image.raycastTarget = true;
            image.rectTransform.sizeDelta = new Vector2(480, height);
            image.rectTransform.anchoredPosition = new Vector2(0, y);
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.13f, 1.13f, 1.08f);
            colors.selectedColor = new Color(1.18f, 1.18f, 1.12f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
            colors.disabledColor = new Color(0.8f, 0.8f, 0.8f, 0.5f);
            button.colors = colors;
            Text label = Label("Label", button.transform, font, text, 24, foreground, Vector2.zero, new Vector2(450, height));
            label.supportRichText = false;
            return button;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static Sprite CreateRoundedSprite()
        {
            const int size = 96;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; ++y)
            for (int x = 0; x < size; ++x)
            {
                Vector2 point = new Vector2(Mathf.Abs(x - 47.5f), Mathf.Abs(y - 47.5f));
                float distance = (Vector2.Max(point - Vector2.one * 23.5f, Vector2.zero)).magnitude - 23;
                pixels[x + y * size] = new Color(1, 1, 1, Mathf.Clamp01(0.5f - distance));
            }
            texture.SetPixels(pixels);
            texture.Apply();
            string path = Folder + "/CompletionRounded.png";
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = Vector4.one * 26;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
