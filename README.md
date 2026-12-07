# Windows Codex 壁纸与智能伙伴

这是一个 Codex skill，用来协助配置 Windows 客户端的壁纸和智能伙伴。它整理了素材选择、旧主题保存、切换和常见问题排查的方法，也记录了罗小黑、洛天依以及 DeepSeek Harness 配置中的经验。

本仓库包含操作说明和改版 Backdrop 的源码（`backdrop-src/`），不包含壁纸、宠物素材或编译好的成品软件。实际效果取决于客户端及第三方工具的版本。

## 安装

在 Windows PowerShell 中运行以下命令。需要先安装 Git；如果目标文件夹已经存在，请先检查其中的内容。

```powershell
$codexDir = if ($env:CODEX_HOME) { $env:CODEX_HOME } else { Join-Path $env:USERPROFILE ".codex" }
$skillsDir = Join-Path $codexDir "skills"
New-Item -ItemType Directory -Force -Path $skillsDir | Out-Null
git clone https://github.com/qingyeyue5/codex-windows-themes-pets.git (Join-Path $skillsDir "codex-windows-themes-pets")
```

安装后开始一个新的 Codex 对话，即可让它使用这个 skill。例如：

> 用 $codex-windows-themes-pets 帮我配置 Windows Codex 的壁纸和智能伙伴。

## 多应用壁纸（改版 Backdrop）

官方 Backdrop 2.0.0 只支持 Claude / Codex / T3 Code，而且所有应用共用一张壁纸。`backdrop-src/` 是基于其 MIT 源码的改版，主要变化：

- 新增 **Gemini**、**Antigravity**、**DeepSeek Harness** 三个目标（都是 Electron，窗口类同为 `Chrome_WidgetWin_1`）
- 每个应用可单独配置壁纸：`BackgroundPathClaude` / `Codex` / `Gemini` / `Antigravity` / `DeepSeekHarness` / `T3Code`，留空时回退到共用的 `BackgroundPath`
- 放宽深色主题识别，并为 DeepSeek Harness 增加 `DetectDeepSeek`：它的主题底色是深海军蓝 `#0A1422` 而不是中性灰；按左/中/右三段采样取最暗的主题色做抠色键，整个窗口（侧边栏 + 对话区）都会透出壁纸
- 封面裁切支持右对齐：`Anchor`（全局，默认 `center`）和 `AnchorCodex`（默认 `right`），窗口变窄时保留画面右侧的人物，窗口拉宽后逐步露出左侧
- 空闲优化：没有程序挂载时降频、释放壁纸/捕获/D3D 资源、回收工作集
- 其余渲染、洗色、calm、GPU/CPU 逻辑没有改

构建需要 .NET 9 SDK：

```powershell
dotnet publish .\backdrop-src\src\Backdrop\Backdrop.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o .\out
```

改版源码保留原项目的 MIT 许可（`backdrop-src/LICENSE`，Copyright (c) 2026 OKISO），上游说明见 `backdrop-src/README.upstream.md`。改动集中在 `AppLocator.cs`（应用识别）、`Settings.cs`（分应用配置）、`Compositor.cs`（深色背景判定与 `DetectDeepSeek` 抠色）、`TrayApp.cs`（菜单与空闲回收）。

## DeepSeek Harness 的洛天依主题

DeepSeek Harness（DSH）设置里只有浅色 / 深色 / 跟随系统，没有第三方主题入口；但它的主题服务 `ctx.theme` 提供 `overrideTokens(source, tokens)`，可以在内置主题之上叠一层设计令牌（`--dsw-*`）。

- 做法：在 profile 的 `node_modules` 里放一个客户端插件（`dsh.client.platform = "web"`），在 `cordis.patch.yml` 末尾用 `insert` 挂载
- 插件只覆盖颜色令牌，不改浅/深色选择，两套模式各有一组值；深色基底用 `#0A1422`（对话区）、`#0B1829`（侧边栏），菜单/弹层用 `#16283F` 保持可读
- 窗口顶部的原生菜单栏（应用 / 编辑）是 Electron 原生菜单，CSS 改不到；网页内的菜单、弹层、设置页都能换色
- 修改 `client.js` 后约 4 秒热重载，不用重启
- 退回官方配色：删除 `cordis.patch.yml` 中的 insert 段（或恢复备份）并重启 DSH

本仓库只记录做法，不附带 DSH 主题插件源码；插件代码取决于 DSH 版本，安装前先确认 `ctx.theme` 接口仍然可用。

## 相关资料

- [Codex Dynamic Skin](https://github.com/CCDawn/Codex-Dynamic-Skin)：第三方壁纸工具，请查看项目的安装说明和恢复方法。
- [Backdrop](https://github.com/okisooo/backdrop)：通过窗口叠层显示壁纸，可设置随 Windows 启动，支持从普通 Codex 图标打开。它会在后台运行，具体效果和资源占用需在本机检查。本仓库的 `backdrop-src/` 是它的改版。
- [洛天依伙伴素材](https://petstudiolab.com/pets/luo-tianyi/)：作者 LILI。使用或分享前请查看素材包中的来源与使用条款。
