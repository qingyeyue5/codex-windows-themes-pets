---
name: codex-windows-themes-pets
description: Configure, preserve, switch, and troubleshoot wallpapers and animated companion pets in the Windows Codex desktop app. Use when a user asks to personalize the Windows client or restore an earlier theme or pet.
---

# Windows Codex 壁纸与智能伙伴

帮用户选择并配置壁纸、智能伙伴，保留他们想留下的现有外观。先确认客户端版本、安装方式和已有配置，再决定如何操作。主题工具和宠物素材可能随版本变化；检查来源、兼容性和使用条款，不要把某一次测试当成所有版本都可用的保证。

## 配置壁纸

1. 检查用户是否已有换肤工具。使用第三方工具前，说明来源、版本及恢复方式。可参考 [Codex Dynamic Skin](https://github.com/CCDawn/Codex-Dynamic-Skin) 的 Windows 安装说明；不要未经确认覆盖原有设置。
2. 按用户选择的角色和风格寻找可用素材，或按需生成壁纸。核对素材使用条件；图片中有文字时，检查是否清晰且无乱码。优先选择不妨碍阅读的构图，并在实际界面中检查。
3. 切换前保存旧主题和源图。用工具提供的主题库保存新主题；保存后检查主题实际引用的图片，而不只看名称。保留恢复官方外观的路径。
4. 在客户端检查壁纸是否生效、文字是否可读；说明所用工具和素材来源，以及实际验证的范围。

如果用户希望从普通 Codex 图标启动，可考虑 [Backdrop](https://github.com/okisooo/backdrop)：它通过窗口叠层显示壁纸，不必以调试模式启动 Codex。可按需启用随 Windows 登录启动，并只启用 Codex；关闭 Codex 窗口后叠层消失，但 Backdrop 会继续在后台运行。它不是官方插件，支持的格式、截图效果和资源占用应以当前版本及实测为准。配置完成后分别验证窗口显示、关闭和重新启动；设置已保存不代表重启测试通过。

## 配置伙伴

1. 先确认用户要的是 Codex 客户端的智能伙伴。获取素材时核对作者、格式和使用条件，按原包要求保留许可文件；没有明确再分发许可时，只提供来源，不把素材放进公开仓库。
2. 检查素材包的清单、精灵图和版本是否与当前客户端兼容。导入客户端支持的本地伙伴目录后，在「设置 → 迷你界面和智能伙伴」刷新并选择该伙伴。不要删除原有伙伴。
3. 检查设置页预览和实际显示。`Alt + Win + P` 可用于显示或隐藏迷你界面；若版本不同，先以客户端显示的快捷键为准。区分“素材已识别”“已选中”和“实际显示”，不要把其中一步当作全部完成。

## 已遇到的问题

在一次 Windows Codex 26.1201.5006 和 Codex Dynamic Skin 1.9.2 的配置中，保存主题的命令入口重新初始化了主题库，导致主题名称正确但保存了默认背景。遇到类似情况时，检查主题中的实际图片；可查看当前版本的源码和管理器行为，确认保存操作不会重置正在使用的壁纸，再重新保存。不要直接套用旧版内部函数或假定新版仍有同样问题。

本次测试的洛天依伙伴来自 [Pet Studio Lab](https://petstudiolab.com/pets/luo-tianyi/)，包内注明作者 LILI，并指向 [素材来源](https://codexpets.net/gallery/luo-tianyi) 和 [使用条款](https://codexpets.net/terms)。素材包声明兼容 Codex v1 8×9 格式；具体客户端仍需实际验证。

切回旧外观时，壁纸和伙伴分别在换肤工具与客户端设置里选择。若用户需要排错，先核对当前主题、伙伴选择、文件是否存在和客户端版本，再作针对性修复。
