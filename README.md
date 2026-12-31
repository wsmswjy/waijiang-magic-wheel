# 歪的魔幻轮盘

<img src="skins/header-light.png" alt="歪的魔幻轮盘" width="900">

Windows 上的圆盘快捷键工具，和 CLIP STUDIO PAINT 的快捷键工作区联动。项目前身叫 PenRadial。

## 下载

- **安装版**：[WaijiangMagicWheel-Setup.exe](https://github.com/wsmswjy/waijiang-magic-wheel/releases/latest/download/WaijiangMagicWheel-Setup.exe)
- **便携版**：[WaijiangMagicWheel-Portable.zip](https://github.com/wsmswjy/waijiang-magic-wheel/releases/latest/download/WaijiangMagicWheel-Portable.zip)

安装器会自动寻找旧版目录并保留旧设置。便携版解压后运行 `歪的魔幻轮盘.exe`。
- 需要 Windows 10 / 11。程序是 .NET Framework 4.0 的 C# 程序，安装包没有代码签名；SmartScreen 提示时选择「更多信息 → 仍要运行」。
- CLIP STUDIO PAINT 是 CELSYS 的软件，本项目不包含它，也不修改它的安装文件。

## 功能

- 多个圆盘、每个圆盘独立的呼出热键和 8 个扇区。
- **配置方案一键切换**：支持建立多套配置方案（如配置 1、配置 2），在设置页或系统托盘右键菜单里一键切换整组轮盘。
- **配置包导出 / 导入（`.wheelpkg`）**：可将全部配置方案、轮盘快捷键、CSP 绑定与全局设置导出为单个配置包，直接导入到另一台电脑，或以追加模式合并为新配置方案。
- 按住 / 切换两种呼出模式；只轻点热键时按原按键放行。
- 程序白名单：只在指定程序里弹出圆盘，其他软件里圆盘热键会正常输入。
- 和 CSP 联动：读取当前工作区、绑定已有快捷键、为没有快捷键的菜单命令/自动动作生成复杂组合键、同步圆盘扇区快捷键；工具自动生成时只从字母键盘右半边（YUIOPHJKLNM）挑单键，右侧键已被别的工具占用时会先询问是否替换并说明原功能。
- CSP 功能库收录 CSP 快捷键设置里的全部 925 个菜单命令（含导出、导入、动画、图层、滤镜等），按 CSP 的多层分类筛选，也可按名称、分类或命令 ID 搜索。
- 工具列表会读取 CSP 当前工具面板的一级工具组；在 CSP 里新增工具后，点功能库的「刷新工具列表」即可重新读取。
- 快捷键冲突检查、绑定管理、CSP 工作区备份 / 还原。
- 4 套皮肤、3 套内置 OFL 字体（思源黑体、霞鹜文楷、思源宋体）。
- 应用内教程：第一次打开设置会显示一次简要教程；任意功能悬停 2 秒出现小教程；设置窗口底部有总教程索引，其中置顶了「哪些操作要先关 CSP」和「导入/切换 CSP 工作区」。

## 教程

- 应用内：「总教程索引」和悬停 2 秒的小教程。
- [完整使用说明](docs/使用说明.txt)
- [易错点与难点](docs/易错点与难点.txt)

写入 CSP 后会同步写入 CSP 启动读取的当前快捷键文件，重新打开 CSP 即可生效。如果快捷键没有出现，再在 CSP 里执行「窗口 → 工作区 → 重新读取当前工作区」（繁体界面：「視窗 → 工作區 → 重新讀取目前工作區」），并确认读取设置里的「捷徑設定」是勾选的。

下面这些操作会写入 CSP 当前工作区，先保存并关闭 CSP 再做：

- 保存并同步到 CSP
- 自动补全、CSP 功能库、自动动作在需要生成新快捷键时
- 恢复 CSP 备份

只绑定已有快捷键、查看冲突、查看备份列表、绑定管理通常可以开着 CSP。软件自己读取的是 CSP 当前工作区；要切换或导入工作区，在 CSP 的「窗口 → 工作区」里操作。

## 从旧版升级

安装版会自动查找旧版目录和旧设置，默认装回原位置并保留设置。为了兼容旧版，设置文件名和内部目录仍沿用 `PenRadial` 的名字；界面、程序名、快捷方式和安装包都已经是「歪的魔幻轮盘」。旧版 `.ini` 会自动迁移到新版 JSON 设置。

## 构建

需要 Windows、.NET Framework 4.x 的 `csc.exe`（Windows 通常自带），以及本仓库里的字体、皮肤资源。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build_release.ps1
```

生成到 `artifacts\`：

- `WaijiangMagicWheel-Setup.exe`
- `WaijiangMagicWheel-Portable.zip`
- `SHA256SUMS.txt`

只编译 app 可以运行 `build_app.ps1`，输出在 `dist\PenRadial\`。

## 许可证与字体

- 程序代码采用 [MIT 许可证](LICENSE)。
- 内置字体采用 SIL Open Font License 1.1，许可见 [fonts/FONTS.md](fonts/FONTS.md) 和 `fonts/OFL-*.txt`。
- 皮肤标题区的 AI 插画来源见 [skins/CREDITS.txt](skins/CREDITS.txt)。

## 更新与其他辅助软件

- **歪的魔幻轮盘更新地址**：[https://github.com/wsmswjy/waijiang-magic-wheel](https://github.com/wsmswjy/waijiang-magic-wheel)
- **作者 GitHub 主页（更多辅助软件）**：[https://github.com/wsmswjy](https://github.com/wsmswjy)
- **Bug 反馈邮箱**：[wsmswjy@qq.com](mailto:wsmswjy@qq.com)

## 制作者

为什么是歪酱与 DeepSeek：

- 歪酱：出点子、反复试用、挑毛病的人。
- DeepSeek：负责写代码、做界面和测试的 AI 编程助手。
- 一个负责想，一个负责做，所以署名“歪酱与 DeepSeek”。
