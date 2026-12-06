using PuzzleGame;

namespace ET.Client
{
    /// <summary>连接通关表现层与 ET 关卡会话，不在 MonoBehaviour 中保存业务实体。</summary>
    [ComponentOf(typeof(Scene))]
    public partial class LevelCompletionComponent : Entity, IAwake, IDestroy
    {
        public LevelCompletionView View;
        public int CompletedConfigId;
        public bool IsBusy;
    }
}
