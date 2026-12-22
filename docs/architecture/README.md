# 架构说明

[入口场景](../../Assets/ReGame/Windrest.unity) 挂载 GameApp，运行时创建角色、镜头和浮岛。ReGame.Core 不依赖引擎，ReGame.Runtime 负责输入、运动、空间与渲染。ReGame.Editor 只负责编辑器构建。

## 从一次制造看职责

玩家在工作台点击“制作铁剑”。界面显示背包材料和配方要求，提交配方标识与数量。游戏规则核对工作台、配方解锁、材料和成品容量，计算完整变化。全部满足才扣除材料并交付成品。失败时保留原有物品，并向界面返回可解释的原因。声音、提示和角色动作跟随结果播放。

同一操作要能通过鼠标、触屏或自动化测试触发。换一种界面不需要重写配方校验。关闭面板、重复播放动画或切换镜头也不能再次发放物品。

## 依赖方向

```text
Desktop / touch input ──> Unity adapters ──> C# gameplay rules
UI / camera / animation <── read models and action results
Save and clock adapters ──> interfaces defined by gameplay needs
```

由 Unity 入口装配依赖。[Adventure](../../Assets/ReGame/Core/Adventure.cs) 独占角色的持久状态，通过深拷贝导入和导出 Profile。实例公开只读值和操作结果。建筑与生产操作在 [Construction.cs](../../Assets/ReGame/Core/Construction.cs) 内。单人文件适配器 [IslandStore](../../Assets/ReGame/Core/IslandStore.cs) 接收平台提供的目录与编解码函数，独立运行，不引用场景、UI 或 Unity API。

| 责任 | 持有或提供的内容 | 边界 |
| --- | --- | --- |
| 内容定义 | 物品、配方、技能、敌人和生产参数 | 用稳定标识关联。可用 ScriptableObject 编辑，运行中不把玩家状态写回定义 |
| 玩家与战斗 | 角色属性、生命、技能消耗、命中后的结算 | Unity 提供输入与空间查询结果。视角和动画不能重复结算伤害 |
| 背包与经济 | 物品数量、装备归属、金币、制造与买卖的变更 | 对跨背包与钱包的操作先做完整校验，失败时不能只改变一端 |
| 成长 | 技能经验、累计收集和已解锁内容 | 明确哪些来源计入收集。读档与移动已有物品不能重复触发解锁 |
| 岛屿与生产 | 建筑实例、放置约束、助手库存与结算进度 | 预览与实际放置共用判定规则。在线和离线产出共用容量与时间计算 |
| 平台与持久化 | 时钟、输入映射、版本化存档的读写与恢复 | 保存可恢复的数据，读写失败要可诊断。读档前检查版本与引用有效性 |

## 首批需要保护的行为

### 操作与显示

- PlayerInput 将实际键鼠输入转换成动作，GameApp 根据当前页面分发。打开菜单时停止角色与战斗操作，助手按现实时间计算。退出菜单时 ResumeInput 丢弃光标重新锁定时的位置变化，分别过滤延续的鼠标左键、交互键和拆除键长按。新的按下事件与移动、切换视角仍然有效。
- [旅行手册](../../Assets/ReGame/Runtime/Play/Handbook.cs)保留进入时的建造预览和战斗现场。[StudyTable](../../Assets/ReGame/Runtime/World/StudyTable.cs) 单独创建无碰撞模型，采集读取 Site 的次数与速度，搭屋展示 CabinPlan，助手展示 Rules 的产量与容量。[DodgeLesson](../../Assets/ReGame/Runtime/Play/DodgeLesson.cs) 用单独的 Life 练习闪避，仅读取角色属性，不调用消费或结算。关闭练习页时销毁模型，恢复场景光照和视角。
- [KeyMap](../../Assets/ReGame/Runtime/Play/KeyMap.cs) 按 Bind 序号保存 22 个字母位置。[Preferences](../../Assets/ReGame/Runtime/Play/Preferences.cs) 负责本机布局、镜头、音画设置的范围、写入和恢复。滑块、按钮和旧设置共用相同的数值范围。[PlayerInput](../../Assets/ReGame/Runtime/Play/PlayerInput.cs) 读取动作，Hot 和 MoveKeys 用当前映射生成提示。相同物理键负责多个页面的操作时共同引用同一个 Bind。游戏逻辑和岛屿存档不保存键码。
- [PhotoCamera](../../Assets/ReGame/Runtime/Play/PhotoCamera.cs) 在暂停时控制镜头，和旅人的位姿、视野与日照偏移分开。拍摄帧跳过界面绘制。[PhotoAlbum](../../Assets/ReGame/Runtime/Play/PhotoAlbum.cs) 只读写相册目录中的本游戏照片，按需解码当前一张，切换时释放纹理。岛屿存档和相册互不引用。
- Interface 管理像素对齐、文字和命中区域。Glyphs 生成带多级纹理的图标。界面只读取 Adventure 与当前场景的状态，不根据显示内容计算支付或产量。
- [SupplyPlan](../../Assets/ReGame/Core/SupplyPlan.cs) 根据图纸与存档状态给出下一步及当前缺口。提示层解析材料所在区域与场景目标。追踪只读现有规则，付款和产出仍由 Adventure 决定。
- 酿造批次和单件装备共用 Craft，先检查整批容量和材料。追踪数量属于 PlanTarget。SupplyPlan.RequiredFor 汇总当前步骤的需求，包含屋顶的前置构件。[PackingList](../../Assets/ReGame/Core/Storage.cs) 只计算仓库与背包之间的逐项转移。Adventure.Pack 在应用前复算，明细变化时保留原库存，要求重新确认。
- [CabinPlan](../../Assets/ReGame/Core/CabinPlan.cs) 在建筑列表的临时副本中依次检查七个构件，汇总缺项。图纸只在地块、朝向或进度版本变化时重算。预览根据正式建筑的占地暂时淡化自然资源，保留碰撞。实际放置、扣费、存档与自由建造共用一个入口。
- [Lighthouse](../../Assets/ReGame/Core/Lighthouse.cs) 从修复阶段和累计运单数推导助手上限、每条航线的材料与货款。Adventure 在一次操作中复核阶段、轮次与报价，检查背包和钱包后结算。存档保存阶段、交货次数和灯色。运行时 [LightStation](../../Assets/ReGame/Runtime/World/LightStation.cs) 据此显示断墙、塔楼、泊位或灯光。飞艇动画不参与结算。
- [Level](../../Assets/ReGame/Runtime/World/Level.cs) 在同一存档中首次到访时生成，离开后停用，关闭存档时一起释放。静态模型上传后释放 CPU 端的顶点副本，动态网格与网格碰撞体保留。访问边界见 [RFC 0003](../rfcs/0003-island-views.md)。
- World 下的 Site 和 Building 将目标、互动坐标、碰撞体与动画映射到场景。每个采集点保存自己的恢复时刻，再次到达时取消上一次未完成的挥击。Builder 将瞄准位置换算成格子，检查角色净空，预览与提交都调用相同的空间和规则判定。
- Structure 用同一份位置、方向和配色描述建筑。涂装只替换视图，保留构件编号和助手计时。[Cabin](../../Assets/ReGame/Runtime/Art/Cabin.cs) 提供配色和形状。固定路灯和玩家花灯共享八个照明位置，镜头附近优先。休息仅改变日照偏移和临时战斗状态。资源依赖游玩时间，助手使用 UTC 时间。
- 星核台以所有助手的实际库存为准。集中领取先按物品合并并核对总容量，再使用单台领取共用的取货与收集逻辑。预览、重复点击和涂装不会发放产物。
- Profiles 管理三个独立档案。失焦、暂停、出行和重要操作触发写盘，写入错误时保持内存中的进度，提示玩家检查并重试。验证版使用独立目录，不读取正式岛屿。
- [写盘冲突处理](../decisions/README.md#d025)由 Profiles 决定重试时机，IslandStore 在每次写盘前检查磁盘内容。另存时只重新读取目标空位，避免把原存档的并发版本误认成本窗口的写入基线。副本写入成功才切换当前档位。
- [Chimes](../../Assets/ReGame/Core/Chimes.cs) 为每座风铃分配稳定的位编号，Adventure 校验所在区域、收集进度和伙伴状态。档案中的编号不能随地图布局或手册顺序变化。第 1 版原件的保留方式见 [RFC 0002](../rfcs/0002-save-compatibility.md)。场景只负责选中、演奏、伙伴跟随与避让。
- [Loadout](../../Assets/ReGame/Core/Loadout.cs) 表示武器、护甲与饰品组合。Adventure.Project 只读计算常驻属性，Life 在此基础上叠加食物等临时效果。单件和整套换装共用 Equip 的归属检查。[FittingStage](../../Assets/ReGame/Runtime/World/FittingStage.cs) 在独立的无碰撞空间生成展示模型，不改动旅人的场景坐标。详见 [RFC 0005](../rfcs/0005-fitting-room.md)。
- [Life](../../Assets/ReGame/Core/Battle.cs) 管理一次出征的生命、冷却、技能和伤害。攻击先结算一次挥击，再由 [Enemy](../../Assets/ReGame/Runtime/World/Enemy.cs) 判定范围与视线。命中致死前调用 Adventure 的战利品操作，无法接收时保留最后一点生命。奖励不能由死亡动画触发。
- [Encounter](../../Assets/ReGame/Runtime/World/Encounter.cs) 持有敌人、波次与弹道。敌人蓄力时锁定目标，地面提示和判定读取同一组坐标和半径。法球按实际飞行路径检查遮挡。离场释放本场战斗，长期解锁与战果留在 Adventure。
- 神殿在进入祭坛后累计游戏步长，包含攻击停顿和波次间隔，打开菜单停止。最后一击把 [VaultFinish](../../Assets/ReGame/Core/Vault.cs) 的难度和用时一起传给 Adventure.Loot，先核对资格和容量，再更新物品、胜场、饰品和纪录。旧档无用时记录时保留普通胜场。蚀日指环的归属由星蚀胜场推导。
- [Soundscape](../../Assets/ReGame/Runtime/Sound/Soundscape.cs) 根据实际操作结果、敌人状态和位置混音。前后台两路配乐交叉淡入淡出，音效共用有限数量的声源。[Score](../../Assets/ReGame/Runtime/Sound/Score.cs) 在后台生成立体声样本，主线程把仍然匹配当前岛屿的结果交给 Unity。切岛、静音和播放失败均不参与规则结算。

### 飞行

- [FlightCourse](../../Assets/ReGame/Core/FlightCourse.cs) 定义各条航线及奖牌门槛。[Flight](../../Assets/ReGame/Core/Flight.cs) 以 120 Hz 积分，在跨越光环平面的瞬间插值。输入只改变横向、升降与加速，光环的相对位置不自动产生转向。Adventure.Land 在到达后更新历史，风帆外观与角色围巾由同一选择控制。
- [Piloting](../../Assets/ReGame/Runtime/Play/Piloting.cs) 暂停港口的步行控制，保留原来的关卡对象和位置。[Airway](../../Assets/ReGame/Runtime/World/Airway.cs) 持有空域、飞行员、光环、相机姿态与尾迹。每次重飞只重置一次飞行的数据和特效，返航销毁整个空域。飞行状态下的暂停与失焦停止推进，助手仍按存档时钟生产。

### 本岛地图

- [ChartGrid](../../Assets/ReGame/Runtime/World/ChartGrid.cs) 负责从世界 XZ 平面映射到北向地图，按岛屿地形、吊桥跨度和码头碰撞体判断坐标。[ReliefChart](../../Assets/ReGame/Runtime/Art/ReliefChart.cs) 逐行生成不含交互对象的底图。每个区域首次访问分帧准备，上传后不保留 CPU 像素，退出存档时释放纹理。
- [IslandChart](../../Assets/ReGame/Runtime/World/IslandChart.cs) 每次打开时重新枚举现有地点。列表优先选择最近可用目标，地图支持指定同类的其他对象。临时路标用当前关卡对象引用，检查其是否存在和可用。换岛时清除路标，材料计划和风铃追踪单独保留。地图只在当前区域选择目标，跨岛移动仍由群岛航图处理。

### 七点的灯

[PrismBoard](../../Assets/ReGame/Core/PrismBoard.cs) 以固定行序给镜片编号，档案中的位表示相对初始朝向是否旋转过。入射光经过镜面时交换两个方向分量，斜杠还会反转符号。用经过的格子集合去重星晶，并从光路上找出第一块偏离标准解的镜片。实际光路满足出口与星晶条件即可通关，不要求摆法与标准解完全相同。

首次修复通过 Adventure 写入，练习仅在 [Clockwork](../../Assets/ReGame/Runtime/Play/Clockwork.cs) 中调用同一套光路规则。地图、准星与对话共用 ClockKeeper 的位置。只有点灯后的晚霞港会生成 [灯会场景](../../Assets/ReGame/Runtime/World/LanternFestival.cs)。灯笼和烟花各使用一个静态批次，由着色器计算上升与散落。退出档位时随岛屿回收。见 [RFC 0006](../rfcs/0006-lantern-hour.md)。

### 印章与风车

[Passport](../../Assets/ReGame/Core/Passport.cs) 以累计成就计算每枚印章的进度。手记、展柜和星仪共用这些结果。[StampGuide](../../Assets/ReGame/Runtime/Play/StampGuide.cs) 在档案发生变化后显示新印章，沿用旅程页、群岛航图与本岛地图的标记。跨岛标记只在确认对应目的地时生效。

[MillGallery](../../Assets/ReGame/Runtime/World/MillGallery.cs) 只在室内存活。进馆时暂时停用家园，复用角色控制器。查看展品时用独立镜头，禁止角色移动。离馆时先停用室内碰撞，再恢复户外角色位置、视角和灯光，释放临时场景。见 [RFC 0007](../rfcs/0007-passport.md)。

### 潮汐铸炉

[Adventure](../../Assets/ReGame/Core/TideRun.cs) 创建当前挑战。TideRun 持有路线、已击败的敌群位置、符板进度和计时，完成前一间后才获得对应祝福。[TideHazard](../../Assets/ReGame/Core/TideHazard.cs) 记录预警出现时的攻击范围，命中时使用同一快照。挑战实例、房间和敌人位置共同标识一份掉落。过期或已经结算的请求无效。普通战利品沿用原有入口，海龙胜利、星核和路线时间一并结算。

[Life](../../Assets/ReGame/Core/Battle.cs) 读取当前挑战中的祝福和档案选择的武技。玩家切换武技后仍使用同一个冷却。场景决定敌人位置、遮挡和方向，规则判定龙息射程。只有胜场、各路线最佳用时、已访问区域和武技写入档案。离开挑战会清除祝福和当前路线。参见 [RFC 0008](../rfcs/0008-tideforge.md)。

[TideHall](../../Assets/ReGame/Runtime/World/TideHall.cs) 复用一张平地和环形护栏。选择时仅启用出口和对应拱门，开战后关闭它们，按需载入各房间布景。清场后先回到岔路入口再恢复门的碰撞体。[TideEncounter](../../Assets/ReGame/Runtime/World/TideEncounter.cs) 按规则顺序生成敌人，符板按实际接地位置充能。战斗计时使用游戏步长，机关与敌人共用战斗停顿。红圈判定、描边与安全提示使用同一份几何参数。近景特效在贴近镜头时淡出，避免第一人称站在喷口中时看不到退路。

### 测试边界

- **建造**。角色脚下和已有建筑占用的空间不能重复放置。预览转为正式放置时重新核对资源和位置，拒绝时不扣材料。
- **离线生产**。相同的存档和时间输入应得到相同结果。库存和结算进度一起保存。回拨、连续重载和写入失败不能凭空多发一轮资源。
- **存档恢复**。用独立测试存档验证保存、关闭、重进和旧版本迁移。写入中断时应保留最近的有效存档。无法识别的数据在确定恢复办法前保留原件。
- **跨平台与联机**。先验证单人规则。未来多人由服务端校验影响共享世界的动作。客户端只提交意图，不能直接指定结算后的金币、掉落或权限。具体网络技术和账号模型仍[待讨论](../decisions/review.md)。

工程约束见[协作指南](../../AGENTS.md)。需要变更模块边界、公共契约或兼容策略时，按[设计提案说明](../rfcs/README.md)记录取舍。
