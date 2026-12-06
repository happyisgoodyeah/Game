using System;
using PuzzleGame;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LevelCompletionComponent))]
    [FriendOf(typeof(LevelCompletionComponent))]
    [FriendOf(typeof(LevelSessionComponent))]
    public static partial class LevelCompletionComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LevelCompletionComponent self)
        {
            GameObject prefab = Resources.Load<GameObject>("UI/LevelCompletion");
            if (prefab == null) throw new InvalidOperationException("缺少通关界面 Resources/UI/LevelCompletion.prefab");
            self.View = UnityEngine.Object.Instantiate(prefab).GetComponent<LevelCompletionView>();
            EntityRef<LevelCompletionComponent> selfRef = self;
            self.View.NextRequested += () =>
            {
                LevelCompletionComponent component = selfRef;
                component?.NextAsync().NoContext();
            };
            self.View.ReturnRequested += () =>
            {
                LevelCompletionComponent component = selfRef;
                component?.ReturnAsync().NoContext();
            };
            self.View.RetrySaveRequested += () =>
            {
                LevelCompletionComponent component = selfRef;
                component?.RetrySaveAsync().NoContext();
            };
        }

        [EntitySystem]
        private static void Destroy(this LevelCompletionComponent self)
        {
            if (self.View != null) UnityEngine.Object.Destroy(self.View.gameObject);
            self.View = null;
        }

        public static LevelCompletionComponent GetOrCreate(Scene scene)
        {
            Scene root = scene.Root();
            return root.GetComponent<LevelCompletionComponent>() ?? root.AddComponent<LevelCompletionComponent>();
        }

        public static void BlockGameplay(this LevelCompletionComponent self, int configId)
        {
            self.CompletedConfigId = configId;
            self.View.BlockGameplay();
        }

        public static void ShowResult(this LevelCompletionComponent self, bool saved)
        {
            self.View.Show(LevelNumber(self.CompletedConfigId), NextConfigId(self.CompletedConfigId) != 0, saved);
        }

        public static void ResetView(this LevelCompletionComponent self)
        {
            self.IsBusy = false;
            self.CompletedConfigId = 0;
            self.View.Hide();
        }

        /// <summary>按配置列表顺序查找，兼容非连续的关卡 ID；末关返回 0。</summary>
        public static int NextConfigId(int configId)
        {
            var levels = GridConfigCategory.Instance.DataList;
            for (int index = 0; index < levels.Count - 1; ++index)
                if (levels[index].Id == configId) return levels[index + 1].Id;
            return 0;
        }

        private static int LevelNumber(int configId)
        {
            var levels = GridConfigCategory.Instance.DataList;
            for (int index = 0; index < levels.Count; ++index)
                if (levels[index].Id == configId) return index + 1;
            return configId;
        }

        private static async ETTask RetrySaveAsync(this LevelCompletionComponent self)
        {
            if (self.IsBusy) return;
            self.IsBusy = true;
            EntityRef<LevelCompletionComponent> selfRef = self;
            try
            {
                SaveResult result = await self.Root().GetComponent<SaveManagerComponent>().SaveAsync();
                self = selfRef;
                if (self != null) self.View.SetSaveStatus(result == SaveResult.Success);
            }
            catch (Exception exception)
            {
                Log.Error(exception);
                self = selfRef;
                if (self != null) self.View.SetSaveStatus(false);
            }
            finally
            {
                self = selfRef;
                if (self != null) self.IsBusy = false;
            }
        }

        private static async ETTask ReturnAsync(this LevelCompletionComponent self)
        {
            if (self.IsBusy) return;
            self.IsBusy = true;
            EntityRef<LevelCompletionComponent> selfRef = self;
            try
            {
                await LevelSessionComponentSystem.GetOrCreate(self.Root()).ExitLevelAsync();
            }
            finally
            {
                self = selfRef;
                if (self != null) self.ResetView();
            }
        }

        private static async ETTask NextAsync(this LevelCompletionComponent self)
        {
            if (self.IsBusy) return;
            int nextId = NextConfigId(self.CompletedConfigId);
            if (nextId == 0) return;
            self.IsBusy = true;
            EntityRef<LevelCompletionComponent> selfRef = self;
            LevelSessionComponent session = LevelSessionComponentSystem.GetOrCreate(self.Root());
            EntityRef<LevelSessionComponent> sessionRef = session;
            long version = session.Version;
            try
            {
                self.View.BeginCover(LevelNumber(nextId));
                while (!self.View.IsCovered)
                {
                    await self.Root().GetComponent<TimerComponent>().WaitFrameAsync();
                    self = selfRef;
                    session = sessionRef;
                    if (self == null || session == null || session.Version != version || !self.IsBusy) return;
                }
                bool loaded = await session.EnterLevelAsync(nextId, true);
                self = selfRef;
                session = sessionRef;
                if (self == null || session == null || !self.IsBusy) return;
                // EnterLevelAsync 的 ClearLevel 恰好增加一次版本；外部退出或重入使本次结果失效。
                if (session.Version != version + 1)
                {
                    if (session.CurrentGrid.Entity == null) self.View.ShowLoadFailure();
                    return;
                }
                if (!loaded)
                {
                    self.View.ShowLoadFailure();
                    return;
                }
                version = session.Version;
                self.View.Reveal();
                while (!self.View.IsHidden)
                {
                    await self.Root().GetComponent<TimerComponent>().WaitFrameAsync();
                    self = selfRef;
                    session = sessionRef;
                    if (self == null || session == null || session.Version != version || !self.IsBusy) return;
                }
                self.CompletedConfigId = 0;
            }
            catch (Exception exception)
            {
                Log.Error(exception);
                self = selfRef;
                if (self != null && self.IsBusy) self.View.ShowLoadFailure();
            }
            finally
            {
                self = selfRef;
                if (self != null) self.IsBusy = false;
            }
        }
    }
}
