# Windows Codex 壁纸与智能伙伴

这是一个 Codex skill，用来协助配置 Windows 客户端的壁纸和智能伙伴。它整理了素材选择、旧主题保存、切换和常见问题排查的方法，也记录了罗小黑与洛天依配置中的经验。

本仓库只包含操作说明，不包含壁纸、宠物素材或换肤软件。实际效果取决于客户端及第三方工具的版本。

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

## 相关资料

- [Codex Dynamic Skin](https://github.com/CCDawn/Codex-Dynamic-Skin)：第三方壁纸工具，请查看项目的安装说明和恢复方法。
- [Backdrop](https://github.com/okisooo/backdrop)：通过窗口叠层显示壁纸，可设置随 Windows 启动，支持从普通 Codex 图标打开。它会在后台运行，具体效果和资源占用需在本机检查。
- [洛天依伙伴素材](https://petstudiolab.com/pets/luo-tianyi/)：作者 LILI。使用或分享前请查看素材包中的来源与使用条款。
