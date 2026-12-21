# 开发指南

[协作约定](../../AGENTS.md) · [当前进度](../handoff.md) · [架构草案](../architecture/README.md)

## 当前可做的工作

目前只需要 Git 和 UTF-8 文本编辑器即可参与文档与设计工作。仓库还没有 Unity 工程、运行入口、测试程序集或 CI 工作流。不要将空目录当作已经建好的工程打开。候选环境见 [D003](../decisions/README.md#d003)。

首次取得工作副本时，在目标目录的上一级运行以下命令。已有本地仓库时跳过这一步。

```sh
git clone https://github.com/urntt/regame.git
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

## Unity 工程建立时

先从[待确认事项](../decisions/review.md)核对编辑器、目标平台和工程位置。当前仓库的忽略规则按根目录工程准备。若改用子目录，先同步修订规则。

- **版本与导入**。提交 `ProjectSettings/ProjectVersion.txt`、`Packages/manifest.json`、包锁文件、必要设置、`Assets/` 和对应的 `.meta`。用干净克隆重新导入，确保不依赖本机绝对路径和缓存，确认没有意外差异。
- **资源**。从 Git 差异核对新增、移动和删除的资产及目录。检查 GUID、场景和 Prefab 引用。记录第三方依赖与素材的[来源及授权](../third-party.md)。
- **本地与 CI**。在实际工程中验证编辑器路径、项目路径、目标平台、返回码和测试报告位置。将可复现命令写回本页，让本地和 CI 调用同一套检查。单独记录需要许可证和图形设备的任务。

## 验证计划

下表用于选择测试层次，尚无对应的运行结果。

| 层次 | 代表场景 | 需要保留的证据 |
| --- | --- | --- |
| 纯 C# 规则 | 材料不足不能制造、领取奖励不重复、时钟回拨不增产 | 输入数据、断言和失败样例 |
| Unity EditMode | 内容标识唯一、配方引用完整、旧资源字段迁移成功 | 编辑器版本、用例与测试报告 |
| Unity PlayMode | 视角切换、碰撞、建造预览、进入副本再回岛 | 场景、操作序列、结果与异常日志 |
| Windows Player | 键鼠手感、镜头遮挡、实际退出再读档、首轮时长 | 构建标识、设备、操作步骤和录屏或测量结果 |
| 浏览器与移动设备 | 输入映射、窗口变化、后台恢复和本地持久化 | 浏览器或系统版本、设备和未覆盖范围 |

使用[PR 模板](../../.github/pull_request_template.md)整理目的、变化和验证证据。测试失败时记录复现条件、预期与实际结果。无需把含有用户路径或凭据的原始日志提交到仓库。
