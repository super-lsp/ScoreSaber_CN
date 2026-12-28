# ScoreSaber 排行榜（ScoreSaber）简体中文汉化

Beat Saber 插件 [ScoreSaber](https://github.com/ScoreSaber/pc-mod) 的简体中文汉化。ScoreSaber 全球排行榜、玩家排名、成绩详情与回放系统。

- 游戏内显示名：**ScoreSaber 排行榜**
- 上游基线：ScoreSaber/pc-mod `v3.3.17`（`130634b`），版本 `3.3.17`
- manifest 声明适配游戏版本：`1.40.0`
- 汉化：**super-lsp**
- 发布仓库：<https://github.com/super-lsp/ScoreSaber_CN>（分支 `汉化-1.40.0`，Release `v3.3.17-zh`）

## 汉化内容

- 汉化 ScoreSaber 全部 BSML 界面（排行榜面板、成绩详情、个人资料、设置、FAQ、团队页、主面板与回放面板）。
- 汉化设置项与国家/地区筛选项显示映射（内部配置值仍保留 Country/Region 以兼容配置）；汉化团队/排名/成绩详情标签（头显、得分、表现点数、最大连击、全连、失误切割、漏音符、修改器、达成时间等）。
- 汉化排行榜状态（候选/喜爱/未排位/已隐藏）、成绩上传状态、回放下载/解压/播放提示、桌面回放 UI 与回放模式提示。
- manifest 显示名「ScoreSaber 排行榜」，作者追加「汉化：super-lsp」，简介中文化；新增 `Util/CjkFontFallback.cs` 字体兜底。

- 将项目 `LangVersion` 从 7.3 提升为 `latest`，以支持本地化代码中的 switch 表达式（运行逻辑不变）。
- 保留 `" WIP"`、`"Leaderboard not found"`、`"Player not found"` 等内部比较字符串与配置值不变。

详细修改文件清单见 [`docs/汉化说明.md`](docs/汉化说明.md)，术语对照见 [`docs/术语表.md`](docs/术语表.md)。

## 安装

1. 退出 Beat Saber，备份 `Beat Saber\Plugins\ScoreSaber.dll`（若存在）。
2. 下载 Release 中的 `ScoreSaber.dll` 复制到 `Beat Saber\Plugins\`，或解压 `ScoreSaber-3.3.17-zh.zip` 到游戏根目录（内含 `Plugins/ScoreSaber.dll`）。
3. 启动游戏即可看到中文界面。

依赖：

- `BSIPA` ^4.3.4
- `BeatSaberMarkupLanguage` ^1.12.0
- `SiraUtil` ^3.1.11
- `SongCore` ^3.14.12

完整步骤与卸载说明见 [`docs/安装说明.md`](docs/安装说明.md)。

## 发布附件

- `ScoreSaber.dll`：可直接放入 `Plugins/` 的汉化 DLL
- `ScoreSaber-3.3.17-zh.zip`：安装包（`Plugins/ScoreSaber.dll`）
- `ScoreSaber-3.3.17-zh-src.zip`：汉化源码包
- `ScoreSaber-zh.diff`：相对上游 `v3.3.17` 的补丁

## 构建说明

源码基于上游工程结构，仅本地化玩家可见文本、manifest 元数据并加入 CJK 字体兜底。如需本地重新构建，按上游 README 配置 Beat Saber 引用路径与 .NET SDK 后编译即可；本地化版本在 1.40.8 参考程序集环境构建通过。构建产物的本地校验见 [`docs/交付证明.md`](docs/交付证明.md)。

## 身份策略

与官方同名替换（`id=ScoreSaber`、`ScoreSaber.dll`、显示名「ScoreSaber 排行榜」），配置目录与其他模组依赖自然沿用；管理器更新官方版后重新覆盖汉化 DLL 即可。

## 上游与授权

上游代码与许可证见 <https://github.com/ScoreSaber/pc-mod> 与仓库内 `LICENSE`（如有）；本仓库仅提供简体中文汉化，遵循上游许可证。
