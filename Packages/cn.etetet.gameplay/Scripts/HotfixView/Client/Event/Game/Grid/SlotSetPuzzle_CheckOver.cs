using System;
using ET.Client;

namespace ET
{
    [Event(SceneType.StateSync)]
    [FriendOf(typeof(LevelSessionComponent))]
    public class SlotSetPuzzle_CheckOver : AEvent<Scene, SlotSetPuzzle>
    {
        protected override async ETTask Run(Scene scene, SlotSetPuzzle data)
        {
            Slot slot = data.slot;
            if (slot == null || slot.IsDisposed)
            {
                return;
            }
            Grid grid = slot.GetParent<Grid>();
            if (grid == null)
            {
                return;
            }
            LevelSessionComponent session = LevelSessionComponentSystem.GetOrCreate(scene);
            if (session.CurrentGrid.Entity != grid || session.IsLoading || session.IsCompleting || session.IsReturning || session.IsCompleted)
            {
                return;
            }

            if (grid.CheckGameOver())
            {
                session.IsCompleting = true;
                session.IsCompleted = true;
                EntityRef<LevelSessionComponent> sessionRef = session;
                EntityRef<Grid> gridRef = grid;
                long version = session.Version;
                Log.Info("当前关卡完成");
                try
                {
                    LevelCompletionComponent completion = LevelCompletionComponentSystem.GetOrCreate(scene);
                    completion.BlockGameplay(grid.Config().Id);
                    // 等待最后一次放置的六帧云尘和枕头回弹完成，再执行通关收尾。
                    await scene.Root().GetComponent<TimerComponent>().WaitAsync(450);
                    session = sessionRef;
                    grid = gridRef;
                    if (session == null || grid == null || session.Version != version)
                    {
                        return;
                    }
                    //写序列化文件并保存到本地
                    var saveManager = grid.Root().GetComponent<SaveManagerComponent>();
                    var playerData = saveManager.GetPlayerDataComponent();
                    if (!playerData.CheckLevelPass(grid.Config().Id))
                    {
                        playerData.PassLevel(grid.Config().Id);
                    }
                    // 与“下一关”按钮使用相同的配置顺序，避免非连续 ID 解锁到不存在的关卡。
                    int nextId = LevelCompletionComponentSystem.NextConfigId(grid.Config().Id);
                    if (nextId != 0) playerData.UnlockLevel(nextId);
                    SaveResult result;
                    try
                    {
                        result = await saveManager.SaveAsync();
                    }
                    catch (Exception exception)
                    {
                        Log.Error(exception);
                        session = sessionRef;
                        if (session != null && session.Version == version)
                            LevelCompletionComponentSystem.GetOrCreate(session.Root()).ShowResult(false);
                        return;
                    }
                    if (result != SaveResult.Success)
                    {
                        Log.Error($"关卡进度保存失败: {result}");
                    }
                    session = sessionRef;
                    if (session == null || session.Version != version)
                    {
                        return;
                    }
                    // 保留完成的 Grid，等待玩家选择下一关或返回选关。
                    LevelCompletionComponentSystem.GetOrCreate(session.Root()).ShowResult(result == SaveResult.Success);
                }
                finally
                {
                    session = sessionRef;
                    if (session != null && session.Version == version)
                    {
                        session.IsCompleting = false;
                    }
                }
            }

            await ETTask.CompletedTask;
        }
    }
}
