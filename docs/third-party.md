# 第三方内容登记

登记进入工程、构建或发布包的第三方代码、插件、工具包和素材。候选工具与参考作品不计入已引入内容。

## 工具与依赖

2026-12-21 首次导入，编辑器版本见 [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt)，直接与间接依赖见[清单](../Packages/manifest.json)和[锁文件](../Packages/packages-lock.json)。

| 项目 | 来源及用途 | 集成方式 |
| --- | --- | --- |
| Unity Editor 与 Windows Player | Unity Technologies，[官方归档](https://unity.com/releases/editor/archive) | 编辑器在本机独立安装，按 [Unity 条款](https://unity.com/legal/editor-terms-of-service/software) 使用。保留 Player 随附的许可声明 |
| Universal RP、Input System、Test Framework | Unity Technologies，Unity Package Manager。分别用于渲染、设备输入和测试 | 未修改包源代码。随包的 `LICENSE.md` 标注 [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license)。保留各包自身的第三方声明 |
| 引擎模块 | Unity 编辑器内置，音频、物理、图像、输入界面、序列化与截图 | 不单独复制或再分发包缓存。构建依赖由 Unity 解析 |

岛屿、草木、装饰、角色、武器、建筑、图标及着色器在本项目中编写，无外部模型或贴图。界面通过 Unity 动态字体接口请求操作系统已安装的字体，顺序见 [Interface.cs](../Assets/ReGame/Runtime/UI/Interface.cs)。仓库和 Player 不复制系统字体。独立规则检查需要本机 .NET 10 SDK，不把 SDK 随游戏分发。发布前复核实际 Player 依赖、授权与署名要求。

当前配乐、乐器与环境音效由项目内[音频代码](../Assets/ReGame/Runtime/Sound/)编写和合成。未引入外部曲谱、录音或采样库。

## 引入时记录

- **标识**。名称、版本或修订号、项目内路径、用途，以及进入编辑器、运行时或发行包的范围。
- **来源**。作者或权利人、原始发布页和获取日期。保存必须随附的许可证及署名文本，并在此链接具体位置。
- **权限**。核对修改、商用、公开源码仓库内再分发和随构建分发的条件。分别说明源文件、加工产物及演示截图是否允许公开。
- **变更**。记录转换、裁剪、重混或代码修订，以及升级和移除时需要检查的引用。

模型、纹理、动画、字体、音乐、音效、图标和测试夹具都适用。授权范围不清时先使用原创占位内容。仅允许随构建分发的素材不得直接提交到公开仓库。不要提交购买凭证、私密下载地址或访问令牌。

依赖版本由包清单和锁文件维护。这里链接对应清单并记录其授权信息。项目自身的发布许可见[待确认事项](decisions/review.md)。
