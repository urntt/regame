# 开发指南

[协作约定](../../AGENTS.md) · [当前进度](../handoff.md) · [架构草案](../architecture/README.md)

## 当前可做的工作

文档工作只需要 Git 和 UTF-8 文本编辑器。运行原型需要 [ProjectVersion.txt](../../ProjectSettings/ProjectVersion.txt) 指定的 Unity Editor、有效的本机许可、Windows Standalone 支持和 Git。技术选型见 [D008](../decisions/README.md#d008)。首次导入需要解析 Unity 包。

首次取得工作副本时，在目标目录的上一级运行以下命令。已有本地仓库时跳过这一步。

```sh
git clone --branch feat/windrest https://github.com/urntt/regame.git
cd regame
```

在仓库根目录检查分支、工作区、远端和最近一次提交。

```sh
git status --short --branch
git remote -v
git log -1 --oneline
```

阅读[项目交接](../handoff.md)与本次改动对应的权威文档。先查看已有差异，避免把他人的改动带入本次提交。

## 文档与提交前检查

1. 从 README 检查读者能否找到入口。涉及文档移动或标题改名时检查相对链接、页内锚点和大小写。核对中英文版本与当前功能状态。
2. 用 `git status --short --untracked-files=all` 核对未跟踪文件。审查工作区差异，按路径或区块暂存本次变更。
3. 运行以下命令，确认暂存文件、内容与换行。初次提交没有父提交，`git diff --cached` 仍可用于审查。

```sh
git diff --check
git diff --cached --stat
git diff --cached --check
git diff --cached
git ls-files --eol
```

4. 对照[提交与交付约定](../../AGENTS.md#git-与交付)核对身份、提交信息和验证结论。提交后重新检查状态。推送后用 `git fetch origin`、`git status --short --branch` 和远端提交记录核实同步结果。

## Unity 工程

工程位于仓库根目录，入口为 `Assets/ReGame/Windrest.unity`。Windows 脚本自动查找 Hub 安装位置或用户的 ReGameToolchain 目录。自定义安装使用 `UNITY_EDITOR` 指定 Unity.exe 的绝对路径。批处理前先关闭同一目录的编辑器。

构建脚本见 [unity.ps1](../../scripts/unity.ps1)。Review 目标输出到 `Builds/Review/`，用于 [review.ps1](../../scripts/review.ps1) 的实际窗口验证。运行时保持窗口可见。Windows 目标输出到 `Builds/Windows/`，不编译测试控制逻辑。记录保存在本地 `Artifacts/`。

- **版本与导入**。提交 `ProjectSettings/ProjectVersion.txt`、`Packages/manifest.json`、包锁文件、必要设置、`Assets/` 和对应的 `.meta`。用干净克隆重新导入，确保不依赖本机绝对路径和缓存，确认没有意外差异。
- **资源**。从 Git 差异核对新增、移动和删除的资产及目录。检查 GUID、场景和 Prefab 引用。记录第三方依赖与素材的[来源及授权](../third-party.md)。
- **本地与 CI**。在实际工程中验证编辑器路径、项目路径、目标平台、返回码和测试报告位置。将可复现命令写回本页，让本地和 CI 调用同一套检查。单独记录需要许可证和图形设备的任务。

## 规则与验证

[共享规则用例](../../Assets/ReGame/Tests/EditMode/RuleCases.cs) 分别由 Unity EditMode 和 [.NET 10 控制台](../../tests/Rules/Rules.csproj) 执行。运行时使用两种 JSON 编解码器，各自在独立临时目录验证实际写盘和恢复。结果见[项目交接](../handoff.md)。

以下命令从仓库根目录运行。第一条需要 .NET 10 SDK。Unity 项目不依赖系统安装的 .NET SDK。

```powershell
dotnet run --project tests/Rules -c Release
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/unity.ps1 -Task EditMode
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/unity.ps1 -Task PlayMode
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/unity.ps1 -Task Review
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/review.ps1 -Run tour -Scene tour -Width 1366 -Height 768
```

PlayMode 在独立的虚拟输入运行时注入键盘和鼠标状态。空间用例直接调用 Unity 碰撞、角色控制器与遮挡查询，另对五个区域的出生点做检查。用例见 [PlayMode](../../Assets/ReGame/Tests/PlayMode/)，结果写入 `Artifacts/PlayMode.xml`。这些检查可以在无图形界面的编辑器内运行。

### 在窗口中复验

用 [Windows 运行测量](performance.md)复现帧间隔、进程内存和切岛耗时。日常功能检查与性能测量分开运行。

用 `-Scene manual` 检查 F1 旅行手册。空档试采五种资源、分步搭屋、预览助手等级和演练反击，检查角色、建筑、库存与世界时间。之后预置材料，检查锁定的选址、继续真建造以及长按跨过菜单时的拆除保护。对照 `wood.png`、`house-en.png`、`helper-en.png`、`timing.png`、`success.png`、`preserved.png`。

用 `-Scene settings` 核对中英文设置、点击滑块两端、越界拖动和模拟失焦，检查垂直同步与固定上限互斥、左右肩、自由取景、反转和退出提示的返回路径。对照 `ring.png`、`settings-en.png`、`left.png` 和 `right.png`。只调整独立进程的帧率，不改用户的系统偏好。

用 `-Scene controls` 从标题和暂停进入设置，核对更换字母、保留键、冲突预览、取消、模拟失焦、重置以及中英文提示。对照 `swap.png`、`changed-en.png`、`first-steps.png`、`manual-en.png` 与 `album-keys.png`。键鼠状态由 PlayMode 虚拟设备覆盖，窗口检查通过动作和页面事件驱动。本机的个人设置不参与测试。

用 `-Scene crossings` 验证切岛、同区域重访和两个存档交替进入。检查未完成的采集、资源恢复、门与灯光、风铃、敌人重置、建造预览回收和回到标题后的场景释放。原型存档由验证构建单独创建。

用 `-Scene lettering` 在已安装中文字体的 Windows 上验证逐帧准备字形、中英切换、准备期间的启程按钮和首次绘制。对照 `map.png`、`bag.png` 以及神殿的中英界面。每次在同样的窗口尺寸下启动新进程，以免重复访问字体缓存。

用 `-Scene storage` 在隔离目录连续写入 420 次，并用独立文件句柄模拟短暂和持续锁冲突。另一个存档写入者会在当前窗口保存前更新磁盘。核对暂停菜单、重试、另存、空位被抢先占用、全部占满和重开。该用例会有预期的保存警告，其他用例出现相同警告会判为失败。

每次先构建 Review。建议每轮使用新名称，方便比较截图和日志。单项参数可选 `tour`、`ui`、`field`、`build`、`battle` 和 `port`，分别检查运动、菜单与语言、采集与背包、建造、战斗和港口。`build`、`battle` 会预置部分材料。`port` 先验证新档交易，最后用单独的星核验证稀有物品出售。

`battle` 会分别验证站在预警内、跑出范围和闪避迎击。检查 `riposte-ready.png` 的倒计时、`riposte.png` 的增伤反馈和 `blade-1.png` 至 `blade-3.png` 的连击动作。

`tideforge` 先检查未解锁状态，再给测试档补充材料和神殿胜场，合成破晓装备。检查走到拱门与 N 快捷选路、站上符板、机关伤害、第一和第三人称预警、拍照、退出、战败重试、四条路线通关、龙息命中和共用冷却、重开与纪录。查看 `crossroads.png`、`trap-Sluice.png`、`first-Maelstrom.png`、`dragon-Scald.png`、`exhale.png`、`won-0.png` 和 `records.png`。首次进入后 N、M 和 F2 分别可检查房间、离开代价和暂停取景。

`trial` 预置材料和遗迹守卫战果，锻造二阶装备后从普通神殿开始。逐项核对锁定、通关、航图选难度、暂停、战败、重试、星蚀的两种预警、首次奖励、装备指环、重开和切回普通。时间是模拟输入的行动时长。

`photo` 在验证目录中的独立相册读写，覆盖变焦、光照预览、两种快门、翻页、空目录、损坏图片与无法写入。检查 `viewfinder.png`、`valley.png`、`golden.png`、`night.png` 和 `ambush.png`，确认网格与操作提示没有出现在保存的照片中。此场景故意用普通文件挡住相册目录，会记录一次拍摄失败的警告。

使用 `-Scene audio` 可以在静音状态下检查 48 个音效、五首区域配乐、音乐切换、方向提示与音量设置。需要可用的音频设备。它不能代替实际试听。使用 `-Scene plans` 检查最低采集量建家时的材料提示、追踪屋顶、制作的前置条件、选择目的地、矿石定位与取消追踪。

使用 `-Scene chimes` 从空存档徒步寻找三座岛上的八座风铃，检查路标切换、互动距离、重复鸣响、两位摊主的区分、提前领奖限制、收集完成后的领养和伙伴休息选择。用不同宽高比对照 `pip-near.png` 与 `pip-third.png`，留意伙伴是否挡住准星、穿墙或遮住交互提示。

使用 `-Scene home` 检查两个建造栏、配色、带床小屋的台阶门口、休息选项和灯光。用例预置材料及一颗星核，用游戏操作建造、换色、升级、通过星核台领取不同产物，并从主菜单重载。对照 `lagoon-day.png`、`lagoon-night.png` 和中英文面板。

用 `-Scene cabin` 检查从新档步行采集到进入小屋。用例测试首登提示、两种视角、选址时保留树木碰撞、占地冲突、材料不足与续建、门和台阶通行以及读档。查看 `site.png`、`outline.png`、`blocked.png`、`short.png` 与 `complete.png`，核对平面图和实际入口。

用 `-Scene beacon` 验证从出生点沿西北吊桥步行前往灯塔和返程。检查旧塔时不可修复。用例随后提供测试资源和一次首领胜利，验证修复确认与取消、三期工程、交货、灯色、拍照和读档。比较 `ruin.png`、`upgrade-0.png` 至 `upgrade-2.png`、`orders.png`、`panorama.png` 和 `fifth-helper.png`，确认塔顶、泊位、无界面的照片及第五个助手的布局。

用 `-Scene flight` 到晚霞港步行登上码头，验证失焦、重飞、放弃、切换视角、漏环与拍照。飞行回放从当前光环位置推算方向，将操作换成与键盘相同的归一化输入。对照 `hangar.png`、`cockpit.png`、`Gorge-4.png`、`Gorge-4-photo.png`、`report-en.png`、`return.png`，查看急降时的视野、无界面的照片和读档后的围巾。

用 `-Scene lanterns` 步行找三位守镜人，复验地图、鼠标与键盘、提示、复位、暂停、读回中途盘面、练习、跨岛指路、敲钟和跨档隔离。提示驱动解题，用例不能衡量难度。对照 `kitten.png`、`tavi.png`、`camp-en.png`、`quarry.png`、`festival.png` 与 `lights-0.png` 至 `lights-3.png`。确认飞行和试穿不会把灯会切回黄昏。

用 `-Scene gallery` 先从空档按手记指引跨岛回家，步行到风车，检查空展台、失焦、离馆与位置恢复。再读取独立的满收藏测试档，步行到全部展台，检查切换、相册和二次进馆。核对 `empty.png`、`arrival.png`、`passport.png`、`tour.png`、`orrery.png`、`piece-*.png` 和 `pip.png`。满收藏档用于验证显示与可达性，获取过程由各玩法分别验证。

用 `-Scene fitting` 验证从空档预览未获得的装备、旋转缩放、拍照、复位、追踪和取消。再用受控材料与战果验证工作台入口、整套换装、生命上限、重开、镜头恢复和星蚀暂停。对照 `locked.png`、`dawn.png`、`wind.png`、`iron-en.png`、`blade.png` 和 `armor.png`。

用 `-Scene workshop` 验证追踪五瓶药剂、采集、分批酿造、仓库预览与确认、前置装备、切换语言和重开。工作台和箱子使用受控材料与位置，红莓通过采集获得。检查 `short.png`、`batch.png`、`partial.png`、`store.png`、`withdraw-en.png` 和 `max-en.png`。

用 `-Scene atlas` 验证地图投影、临时路标、设施等级与拆除、清除后恢复材料追踪、采集与耗尽、手动选中矿点和跨岛释放。工坊部分预置物资和位置，神殿部分提供守卫战果。对照 `home.png`、`resources.png`、`quay.png`、`ore-en.png`、`temple.png`，记录日志中 `prepared` 每次分帧绘制的峰值，以及 `atlas` 打开界面时同步操作的耗时。

从空档完整游玩与重进使用相同的 `-Run`。第二条命令按第一条命令留下的标识找到测试档，模拟离开一段时间，不修改电脑时钟。不要把旧场景的截图误当作最新证据。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/review.ps1 -Run expedition -Scene journey -Width 1366 -Height 768
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/review.ps1 -Run expedition -Scene resume -Width 1366 -Height 768
```

[首次旅程用例](../../Assets/ReGame/Runtime/Review.Journey.cs)用角色移动、准星、建造操作、战斗和菜单完成目标。它知道资源坐标和敌人蓄力时机，以固定步长执行输入。结果能验证资源预算、控制逻辑和路线连通性。真人探索耗时、难度及操作体验需要独立观察。两个进程的日志分别是 `Artifacts/expedition/Player.log` 和 `Resume.log`。确认退出码、断言及 `ReGame: review complete.`，并查看输出的 PNG。

按下表选择测试层次。

| 层次 | 代表场景 | 需要保留的证据 |
| --- | --- | --- |
| 纯 C# 规则 | 材料不足不能制造、领取奖励不重复、时钟回拨不增产 | 输入数据、断言和失败样例 |
| Unity EditMode | 内容标识唯一、配方引用完整、旧资源字段迁移成功 | 编辑器版本、用例与测试报告 |
| Unity PlayMode | 视角切换、碰撞、建造预览、进入副本再回岛 | 场景、操作序列、结果与异常日志 |
| Windows Player | 键鼠手感、镜头遮挡、实际退出再读档、首轮时长 | 构建标识、设备、操作步骤和录屏或测量结果 |
| 浏览器与移动设备 | 输入映射、窗口变化、后台恢复和本地持久化 | 浏览器或系统版本、设备和未覆盖范围 |

使用[PR 模板](../../.github/pull_request_template.md)整理目的、变化和验证证据。测试失败时记录复现条件、预期与实际结果。无需把含有用户路径或凭据的原始日志提交到仓库。
