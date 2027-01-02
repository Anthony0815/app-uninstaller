# 小轩清理大师 v2.7

Windows 应用卸载与清理工具（C# WinForms 单文件，不依赖任何第三方组件；原名 AppUninstaller）—— GitHub Dark 极客终端风界面，提供批量卸载桌面程序与 Microsoft Store 应用、强制删除残留、系统垃圾 / 软件缓存清理，以及内置的 AI Agent 智能清理助手。

![界面截图](screenshot.png)

## 特性

- **GitHub Dark 极客界面**：[GitHub Primer](https://primer.style/foundations/color) 官方暗色令牌；英文/数字使用开源等宽字体 Cascadia Code，中文使用微软雅黑 UI；高分屏 DPI 感知，125% / 150% / 200% 缩放下文字按物理像素绘制不发糊
- **科技感层次**：渐变标题栏 + 发光竖条 + 版本/权限徽章；渐变高亮分隔线；点阵背景；卡片四角科技角标；类型列彩色圆角徽章；激活页签下划线；渐变进度条；暗色滚动条
- **普通人看得懂的中文名称**：内置名称词典 + 规则库（`FriendlyCatalog`），把 `Microsoft.WindowsCalculator`、`WindowsAppRuntime.1.5`、`ASUS Aac_NBDT HAL`、`AntiCheatExpert`、`Sparse Packages` 这类看不懂的名字显示成「计算器」「Windows 应用运行时 1.5（组件库）」「华硕 AAC 降噪音频 HAL」「AntiCheatExpert 反作弊组件」「百度网盘 服务组件」等；原始名称保留在悬停提示里，搜索时原名与显示名都能搜到
- **类型标注与分类筛选**：`桌面`（注册表安装）/ `Store` / `框架`（运行库）/ `系统`（Windows 保留）；顶部筛选按钮分为 全部 / 桌面程序 / Store 应用（普通 Store 应用）/ 系统组件（把受保护的特殊类型「框架 + 系统」归为一类），按钮上显示各自数量
- **受保护组件保护**：
  - 点击 `系统` / `框架` 的勾选框会弹出说明原因的确认框，默认按钮为「取消」，回车不会误确认，选择「仍要选择」才会生效
  - 「全选」自动跳过受保护组件
  - 「卸载选中」的确认框会再次列出受保护组件及原因
- **批量卸载**：静默卸载（QuietUninstallString / msiexec 静默）、可选移除 Store 预装包（移除后新用户不再预装）
- **强制删除**：先调用原卸载程序，再按启发式规则扫描并清理残留 —— 卸载登记项、`SOFTWARE\<名称>` 同名软件键、App Paths、开机启动项（Run / RunOnce）、安装目录与同名残留文件夹、桌面 / 开始菜单快捷方式；删除前列出清单并确认，目录删除前有系统 / 用户 / 程序根目录白名单校验
- **垃圾清理**：标题栏「垃圾清理」按钮打开 —— 自动扫描 8 大类系统垃圾与软件缓存（临时文件、浏览器缓存、系统缩略图 / 着色器缓存、错误报告与崩溃转储、开发工具缓存、**下载的安装包与大文件**、回收站、Windows 更新缓存与预读），按类别显示大小与风险等级；**下载的安装包与大文件**会自动检测下载文件夹 / 桌面里下载的游戏、腾讯视频、优酷等安装程序与压缩包以及超过 50 MB 的大文件，并在行内和确认框里列出检测到的文件名；安全项默认勾选、谨慎项需手动勾选；清理前弹窗汇总确认；正在使用的文件自动跳过；窗口内可一键交给 AI 助手自动扫描并清理
- **AI Agent 清理助手**：像 Agent 框架一样工作 —— 调用大模型 API，模型自主决定调用本机工具（列应用、扫残留、扫描 / 清理垃圾缓存、检测下载的安装包与大文件、浏览文件夹、查 / 搜注册表、读文本文件、删除文件与注册表项），删除 / 清理前必定弹窗让用户确认
- **性能**：注册表与 Store 应用双路后台并行加载（先到先显示）、120ms 搜索防抖、DataGridView 双缓冲、卸载循环后台线程执行
- **快捷键**：`Ctrl+F` 搜索、`F5` 刷新、`Esc` 清空、`↓` 从搜索框跳到列表

## 类型说明

| 类型 | 含义 | 是否受保护 |
| ---- | ---- | ---- |
| 桌面 | 注册表 `Uninstall` 中登记的传统桌面程序 | 否 |
| Store | 普通 Microsoft Store 应用 | 否 |
| 框架 | 运行库 / 依赖框架包，被多个 Store 应用共享 | 是（确认后可选） |
| 系统 | Windows 保留的系统组件（NonRemovable） | 是（确认后可选） |

## 使用

1. 下载 `小轩清理大师.exe` 双击运行（会请求管理员权限，卸载必需）
2. 首次运行若提示「Windows 已保护你的电脑」，点「更多信息」→「仍要运行」
3. 搜索或筛选要卸载的应用，勾选后点「卸载选中」；勾选后点「强制删除」会先卸载再清扫残留
4. 受保护组件需单独点击勾选框，阅读原因并确认「仍要选择」
5. 点标题栏「垃圾清理」打开系统垃圾 / 缓存清理窗口（见下节）
6. 点标题栏右侧「AI 助手」打开智能清理助手（见下节）

> 卸载不可逆，请谨慎操作。Store 应用只对当前用户账户生效。

## 垃圾清理

点标题栏搜索框左侧「垃圾清理」按钮打开。打开后自动在后台扫描，逐类显示可清理大小，安全类别默认勾选：

| 类别 | 清理内容 | 风险 |
| ---- | ---- | ---- |
| 临时文件 | `%TEMP%`、`Windows\Temp` 中的临时文件 | 安全 |
| 浏览器缓存 | Edge / Chrome / Brave / Vivaldi / Opera / Firefox 的网页缓存、代码缓存、GPU 缓存（不影响书签、密码、历史） | 安全 |
| 系统缩略图与着色器缓存 | `thumbcache_*.db`、`iconcache_*.db`、DirectX / NVIDIA / AMD / Intel 着色器缓存（系统会自动重建） | 安全 |
| 错误报告与崩溃转储 | Windows 错误报告（WER）队列 / 归档、`CrashDumps` 下的 `.dmp` | 安全 |
| 开发工具缓存 | pip / uv / npm / Yarn / NuGet 下载缓存、VS Code 缓存 | 安全 |
| 下载的安装包与大文件 | 下载文件夹中的软件安装包（`.exe` / `.msi` / `.msix` / `.appx` / `.apk` / `.iso`）与压缩包（`.zip` / `.rar` / `.7z`，如游戏、腾讯视频、优酷等安装程序）、超过 50 MB 的大文件（视频 / 音频等），以及桌面上的安装程序；行内直接显示检测到的文件名，确认框列出最大的几个文件；点行内「选择文件」可查看完整文件清单并**逐个勾选删除** | 谨慎 |
| 回收站 | 清空回收站（清空后无法还原） | 谨慎 |
| Windows 更新缓存与预读 | `SoftwareDistribution\Download`、`Prefetch\*.pf`（下次更新 / 使用会自动重建） | 谨慎 |

- 「下载的安装包与大文件」识别规则：下载文件夹里的安装包 / 压缩包会全部列入；`.exe` 只把名称带 `setup` / `install` / `安装` / `游戏` / `腾讯视频` / `优酷` / `steam` 等字样，或位于下载文件夹顶层且 ≥ 10 MB，或 ≥ 100 MB 的算作安装程序（下载子文件夹里的小型绿色软件不会被误列）；下载文件夹中超过 50 MB 的其他大文件（视频、音频等）也会列入；桌面只匹配名称明确的安装程序
- 「下载的安装包与大文件」行内有「选择文件」按钮：打开文件清单窗口，按大小从大到小列出每个文件的名字、所在文件夹和大小，可全选 / 清空 / 逐个勾选，点「删除选中」并确认后**只删除勾选的文件**（不勾选整个类别也能单独删）
- 清理前弹出确认框，列出每类大小与项数（「下载的安装包与大文件」还会列出检测到的文件名与大小），默认停在「取消」，点「允许清理」才执行
- 正在被程序占用的文件自动跳过并在完成后提示数量
- 清理后自动重新扫描
- 窗口右下角「AI 助手」会把「扫描并清理安全垃圾」任务直接交给已配置的大模型助手，助手先扫描、说明各类大小，再调用 `clean_junk` 并弹窗请你确认

## AI Agent 清理助手

点主界面右上角「AI 助手」按钮打开。首次打开会自动弹出「模型 API 设置」窗口（之后也可以点助手窗口右上角「设置」修改）。

### 支持的模型 API

界面里已内置服务商预设，选好预设 → 粘贴 API Key → 点「测试连接」→ 保存即可：

| 预设 | 接口协议 | 默认地址 |
| ---- | ---- | ---- |
| DeepSeek | OpenAI 兼容 | `https://api.deepseek.com/v1` |
| OpenAI | OpenAI 兼容 | `https://api.openai.com/v1` |
| 通义千问（阿里云百炼） | OpenAI 兼容 | `https://dashscope.aliyuncs.com/compatible-mode/v1` |
| Kimi（月之暗面） | OpenAI 兼容 | `https://api.moonshot.cn/v1` |
| 智谱 GLM | OpenAI 兼容 | `https://open.bigmodel.cn/api/paas/v4` |
| 硅基流动 SiliconFlow | OpenAI 兼容 | `https://api.siliconflow.cn/v1` |
| OpenRouter | OpenAI 兼容 | `https://openrouter.ai/api/v1` |
| Ollama 本地模型 | OpenAI 兼容 | `http://localhost:11434/v1`（可留空 Key） |
| Anthropic Claude | Anthropic 原生 | `https://api.anthropic.com` |
| 自定义 | 两种协议任选 | 任意兼容 `/chat/completions` 或 `/v1/messages` 的地址 |

### Agent 工具（模型可自主调用）

| 工具 | 作用 |
| ---- | ---- |
| `list_installed_apps` | 列出已安装应用（可按关键词过滤） |
| `scan_leftovers` | 对指定桌面应用做残留启发式扫描 |
| `add_leftover_candidate` | 把扫描没覆盖到的可疑残留加入该应用的「强制删除」候选 |
| `list_folder` / `search_files` / `get_path_info` | 浏览文件夹、按名称搜索文件、查看路径信息 |
| `read_text_file` | 读取文本类文件前若干字节（确认内容） |
| `registry_query` / `find_registry` | 读取注册表项、按关键词搜索注册表 |
| `scan_junk` | 扫描系统垃圾与软件缓存（8 大类），返回各类 id、风险等级与大小；`downloads` 类别还会返回检测到的文件名与大小（只读） |
| `clean_junk` | 清理指定类别垃圾（`safe` 仅安全类 / `all` 全部 / 逗号分隔类别 id），**执行前弹窗汇总确认**（含检测到的文件清单） |
| `delete_path` / `delete_registry_key` / `delete_registry_value` | 删除文件 / 文件夹 / 注册表项 / 注册表值（**每次都会弹窗确认**） |

### 安全边界

- 所有删除工具在执行前都会弹出确认框，写明要删的完整路径与理由，默认按钮为「取消」；用户拒绝后模型不会再重试同一目标
- `clean_junk` 只能清理内置的 8 类白名单目录（临时 / 浏览器缓存 / 系统缓存 / 错误报告 / 开发工具缓存 / 下载文件夹与桌面上的安装程序及大文件 / 回收站 / 更新缓存），执行前同样弹窗汇总确认；不会删除符号链接指向的内容，也不会删除任何白名单之外的目录
- 本地硬性校验：禁止删除 Windows 目录、盘符根、Program Files / ProgramData / 用户目录等根目录，以及过短或通用名目录；禁止删除 `.sys` / `.drv` 驱动文件；注册表只允许 `SOFTWARE\` 下的软件专属键、卸载登记项（`...\CurrentVersion\Uninstall\<项>`）与开机启动项值（`...\CurrentVersion\Run` 下的值），`SOFTWARE\Microsoft`、`SOFTWARE\Classes` 等系统区域与 Run / RunOnce / Uninstall 容器键本身都拒绝操作
- 配置（含 API Key）保存在本机 `%APPDATA%\小轩清理大师\ai.cfg`，不会写入程序目录，也不会随程序打包分发；请不要把该文件或截图分享给他人
- 模型请求只发送到你填写的 API 地址；Ollama 本地模型可完全离线运行

## 重新编译

源码为 C# 5，使用系统自带的 .NET Framework 4.x 编译器即可（Windows 10/11 自带）：

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /out:小轩清理大师.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll 小轩清理大师.cs
```

32 位系统把 `Framework64` 改为 `Framework`。只想以普通权限试跑界面可加 `/define:NO_ELEVATION`。

## 文件

| 文件 | 说明 |
| ---- | ---- |
| `小轩清理大师.exe` | 主程序（WinForms，.NET Framework 4.6.2+） |
| `小轩清理大师.cs` | 完整源码（单文件） |
| `README.txt` | 纯文本版说明（随附 exe 分发） |
| `screenshot.png` | 界面截图 |
| `icon.png` | 应用头像 / 图标（1024×1024 透明底 PNG） |
| `app.ico` | 多尺寸图标（16–256px，已嵌入 exe 作为程序图标） |
