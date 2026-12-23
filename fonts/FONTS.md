# 歪的魔幻轮盘 内置字体说明

本目录包含 5 个已裁剪的静态 TrueType 字体和 3 个 SIL Open Font License 1.1 许可文本。
字体通过 `PrivateFontCollection` / `AddFontResourceEx(..., FR_PRIVATE | FR_NOT_ENUM, ...)`
按文件加载，不安装到系统字体目录，也不写注册表。

最终字体总大小：**21,102,424 字节 = 20.12 MiB（21.10 MB，十进制）**，低于 25 MB 目标。
构建时间：2026-12-22（Asia/Shanghai）。

## 最终文件

| 文件 | 字节 | MiB | Family（name ID 1） | Style / weight | 来源 |
|---|---:|---:|---|---|---|
| `NotoSansSC-Regular.ttf` | 3,175,444 | 3.03 | `Noto Sans SC` | Regular / 400 | Google Fonts `NotoSansSC[wght].ttf`，wght=400 静态实例 |
| `NotoSansSC-Bold.ttf` | 3,174,716 | 3.03 | `Noto Sans SC` | Bold / 700 | 同一变量字体，wght=700 静态实例 |
| `NotoSerifSC-Regular.ttf` | 4,431,400 | 4.23 | `Noto Serif SC` | Regular / 400 | Google Fonts `NotoSerifSC[wght].ttf`，wght=400 静态实例 |
| `NotoSerifSC-Bold.ttf` | 4,430,920 | 4.23 | `Noto Serif SC` | Bold / 700 | 同一变量字体，wght=700 静态实例 |
| `LXGWWenKai-Regular.ttf` | 5,889,944 | 5.62 | **`LXGW WenKai TC`** | Regular / 400 | Google Fonts 官方 OFL 的 LXGW WenKai **TC** 版本（回退方案，见下） |

完整名称（name ID 4）分别为 `Noto Sans SC Regular`、`Noto Sans SC Bold`、
`Noto Serif SC Regular`、`Noto Serif SC Bold`、`LXGW WenKai TC Regular`。
PostScript 名称（name ID 6）为 `NotoSansSC-Regular`、`NotoSansSC-Bold`、
`NotoSerifSC-Regular`、`NotoSerifSC-Bold`、`LXGWWenKaiTC-Regular`。
所有字体均无 `fvar`/`gvar`/`avar`/`HVAR`/`MVAR`/`DVAR`/`cvar` 变量表；Noto 四个静态实例保留了
静态 `STAT` 样式元数据。Windows GDI+ 的私有字体集合已实际加载五个文件，Family 名称如上，
Noto 的 Regular/Bold 两种样式均可用。

> **LXGW 说明**：`LXGWWenKai-Regular.ttf` 实际是 Google Fonts 的 **LXGW WenKai TC**（繁体版），
> 不是官方 release 的 `LXGWWenKai-Regular.ttf`。原版 v1.530（25,928,940 字节）的 GitHub release
> 直链在多次重试、断点续传和镜像尝试中持续重置/超时，未能完整校验；按负责人指示改用
> Google Fonts 的官方 OFL TC 版本。它同样覆盖全部 GB2312 与 Big5 第一级字符，可显示简体中文。
> 该字体只提供 Regular；没有伪造 Bold 文件。由于只有 Regular，GDI+ 会按需合成粗体。

### 校验和（SHA-256）

| 文件 | SHA-256 |
|---|---|
| `NotoSansSC-Regular.ttf` | `b4bea541c91e4f08afb81247624d7f283feb35e7a94fcc38152cc754c73c35d1` |
| `NotoSansSC-Bold.ttf` | `6a8d2058ffca390cd8545aa6e72b7af145d56f5ba922fb38307b00bb979f3379` |
| `NotoSerifSC-Regular.ttf` | `66e3a69b2257f33f6b8ac398f209e95070f23be88106e768c5fe4ddde4a48141` |
| `NotoSerifSC-Bold.ttf` | `a884008754d0f1f687e20f5dbd4643514653702f2bfe8ba422522e21661ae53d` |
| `LXGWWenKai-Regular.ttf` | `47f9aeba5b506af5a1155cb3f364f4d3004e4d35216dfe45c80e422c279d58f0` |

## 许可

全部为 **SIL Open Font License 1.1**，允许免费商用、嵌入和再分发。字体 name 表保留版权
（ID 0）；Noto 四个文件还保留许可说明（ID 13）。OFL 要求随字体附带许可文本；本目录的三个文件即是：

| 许可文件 | 对应字体 | 来源 |
|---|---|---|
| `OFL-NotoSansSC.txt` | Noto Sans SC | `google/fonts` `ofl/notosanssc/OFL.txt`；Copyright 2014-2021 Adobe，声明 Reserved Font Name `'Source'`（输出未使用该名称） |
| `OFL-NotoSerifSC.txt` | Noto Serif SC | `google/fonts` `ofl/notoserifsc/OFL.txt` |
| `OFL-LXGWWenKai.txt` | LXGW WenKai TC | `google/fonts` `ofl/lxgwwenkaitc/OFL.txt`；Copyright 2024 The LXGW WenKai Project Authors |

这些字体是原字体的子集/静态派生版本，再分发时仍遵循 OFL 1.1。

## 字符集

目标字符集共 **10,101 个唯一码位**，保存在 `../fonts-src/build/charset.txt`（每行 `U+XXXX`）。

### 必需集合（5 个字体均为 0 缺字）

| 集合 | 码位数 | 说明 |
|---|---:|---|
| ASCII | 95 | U+0020–U+007E |
| Latin-1 | 95 | U+00A0–U+00FF（不含软连字符 U+00AD） |
| GB2312 全部字符 | 7,445 | 6,763 个汉字 + 682 个符号 |
| Big5 第一级常用字 | 5,401 | 0xA440–0xC67E |
| 歪的魔幻轮盘 源文件字符 | 782 | 见下方文件列表 |
| CSP 用户自动动作字符 | 38 | 4 个当前 `user_*.laf` 中的动作名、动作集名和图层名等非 ASCII 字符串 |

必需集合去重后共 **9,693 个码位**。五个最终字体对这 9,693 个码位全部覆盖（逐字体验证缺字为 0）。

扫描的歪的魔幻轮盘文件（`../` 下）：`PenRadial.cs`、`SettingsForm.new.cs`、`features/*.cs`
（BackupManager、BindingManager、ConflictChecker、FunctionLibraryDialog、SkinManager、
ToolCatalogExtra、SkinFonts、Tutorial）、`dist/PenRadial/使用说明.txt`、
`dist/PenRadial/skins/CREDITS.txt`、`skins/CREDITS.txt`。

CSP 自动动作（只读扫描，未修改）：`user_0.laf` … `user_3.laf`（目录
`%APPDATA%\CELSYSUserData\CELSYS\CLIPStudioPaintVer1_5_0\Action`）。
动作集（5 条记录，去重后 4 个）：`Default`、`动画`、`矢量化`、`科技二原描边`。
动作名（22 个不同名称，23 条记录；`自動動作 2` 在 user_0 和 user_1 各一次）：
`Create draft layer`、`Create toning layer of halftone dots`、`Making a clipping folder`、
`Cut and move a selected subject to another layer`、`Draw by rounding the corners of selection`、
`Expand the selection by 1 px and fill`、`Expand the selection by 5 px and fill`、
`Bright colors emit light (glow)`、`Bevel and emboss`、`自動動作 1`、`自動動作 2`、
`新建二原层`、`一键点阵`、`一键一原层`、`洋葱皮前一`、`洋葱皮后一`、`洋葱皮前后一`、`33`、
`矢量化`、`科技二原蓝线`、`科技二原绿线`、`科技二原紫线`。

### 标点、CJK 符号与拉丁扩展

按 brief，中英文标点与 CJK 符号已纳入目标；但选用的源字体本身并不包含这些 Unicode 块中的
每一个字符，因此下面如实区分“已覆盖”和“源字体本来就没有”。

- 标点/符号块：通用标点（U+2000–U+206F，84 个）、CJK 符号和标点（U+3000–U+303F，64 个）、
  半角/全角形式（U+FF00–U+FFEF，225 个）、竖排形式 10 个、CJK 兼容形式 32 个。
  常用的中英文标点（ASCII 标点、`，。！？；：‘’“”（）《》【】—…·` 等）五个字体全部覆盖。
- Latin Extended-A（128 个）：这是 brief 只要求 Latin-1 之外的欧洲语言扩展。
  Noto 源字体只包含其中 30 个，LXGW 包含全部 128 个。

### 覆盖结果与可能缺字

- **Noto Sans SC / Noto Serif SC（Regular 与 Bold 相同）**：核心必需集合 0 缺字；共 9,954 个 cmap 码位。
  与 10,101 目标相比，缺 149 个均属于扩展/符号部分：Latin Extended-A 缺 98 个（如 `Ą ą Ć ć Č č` 等）、
  通用标点缺 50 个（主要是 U+2000/2001/2004–200A、U+202F、U+205F 等空格及 `‗ ‛ ‟ ‣ ․ ‱` 等生僻标点）、
  半角全角缺 1 个（U+FFA0）。这些字符在 Google Fonts 源字体中就不存在，不是裁剪丢失。
- **LXGW WenKai TC**：核心必需集合 0 缺字；共 10,010 个 cmap 码位。与目标相比，缺 94 个扩展/符号字符：
  通用标点缺 28 个、CJK 符号缺 8 个（U+302A–302F、U+3031、U+3032，声调组合符/竖排假名重复符）、
  半角/全角缺 58 个（半角片假名、半角韩文等）。
- 五个字体都**没有** `™`（U+2122）、`✓`（U+2713）、`✕`（U+2715）；这些不在目标必需集合内，
  源字体本身也不含这些字形。若后续 UI 需要，请用图形资源或换用带这些字形的字体。
- 超出本字符集范围的字符不会显示：Big5 第二级及以后、CJK 扩展 A/B 区、GBK 中 GB2312
  之外的简体字、emoji、很多数学/箭头/装饰符号等。常用简体界面与标签由 GB2312 覆盖，
  常用繁体由 Big5 第一级覆盖。

完整的目标码位、分类计数和每字体缺失清单：
`../fonts-src/build/charset.txt`、`../fonts-src/build/charset_report.json`、
`../fonts-src/build/font_verification.json`。构建/验证脚本：`../fonts-src/build/build_charset.py`、
`../fonts-src/build/verify_fonts.py`。

## 原始来源与下载记录

原始文件保留在 `../fonts-src/`：

| 文件 | 大小 | SHA-256 | 说明 |
|---|---:|---|---|
| `NotoSansSC[wght].ttf` | 17,772,300 | `a3041811a78c361b1de50f953c805e0244951c21c5bd412f7232ef0d899af0da` | 与 Google Fonts main 仓库 blob `fb0637ba...` 一致；源 URL：`https://raw.githubusercontent.com/google/fonts/main/ofl/notosanssc/NotoSansSC%5Bwght%5D.ttf` |
| `NotoSerifSC-var.ttf` | 25,125,512 | `050080d9255a86808f2945bffac582b31ef32bc36411ce29563b4961670c66f9` | 任务开始时已在 `fonts-src` 中；与 Google Fonts main 仓库 blob `eab063fa...`、仓库大小完全一致 |
| `LXGWWenKaiTC-Regular.ttf` | 13,061,420 | `d0a6217aedfc074f539ec46ad8fc7d74e16567e071bc9796b50e762c9d59d110` | 来自 Google Fonts CSS 的官方 TTF：`https://fonts.gstatic.com/s/lxgwwenkaitc/v11/w8gDH20td8wNsI3f40DmtXZb48uK.ttf`；name 表显示版本 1.330 |

下载/处理障碍：

1. `raw.githubusercontent.com` 间歇性连接重置；Noto Sans SC 字体与 OFL 文本经重试后成功下载。
2. LXGW 官方 release v1.530 的 `LXGWWenKai-Regular.ttf` 通过 GitHub 直链、GitHub API
   asset 跳转、`ghproxy.net`、`gh-proxy.com` 多次重试/断点续传均被重置或超时，未得到完整文件。
   GitHub API 给出的官方摘要为 SHA-256 `2d73eea94ad808999d90c0000c239a84a33b09d4bc6ab6c5b8bbf1eda8a7fc8b`，
   最终文件未通过该校验；未完成的临时文件已删除。最终按负责人指示使用 Google Fonts TC 回退。
3. Google Fonts CSS 的 TC 文件与 `google/fonts` 仓库 main 当前文件内容略有版本差异
   （gstatic 版 13,061,420 字节；仓库 main 当前 13,110,528 字节）；本目录使用的是 gstatic 官方版本。
   官方 SC 许可文本保留在 `../fonts-src/OFL-LXGWWenKai.txt`，最终 TC 字体的许可文本为
   `OFL-LXGWWenKai.txt`（内容取自 `google/fonts/ofl/lxgwwenkaitc/OFL.txt`）。

## 构建方法

环境：`python`，
fontTools 4.69.1（`pip install fonttools`）。

1. 用 `fontTools.varLib.instancer` 从两个变量字体生成 wght=400 / wght=700 静态字体，并更新 name 表：
   `python -m fontTools.varLib.instancer "NotoSansSC[wght].ttf" wght=400 --update-name-table -o NotoSansSC-Regular.ttf`
   （Serif 与 700 同理）。变量字体先实例化、再裁剪。
2. 用 `fontTools.subset` 按 `charset.txt` 裁剪；保留 name 表全部记录、`.notdef` 轮廓和推荐字形，
   保留默认排版特性：
   `python -m fontTools.subset instanced.ttf --unicodes-file=.../charset.txt --output-file=... --name-IDs='*' --name-languages='*' --notdef-glyph --notdef-outline --recommended-glyphs`
3. 用 `verify_fonts.py` 逐个打开最终字体、读取所有表和全部字形轮廓，核对 name/OS/2/cmap 覆盖。
4. 用 Windows GDI+ `PrivateFontCollection` 验证五个文件可私有加载（未安装到系统）。
