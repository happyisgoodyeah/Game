# AGENTS.md - PuzzleGame 开发指南

> **后续对话请默认使用中文表述**
> 基于 2026-10-29 的项目结构、程序集配置和核心源码核对，于 2026-10-31 恢复。源码、实际验证结果及用户最新要求优先于计划中的历史描述。

## 每个新会话的启动流程

1. 默认启用 `$caveman`。在首次实质回复前读取 `C:/Users/z/.codex/skills/caveman/SKILL.md`；如果技能目录变化，使用当前技能列表中的路径。仅精简聊天，文档、代码和注释仍使用正常、完整的表达。用户说 `stop caveman`、`normal mode` 或明确要求关闭时，本会话停用，下次新会话恢复默认。技能缺失时如实说明。
2. 开始本项目的新会话时，先读取 `C:/Users/z/Documents/Obsidian Vault/PuzzleGame/Scheme/开发计划.md`，再读取 `C:/Users/z/Documents/Obsidian Vault/PuzzleGame/Scheme/修改记录.md` 的最近记录。根据计划中的源码入口核对当前任务，不把未验证的计划当作已完成事实。
3. 若上述计划不存在，检查上一级目录的旧笔记 `C:/Users/z/Documents/Obsidian Vault/PuzzleGame/Scheme.md`、`TODO LIST.md` 和 `流程梳理.md`。如果路径不可访问，说明情况，继续可独立完成的工作，不假称已读取或更新。
4. 执行 `git status --short`，保留用户已有修改；按任务读取相关源码及更深层的 `AGENTS.md`。本指南不要求新会话重新扫描所有框架文件。

## Obsidian 计划与修改记录

- 规范目录为 `C:/Users/z/Documents/Obsidian Vault/PuzzleGame/Scheme/`，开发计划、修改记录和项目分析分别使用 `开发计划.md`、`修改记录.md`、`项目分析.md`。
- **按用户需要更新**：用户提出“记录修改”“更新 Scheme”“编写/更新开发计划”等要求时，汇总所要求范围内的全部实际修改，更新计划状态和下一步。普通编码会话仍先读取计划，但不默认每轮写入 Obsidian。
- 修改记录包含日期、需求、改动文件、行为变化、验证结果、遗留问题与下一步。记录跨会话范围时，结合 Git 历史和当前差异核实；无法确认的历史变更明确标为待核对。
- 计划区分“待开发”“已有实现，待验证”“已验证完成”“受阻”；只有源码实现不能等同于运行验证通过。计划中的待办不构成自动实施所有功能的授权。
- 保留旧笔记与已有记录，不覆盖用户内容。外部目录写入遵守当前文件权限；无法写入时保存工作区草稿并准确告知未同步。

## 技术基线与完整目录导航

- Unity：`ProjectSettings/ProjectVersion.txt` 指定 **6000.0.25f1**。部分包的 `package.json` 标注 `2022.3`，不代表项目编辑器版本。
- ET9 Package 架构，包含状态同步示例与客户端拼图业务；不是从零创建的独立服务端模板。
- `global.json` 指定 .NET SDK `9.0.0`，允许 `latestMajor` 滚动且不允许预览版；根 `Directory.Build.props` 指定 C# 11。单独工程可覆盖，例如 SourceGenerator 使用 C# 12。
- `GlobalConfig.asset` 位于 `Packages/cn.etetet.loader/Resources/`；分析时 `CodeMode: 3` 对应 `ClientServer`，`SceneName: StateSync`。

| 路径 | 内容与修改入口 |
| --- | --- |
| `Packages/cn.etetet.gameplay/` | 拼图业务、主菜单/选关/设置/存档 UI、资源与测试场景 |
| `Packages/cn.etetet.gamebase/` | 存档、玩家数据、拖拽、碰撞、音频、坐标工具 |
| `Packages/cn.etetet.core/`、`cn.etetet.loader/` | Entity/Fiber/ETTask/EventSystem、客户端启动、代码加载、F6/F7 与构建工具 |
| `Packages/cn.etetet.statesync/`、`cn.etetet.yiuistatesync/` | 四层程序集、状态同步示例、客户端和 UI 初始化集成 |
| `Packages/cn.etetet.sourcegenerator/` | Roslyn 分析器、实体与系统代码生成；诊断规则的权威来源 |
| `Packages/cn.etetet.yiuiframework/`、其他 `cn.etetet.yiui*` | YIUI 核心及本地化、红点、提示、特效、GM、异步列表等扩展 |
| `Packages/cn.etetet.yiuiluban/`、`cn.etetet.yiuilubangen/` | 配置生成工具、Excel 输入、生成的配置类及数据 |
| `Packages/cn.etetet.yooassets/`、`cn.etetet.hybridclr/`、`cn.etetet.memorypack/` | 资源加载/打包、热更新、序列化 |
| `Packages/cn.etetet.actorlocation/`、`netinner`、`router`、`login`、`http`、`proto` | 网络、路由、登录、HTTP 与协议基础；简称均指同前缀的包 |
| `Packages/cn.etetet.ai/`、`aoi`、`move`、`unit`、`numeric`、`recast`、`mathematics` | 行为、区域、移动、实体单位、数值、寻路及数学支持 |
| `Packages/cn.etetet.packagemanager/`、`startconfig`、`console`、`watcher`、`referencecollector`、`ui`、`com.etetet.init/` | 包管理、启动配置、命令行、进程支持、引用收集、UI 与项目初始化 |
| `Packages/cn.etetet.demores/`、`cn.etetet.yiui/`、`cn.etetet.excel/` | 示例资源、分析时的空目录和旧配置入口；目录存在不表示旧工具工程完整 |
| `Assets/` | 插件与示例资源、TMP、项目设置资源；业务代码主要在 Packages 中 |
| `ProjectSettings/`、`Scripts/`、`Book/` | Unity 设置、发布脚本、ET 设计文档；根 README 主要介绍上游 ET |
| `Library/`、`Temp/`、`obj/`、`Bin/`、`Logs/`、`Bundles/` | 缓存、构建产物或日志，不作为业务源码修改入口 |

以上包分组用于定位职责，不代表允许随意修改框架。优先在 gameplay/gamebase 内实现业务；涉及初始化、公共框架时先追踪实际调用链。

## 当前玩法与关键调用链

- 启动场景：`Packages/cn.etetet.loader/Scenes/Init.unity`，由 `ProjectSettings/EditorBuildSettings.asset` 启用。
- 初始化：`loader/Scripts/Loader/Client/Init.cs` 初始化资源和代码加载；`yiuistatesync/Scripts/HotfixView/Client/EntryEvent3_InitClient.cs` 创建 `SaveManagerComponent` 并初始化 YIUI。
- 正常选关入口：`gameplay/Scripts/HotfixView/Client/YIUISystem/GameMainPanel/LevelSlotComponentSystem.cs` 按 `gridConfigId` 创建 Grid，然后生成 Slot 和 Puzzle。另有 `EnterMapFinish_CreateGrid` 固定创建 1001 的场景事件，修改进入关卡流程时需核对两条路径。
- 放置：`DragPuzzleEnd_CheckSlot` 把世界坐标传给 `GridSystem.TryPlaceAndBindPuzzle`；`GridSystem` 验证范围、占位和可放置状态，`PuzzleSystem` 计算旋转后的覆盖位置。
- 旋转：`Click_PuzzleClick` 调用 `TryRotatePlacedPuzzle`；非法旋转回滚数据并播放摇晃，合法旋转更新绑定和视图。
- 通关：`SlotSystem.SetPuzzle` 发布 `SlotSetPuzzle`；`SlotSetPuzzle_CheckOver` 检查通关，调用 `PassLevel(grid.Config().Id)`、`SaveAsync()`，打开选关界面并释放 Grid。
- 选关刷新：`SelectLevelViewComponentSystem.YIUIOpen/RefreshSlots` 读取 `PlayerDataComponent` 的解锁与通关状态。上述通关与刷新已有源码，不应直接按旧 TODO 重写。
- 存档实现位于 `gamebase/Scripts/Hotfix/Share/SaveManagerComponentSystem*.cs`。路径由 HotfixView 设置为 `Application.persistentDataPath`；编辑器/Development Build 使用 MongoDB JSON，发布版使用 MemoryPack。`SaveAsync` 返回 `SaveResult`，调用方必须考虑失败结果。

## 快速命令

- `dotnet --list-sdks`：检查 SDK；需要符合 `global.json`。
- `dotnet build ET.sln`：完整解决方案编译；已有还原结果时可用 `dotnet build ET.sln --no-restore -v:q` 检查。
- Unity `ET/Loader/Compile`（F6）编译，`ET/Loader/Reload`（F7）热重载。编译失败时不继续声称热重载成功。
- 工程文件异常时检查 `ET/Loader/ReGenerateProjectFiles`、`ReGenerateProjectAssemblyReference` 和 `UpdateScriptsReferences`。这些菜单会生成/修改文件，先检查差异，不把执行菜单当作必然修复。
- Luban 配置生成使用 `ET/Excel/ExcelExporter`，其当前实现由 yiuiluban 提供；配置工具入口为 `ET/Luban 配置工具`。
- Unity Test Runner 用于现有测试。2026-10-29 扫描未发现 gameplay/gamebase 专用自动测试集；开始新任务时检查新增测试，第三方包测试不能代替玩法验证。

**历史构建基线（2026-10-29）**：`dotnet build ET.sln --no-restore -v:q` 因缺失 `Packages/cn.etetet.excel/DotNet~/ET.ExcelExporter.csproj` 和根 `ET.Excel.Editor.csproj` 报 `MSB3202`。这是当时文档修改前的已有问题，恢复文档时未重新执行构建；当前是否修复需按任务核对，不能据此报告全工程编译通过或仍失败。

## 修改与验证边界

- 先定位所在包、层、事件和配置来源，再改行为。不要直接编辑生成的根 `.csproj` 解决长期引用问题。
- `Scripts/{Model,Hotfix,ModelView,HotfixView}` 由 `.asmref` 归入对应 `ET.*` 程序集，不应仅按包的 `Runtime/GamePlay.asmdef` 或 `GameBase.asmdef` 判断业务层归属。引用来源还包括各包的 `packagegit.json`。
- 配置源主要在 `Packages/cn.etetet.yiuilubangen/Assets/Editor/Luban/`，gameplay 也包含 Base 定义。不要直接改 `yiuilubangen/CodeMode/Model/*/ConfigGen/` 或生成的数据充当修复。
- YIUI 手写逻辑在 `YIUISystem/`，生成绑定在 `YIUIGen/`。优先修改组件源、UI Prefab 和生成器输入，再重新生成绑定。
- Unity 资源及对应 `.meta` 一起维护，保留 GUID；避免无关场景、Prefab 或导入设置变化。
- 玩法修改至少核对：首次进入、拖拽吸附、越界/占位拒绝、四次旋转、非法旋转回滚、通关保存、返回选关与重启读档。非正方形网格、连续点击与重复通关需要覆盖。
- 存档修改需分别验证 JSON 与 MemoryPack，并考虑旧数据兼容、保存失败、重复写入及实体释放后的异步访问。
- 不以关闭分析器、扩大 `NoWarn`、批量添加 `[EnableClass]` 绕过规则。验证报告区分“检查了源码”“构建成功”“实际运行通过”；文档变更不要求新增业务测试。

## 项目结构

```
Packages/
├── cn.etetet.gameplay    # 游戏业务逻辑
├── cn.etetet.gamebase    # 游戏基础功能
└── cn.etetet.*          # ET框架/YIUI框架
```

## Package 分类

### cn.etetet.gameplay - 游戏业务逻辑
核心玩法：**网格拼图游戏**（拖拽拼图块到2D网格槽位）
- Grid - 2D网格容器
- Puzzle - 拼图实体
- Slot - 槽位

### cn.etetet.gamebase - 游戏基础功能
- Save - 存档系统
- Audio - 音频
- Drag - 拖拽组件

### cn.etetet.* - 框架包
- core/unit - 核心/实体
- ai/aoi/move - AI/区域/移动
- proto/memorypack - 协议/序列化
- yiui* - UI框架

## ET 限制分析器 (DiagnosticIds)

`Packages/cn.etetet.sourcegenerator/DotNet~/ET.SourceGenerator/Config/DiagnosticIds.cs` 定义 **33 个诊断 ID**：ET0001-ET0032 及 ET1001。诊断 ID 数不等于分析器类数；是否执行还取决于程序集和分析器注册条件。

除下表规则外，ET0002 约束实体字段访问（FriendOf），ET0004 约束 Hotfix 字段，ET0006 约束实体方法，ET0013 检查静态类循环依赖。修改前以对应 Analyzer 与规则实现为准。

### 程序集限制

| ID | 规则 |
|----|------|
| ET0005 | Hotfix程序集：只能声明含 `[EnableClass]` 的类或静态类 |
| ET0032 | Model/ModelView：禁止声明非实体类（除非加 `[EnableClass]`） |
| ET0022 | Server程序集：禁止引用 `ET.Client` 命名空间 |

### 实体类限制

| ID | 规则 |
|----|------|
| ET0003 | 禁止多层继承，需直接继承 Entity |
| ET0010 | 禁止声明委托字段/属性 |
| ET0020 | 禁止声明实体字段，需用 `EntityRef<T>` |
| ET0023 | LSEntity：禁止声明浮点数字段 |
| ET0027 | 实体类名HashCode禁止重复 |
| ET0028 | 禁止同时标记 `[Component]` 和 `[Child]` |
| ET0029 | 禁止声明为泛型实体类 |

### 实体操作限制

| ID | 规则 |
|----|------|
| ET0001 | AddChild类型约束：需用 `[ChildOf]` 标记父子关系 |
| ET0007 | 组件类型约束：需用 `[ComponentOf]` 标记父子关系 |
| ET0014 | Entity内禁止直接调用 Child/Component |

### 系统方法限制

| ID | 规则 |
|----|------|
| ET0024 | System必须有 `[EntitySystemOf]` 特性 |
| ET0025 | System方法必须在含 `[EntitySystemOf]` 的静态类中 |
| ET1001 | System方法必须在静态分部类中 |

### 异步方法限制

| ID | 规则 |
|----|------|
| ET0021 | 禁止 `async void`，必须 `async ETTask` |
| ET0008 | ETTask在非async方法需加 `.Coroutine()` |
| ET0009 | ETTask在async方法需加 `await` 或 `.Coroutine()` |
| ET0016 | 含CancelToken的async方法，await后必须判断 IsCancel |
| ET0017 | await表达式必须传入同一个CancelToken |
| ET0018 | CancelToken参数禁止默认值 |
| ET0019 | 含取消令牌参数的调用禁止遗漏或传 null；不是禁止所有参数传 null |

ET0016-ET0019 的取消令牌约定仍需遵守；2026-10-29 分析时 `ETCancellationTokenAnalyzer.Initialize` 中的方法分析注册被注释，不应声称这些检查一定随构建自动执行。使用现有 ETTask 上下文机制时按源码约定处理。

### 网络消息限制

| ID | 规则 |
|----|------|
| ET0030 | 消息类禁止声明实体字段 |

### 其他限制

| ID | 规则 |
|----|------|
| ET0011 | UniqueId值必须在约束区间内 |
| ET0012 | UniqueId禁止重复 |
| ET0015 | Static字段必须标记特性 |
| ET0026 | Entity内或含Entity参数的函数必须用Fiber日志 |
| ET0031 | 含 `[DisableNew]` 的类禁止用new创建 |

## 代码规范

### Entity 与 View 关系

Entity 和 EntityView 是父子关系，可通过任一方获取另一方：

```csharp
// Entity → View
PuzzleView view = puzzle.GetComponent<PuzzleView>();

// View → Entity
Puzzle puzzle = puzzleView.GetParent<Puzzle>();
```

**重要**: 方法参数只需传递其中一个，无需同时传递两者。在方法内部可通过上述方式获取另一方。

### FriendOf 访问权限

访问其他实体类的字段需要在 System 类上声明 `[FriendOf]` 特性：

```csharp
// GridSystem 需要访问 Puzzle.bindSlots 字段
[EntitySystemOf(typeof(Grid))]
[FriendOf(typeof(Slot))]
[FriendOf(typeof(Puzzle))]  // 访问 Puzzle 字段必须声明
public static partial class GridSystem
{
    // 现在可以访问 puzzle.bindSlots
}
```

**规则**: 如果 SystemA 需要访问 EntityB 的字段，必须在 SystemA 上声明 `[FriendOf(typeof(EntityB))]`。

### ET 四层架构调用规则

ET框架分为四层，下图表示允许的程序集依赖方向，而非生命周期执行顺序：

```
Hotfix     -> Model
ModelView  -> Model
HotfixView -> Hotfix + ModelView + Model
```

**调用规则**：
- Hotfix 层**禁止**调用 ModelView 层（如 PuzzleView、GridView、SlotView）
- Hotfix 层只能操作 Model 层的数据（Entity、Component）
- 新增 View 业务逻辑应在 HotfixView 层处理；当前 gamebase 的 ModelView 内已有 Drag 等历史 System，修改时遵循现有编译关系，不顺手扩大迁移范围
- HotfixView 层可以调用 Hotfix 层的方法

**错误示例**（Hotfix层调用View）：
```csharp
// ❌ 错误：Hotfix层直接获取View组件
PuzzleView puzzleView = puzzle.GetComponent<PuzzleView>();
```

**正确做法**：
```csharp
// ✅ 正确：Hotfix层只处理数据，View层通过参数传入
public static bool TryRotatePlacedPuzzle(this Grid self, Puzzle puzzle, int angle, FloatVector2 worldPosition, out IntVector2 gridPosition)

// HotfixView层调用时传入worldPosition
var worldPosition = puzzleView.transform.position;
FloatVector2 position = new FloatVector2(worldPosition.x, worldPosition.y);
grid.TryRotatePlacedPuzzle(puzzle, 90, position, out originPosition);
```

### 实体定义

```csharp
// 实体
using MemoryPack;

[MemoryPackable]
[ComponentOf(typeof(Scene))]
public partial class XxxComponent : Entity, IAwake { }

// 系统
[EntitySystemOf(typeof(XxxComponent))]
public static partial class XxxSystem
{
    [EntitySystem]
    private static void Awake(this XxxComponent self) { }
}

// 消息
[MessageHandler(SceneType.Map)]
public class C2M_XxxHandler : MessageLocationHandler<Unit, C2M_Xxx, M2C_Xxx> { }
```

- Entity基类 + partial class
- 按类型使用 `[MemoryPackable]`、`[MemoryPackOrder]`、`[MemoryPackInclude]` 与 Bson 标记；有序序列化成员的编号应唯一，修改时验证兼容性
- ETTask 异步（禁止async void）
- [MessageHandler] 网络消息
- EntityRef<T> 而非直接实体字段
- [ChildOf]/[ComponentOf] 标记父子关系
