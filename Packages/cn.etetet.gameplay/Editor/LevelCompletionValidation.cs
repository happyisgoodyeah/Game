using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PuzzleGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PuzzleGameEditor
{
    /// <summary>独立验证通关界面的输入、焦点、状态、转场与多种屏幕尺寸，不读写玩家存档。</summary>
    public static class LevelCompletionValidation
    {
        private const string Output = "ArtOutput/LevelCompletion_20261114";
        private static int checks;

        [MenuItem("ET/Puzzle/Validate completion UI")]
        public static void Run()
        {
            Directory.CreateDirectory(Output);
            checks = 0;
            LevelCompletionTools.Build();
            EventSystem previous = EventSystem.current;
            EventSystem events = null;
            Scene scene = EditorSceneManager.NewPreviewScene();
            try
            {
                GameObject root = new GameObject("CompletionPreview");
                SceneManager.MoveGameObjectToScene(root, scene);
                Camera camera = new GameObject("Camera").AddComponent<Camera>();
                camera.transform.SetParent(root.transform, false);
                camera.transform.position = new Vector3(0, 0, -10);
                camera.orthographic = true;
                camera.scene = scene;
                events = new GameObject("Events", typeof(EventSystem)).GetComponent<EventSystem>();
                events.transform.SetParent(root.transform, false);
                events.SendMessage("OnEnable");
                EventSystem.current = events;
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(LevelCompletionTools.PrefabPath);
                Require(prefab != null, "通关预制体未生成。");
                LevelCompletionView view = UnityEngine.Object.Instantiate(prefab, root.transform).GetComponent<LevelCompletionView>();
                Canvas canvas = view.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1;
                canvas.sortingOrder = 30000;
                // PreviewScene 不自动执行 MonoBehaviour 生命周期，显式注册实际按钮回调。
                view.Initialize();
                CreateRoom(root.transform, camera, scene);
                Button next = view.transform.Find("SafeArea/Result/CompletionCard/NextLevel").GetComponent<Button>();
                Button back = view.transform.Find("SafeArea/Result/CompletionCard/ReturnToLevels").GetComponent<Button>();
                Button retry = view.transform.Find("SafeArea/Result/CompletionCard/RetrySave").GetComponent<Button>();
                RectTransform curtain = view.transform.Find("RightwardPage").GetComponent<RectTransform>();
                int nextClicks = 0;
                int backClicks = 0;
                int retryClicks = 0;
                view.NextRequested += () => { ++nextClicks; view.BeginCover(2); };
                view.ReturnRequested += () => ++backClicks;
                view.RetrySaveRequested += () => ++retryClicks;

                view.BlockGameplay();
                Require(view.State == LevelCompletionView.ViewState.Blocking, "最后放置反馈期间未锁定输入。");
                Require(!view.transform.Find("SafeArea/Result").gameObject.activeSelf, "结算卡提前显示。");
                view.Show(1, true, true);
                view.Advance(0.3f);
                Require(next.interactable && !retry.gameObject.activeSelf, "已保存状态的按钮错误。");
                Require(events.currentSelectedGameObject == next.gameObject, "打开时没有默认焦点。");
                Render(view, camera, 1280, 720, "completion-1280x720.png");
                AssertRaycastBlocks(view, events);
                AssertTextFits(view);

                next.onClick.Invoke();
                next.onClick.Invoke();
                Require(nextClicks == 1 && view.State == LevelCompletionView.ViewState.Covering, "下一关重复触发。");
                Require(!next.interactable && !back.interactable, "转场时按钮未禁用。");
                view.Advance(0.16f);
                Require(curtain.anchorMin.x > -1 && curtain.anchorMin.x < 0, "遮罩没有从左向右进入。");
                Render(view, camera, 1280, 720, "transition-cover.png");
                view.Advance(0.16f);
                Require(view.IsCovered && curtain.anchorMin.x == 0, "加载前遮罩未完整覆盖。");
                view.Advance(30);
                Require(view.IsCovered, "慢加载期间遮罩提前移开。");
                Render(view, camera, 1280, 720, "transition-loading.png");
                view.Reveal();
                view.Advance(0.19f);
                Require(curtain.anchorMin.x > 0 && curtain.anchorMin.x < 1, "遮罩没有向右离开。");
                Render(view, camera, 1280, 720, "transition-reveal.png");
                view.Advance(0.2f);
                Require(view.IsHidden && !view.gameObject.activeSelf, "转场后仍阻挡游戏。");

                view.BlockGameplay();
                view.Show(1, true, false);
                view.Advance(0.3f);
                Require(!next.interactable && retry.gameObject.activeSelf && back.interactable, "保存失败时未阻止下一关。");
                next.onClick.Invoke();
                Require(nextClicks == 1, "保存失败仍能继续下一关。");
                retry.onClick.Invoke();
                retry.onClick.Invoke();
                Require(retryClicks == 1 && !retry.interactable, "保存重试没有防重复。");
                view.SetSaveStatus(true);
                Require(next.interactable && !retry.gameObject.activeSelf, "重试成功后没有恢复。");
                view.SetSaveStatus(false);
                Render(view, camera, 1280, 720, "save-failure.png");

                view.Show(3, false, true);
                view.Advance(0.3f);
                Require(!next.gameObject.activeSelf && events.currentSelectedGameObject == back.gameObject, "末关仍显示下一关或焦点丢失。");
                Require(back.navigation.selectOnUp == back, "末关导航指向隐藏按钮。");
                Render(view, camera, 1280, 720, "all-completed.png");
                back.onClick.Invoke();
                Require(backClicks == 1, "返回选关事件未触发。");
                view.ShowLoadFailure();
                Require(back.interactable && !next.gameObject.activeSelf, "加载失败后无法返回。");
                Render(view, camera, 1280, 720, "load-failure.png");

                view.Show(1, true, true);
                view.Advance(0.3f);
                Render(view, camera, 720, 1280, "completion-720x1280.png");
                AssertCardInside(view, canvas);
                AssertTextFits(view);
                Render(view, camera, 2560, 1080, "completion-2560x1080.png");
                AssertCardInside(view, canvas);
                view.Hide();
                view.BlockGameplay();
                view.Show(1, true, true);
                Require(view.State == LevelCompletionView.ViewState.Result, "重复进入未复位。");
                view.BeginCover(2);
                view.gameObject.SetActive(false);
                view.SendMessage("OnDisable");
                Require(view.IsHidden, "外部退出没有清理转场状态。");

                File.WriteAllText(Output + "/ui-validation.json", "{\"ok\":true,\"checks\":" + checks +
                    ",\"resolutions\":[\"1280x720\",\"720x1280\",\"2560x1080\"]," +
                    "\"mode\":\"Unity preview scene, production UI and button callbacks\",\"etGameplayTested\":false}");
                Debug.Log($"通关界面独立验证通过：{checks} 项。");
            }
            finally
            {
                if (events != null) events.SendMessage("OnDisable");
                if (previous != null) EventSystem.current = previous;
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static void AssertRaycastBlocks(LevelCompletionView view, EventSystem events)
        {
            GraphicRaycaster raycaster = view.GetComponent<GraphicRaycaster>();
            raycaster.SendMessage("OnEnable");
            List<RaycastResult> hits = new List<RaycastResult>();
            raycaster.Raycast(new PointerEventData(events) { position = new Vector2(5, 5) }, hits);
            Require(hits.Any(hit => hit.gameObject.name == "InputBlocker"), "结算界面没有全屏输入阻挡。");
            Require(!view.GetComponentsInChildren<PuzzleInputPassthrough>(true).Any(), "结算界面错误地允许输入穿透。");
        }

        private static void AssertTextFits(LevelCompletionView view)
        {
            foreach (Text text in view.GetComponentsInChildren<Text>())
            {
                Require(text.preferredHeight <= text.rectTransform.rect.height + 1, "文字被垂直截断：" + text.name);
            }
        }

        private static void AssertCardInside(LevelCompletionView view, Canvas canvas)
        {
            RectTransform card = view.transform.Find("SafeArea/Result/CompletionCard").GetComponent<RectTransform>();
            Vector3[] corners = new Vector3[4];
            card.GetWorldCorners(corners);
            RectTransform root = canvas.GetComponent<RectTransform>();
            foreach (Vector3 corner in corners)
                Require(root.rect.Contains(root.InverseTransformPoint(corner)), "结算卡超出屏幕。");
        }

        private static void Render(LevelCompletionView view, Camera camera, int width, int height, string filename)
        {
            RenderTexture target = RenderTexture.GetTemporary(width, height, 24);
            RenderTexture previous = RenderTexture.active;
            try
            {
                camera.targetTexture = target;
                camera.aspect = (float)width / height;
                Canvas.ForceUpdateCanvases();
                view.SendMessage("ApplySafeArea");
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                Texture2D image = new Texture2D(width, height, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                image.Apply();
                File.WriteAllBytes(Output + "/" + filename, image.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(image);
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
            }
        }

        private static void CreateRoom(Transform root, Camera camera, Scene scene)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Packages/cn.etetet.gameplay/Resources/Grid/Grid1001.prefab");
            GameObject grid = UnityEngine.Object.Instantiate(prefab, root);
            grid.GetComponent<LevelSceneArt>().Configure(1001, camera);
            Transform slots = grid.transform.Find("SlotTransform");
            foreach (MonoBehaviour script in slots.GetComponents<MonoBehaviour>()) UnityEngine.Object.DestroyImmediate(script);
            for (int i = 0; i < 9; ++i)
            {
                GameObject slot = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Packages/cn.etetet.gameplay/Resources/Slot/Slot1001.prefab"), slots);
                slot.transform.position = new Vector3((i % 3 - 1) * 3, (1 - i / 3) * 3, 0);
                grid.GetComponent<LevelSceneArt>().ApplySlot(slot.transform, true);
            }
        }

        private static void Require(bool condition, string message)
        {
            ++checks;
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
