小轩清理大师 v2.5（极客版 · 含垃圾清理与 AI Agent 清理助手）
================================

文件说明
--------------------------------
小轩清理大师.exe        主程序（Windows 图形界面，双击运行）
小轩清理大师.cs         源码（需要重新编译时使用）
README.txt              本说明
screenshot.png          界面截图（可选）
icon.png                应用头像 / 图标（1024×1024 透明底 PNG）
app.ico                 多尺寸图标（16–256px，已嵌入 exe 作为程序图标）

运行环境
--------------------------------
Windows 10 / 11（64 位或 32 位）
依赖系统自带的 .NET Framework 4.6.2 及以上（Win10 / Win11 均自带），无需安装任何东西。
AI 功能需要能访问你填写的模型 API 地址；使用本地 Ollama 可以完全离线。

界面（GitHub Dark 极客终端风格 + 科技感层次）
--------------------------------
配色        采用 GitHub Primer 官方暗色设计令牌
            （#0D1117 背景 / #161B22 面板 / #30363D 边框 /
             #E6EDF3 文字 / #2F81F7 强调蓝 / #56D4DD 科技青 /
             #3FB950 绿 / #F85149 红 / #D29922 琥珀）
字体        英文 / 数字 / 标题：Cascadia Mono / Cascadia Code（GitHub 开源等宽字体），
            其次 JetBrains Mono、Consolas；
            中文界面与列表内容：微软雅黑 UI（避免等宽字体中文被拉宽，字距紧致清晰）
高分屏      声明 DPI 感知，125% / 150% / 200% 缩放下按物理像素直接绘制，
            文字不再被系统位图拉伸发糊；所有尺寸按系统 DPI 自动等比缩放
标题栏      Win11 / Win10 暗色标题栏（DWM 属性）+ 暗色滚动条
层次设计    主背景纵向渐变 + 点阵网格
            顶部渐变标题栏：发光竖条、版本 chip、权限徽章（圆点 + 文字）、
            「AI 助手」按钮、搜索框、底部透明→蓝→青渐变高亮线
            工具栏激活页签：蓝色底 + 底边高亮条
            列表卡片：细边框 + 四角青色科技角标 + 标题条
            （// INSTALLED PACKAGES + 数量 chip + 类型图例）
            类型列彩色圆角徽章：Store 蓝 / 桌面 灰白 / 框架 灰 / 系统 琥珀
            行状态指示条：悬停蓝 / 已勾选绿；表头排序高亮 + 排序三角
            状态栏：状态灯光晕 + 状态文本 + TOTAL/SHOWN/SELECTED 统计 +
            渐变进度条
勾选框      终端样式 [x] / [ ]
搜索框      终端提示符样式 "> 搜索应用名称或发布者…"，右侧 Ctrl+F 快捷键 chip
自绘控件    按钮、切换开关、表格表头、勾选列、状态栏、确认/结果弹窗全部自绘

界面功能
--------------------------------
搜索框          按名称 / 原名 / 包名 / 发布者实时筛选（Ctrl+F 聚焦，Esc 清空）
类型筛选        全部 / 桌面程序 / Store 应用（普通 Store 应用）/
                系统组件（受保护的特殊类型：框架 + 系统归为一类），
                按钮上显示各自数量
全选 / 清空选择 一键勾选或取消当前显示的条目（全选会跳过受保护组件）
列表            勾选框多选；点击列头按该列排序；可拖动调整列宽与列顺序；
                行悬停高亮；悬停名称显示原名 / 发布者 / 安装位置 / 包名
卸载选中        红色按钮，未勾选时禁用，勾选后显示已选数量
强制删除        先调用原卸载程序，再按启发式规则扫描残留并清理（详见下节）
垃圾清理        标题栏搜索框左侧按钮，自动扫描并清理系统垃圾与软件缓存（详见下节）
AI 助手         标题栏搜索框左侧按钮，打开 AI Agent 清理助手（详见下节）
状态栏          状态灯 + 状态文本 + TOTAL / SHOWN / SELECTED 统计 + 渐变进度条
快捷键          Ctrl+F 搜索，F5 刷新，搜索框内 Esc 清空 / ↓ 跳到列表

应用名称解析（让普通用户看得懂）
--------------------------------
Windows 的 Store 包身份名往往是 3AD8A913.xxx、GUID 这类看不懂的字符串；
注册表里的组件名也常是 Microsoft.WindowsCalculator、WindowsAppRuntime.1.5、
ASUS Aac_NBDT HAL、AntiCheatExpert 这类英文 / 技术名。
本工具按以下顺序把名称转成中文可读名称：
  1) 内置词典：约 40 个 Windows / Store 系统组件、常用应用（计算器、画图、
     记事本、照片、截图工具、终端、媒体播放器、时钟、录音机、便笺、手机连接、
     应用商店、Xbox Game Bar 等），以及华硕 / Office / Python / VC++ 常见组件
  2) 规则库：Windows 应用运行时（WindowsAppRuntime x.y）、WinUI XAML 组件库、
     C++ UWP 运行库、.NET 框架包、微软手写识别组件、Python X 组件（文档 /
     可执行文件 / 标准库 / pip 引导组件…）、Visual C++ 2015-2022 运行库、
     华硕 / AURA 外设与灯效组件等
  3) 技术名兜底：仍未匹配的系统 / 框架组件显示为「Windows 系统组件 · 原包名」
     或「运行库 · 原名」
  4) 原始名称不会丢失：搜索时原名与显示名都能搜到；悬停名称单元格可看到原名、
     发布者、安装位置、包名、包全名；残留扫描仍按系统原名匹配

类型列含义
--------------------------------
Store   普通 Store 应用
桌面    注册表安装的传统桌面程序
框架    运行库 / 依赖框架包（供其他应用共享使用）
系统    Windows 保留的系统组件（NonRemovable）

受保护组件（系统 / 框架）保护机制
--------------------------------
· 单独点击受保护组件的勾选框时，会弹出说明原因的确认框
  （默认按钮为“取消”，回车不会误确认）；选择“仍要选择”才会勾上。
· “全选”只勾选普通应用，自动跳过受保护组件。
· “卸载选中”的确认框会再次列出受保护组件及其原因，默认停在“取消”。
· 原因：系统组件通常不允许移除，强行卸载可能导致功能失效；
  框架被多个应用依赖，移除后相关应用可能无法启动。

两个勾选项
--------------------------------
静默卸载              优先使用程序自带的 QuietUninstallString；
                      MSI 安装的程序始终用 msiexec /x /qn /norestart
移除 Store 预装包     同时从系统映像移除该 Store 应用（按包身份名匹配），
                      新用户不再预装

强制删除（卸载 + 清扫残留）
--------------------------------
勾选要清理的应用后点「强制删除」：
① 先尝试调用原卸载程序 / 移除 Store 包（失败也不影响后续清理）；
② 按启发式规则扫描残留并列出清单，确认后逐项清理：
   · 卸载登记项本身（HKLM / HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\...）
   · SOFTWARE\<名称> 同名软件键（64 位 / 32 位 / 当前用户）
   · App Paths 中指向安装目录的项
   · 开机启动项 Run / RunOnce 中属于该软件的项
   · 安装目录及常见目录（Program Files、Program Files (x86)、ProgramData、
     LocalAppData、LocalAppData\Programs、AppData）下的同名文件夹
   · 桌面 / 开始菜单中的同名快捷方式
安全边界：Windows 目录、盘符根、Program Files / ProgramData / 用户目录等
根目录，以及 temp、tools、common 这类通用名目录一律跳过不删。
AI Agent 补充的候选残留（见下节）也会并入强制删除清单一起确认。

垃圾清理（自动扫描并清理无用的缓存与垃圾）
--------------------------------
点主界面右上角「垃圾清理」打开。窗口打开后自动在后台扫描，按类别显示大小，
安全类别默认勾选，谨慎类别需手动勾选：

  临时文件                 安全  %TEMP%、Windows\Temp 中的临时文件
  浏览器缓存               安全  Edge / Chrome / Brave / Vivaldi / Opera / Firefox
                                 的网页缓存、代码缓存、GPU 缓存（不影响书签 / 密码 / 历史）
  系统缩略图与着色器缓存   安全  thumbcache_*.db、iconcache_*.db、
                                 DirectX / NVIDIA / AMD / Intel 着色器缓存（会自动重建）
  错误报告与崩溃转储       安全  WER 队列 / 归档、CrashDumps 下的 .dmp
  开发工具缓存             安全  pip / uv / npm / Yarn / NuGet 下载缓存、VS Code 缓存
  回收站                   谨慎  清空回收站（无法还原，默认不勾选）
  Windows 更新缓存与预读   谨慎  SoftwareDistribution\Download、Prefetch\*.pf
                                 （下次更新 / 使用会自动重建，默认不勾选）

· 清理前弹窗列出每类大小与项数，默认停在「取消」，点「允许清理」才会执行
· 清理后不进入回收站，无法恢复；正在被占用的文件自动跳过并在完成后提示
· 清理完成后自动重新扫描
· 窗口右下角「AI 助手」一键把“扫描并清理安全垃圾”交给已配置的大模型助手：
  助手先调用 scan_junk 扫描并说明，再调用 clean_junk 并弹窗请你确认才清理
· 安全边界：只清理内置白名单缓存目录，跳过符号链接，不会删除系统 / 用户根目录

AI Agent 清理助手
--------------------------------
点主界面右上角「AI 助手」打开。首次使用会自动弹出「模型 API 设置」窗口：
选服务商预设 → 填 API Key → 点「测试连接」→ 保存。之后也能在助手窗口
右上角「设置」里修改。

内置服务商预设（OpenAI 兼容 / Anthropic 原生两种协议）：
  DeepSeek              https://api.deepseek.com/v1
  OpenAI                https://api.openai.com/v1
  通义千问（阿里云百炼） https://dashscope.aliyuncs.com/compatible-mode/v1
  Kimi（月之暗面）       https://api.moonshot.cn/v1
  智谱 GLM               https://open.bigmodel.cn/api/paas/v4
  硅基流动 SiliconFlow   https://api.siliconflow.cn/v1
  OpenRouter            https://openrouter.ai/api/v1
  Anthropic Claude      https://api.anthropic.com （原生 /v1/messages 接口）
  Ollama 本地模型        http://localhost:11434/v1 （可留空 Key）
  自定义                任意兼容 /chat/completions 或 /v1/messages 的地址
最大自动步数可选 8 / 12 / 20 步（一轮对话内模型最多连续调用工具的轮数）。

Agent 工作方式（与 Agent 框架一致的循环）：
  你的问题 → 模型思考 → 自主决定调用哪些本地工具 → 工具在本机执行并返回结果
  → 模型看到结果再决定下一步，直到给出结论或达到最大步数。

模型可调用的工具：
  list_installed_apps       列出已安装应用（可按关键词过滤）
  scan_leftovers            对指定桌面应用做残留启发式扫描
  add_leftover_candidate    把扫描没覆盖到的可疑残留加入该应用的强制删除候选
  list_folder               列出文件夹内容
  search_files              按名称关键词搜索文件 / 文件夹（最多 4 层）
  get_path_info             查看路径是否存在、大小、条目数、时间
  read_text_file            读取文本类文件内容（确认用途）
  registry_query            读取注册表项（只读）
  find_registry             按关键词搜索卸载登记项与 SOFTWARE 一级子键
  scan_junk                 扫描系统垃圾与软件缓存（7 大类，返回大小与风险等级，只读）
  clean_junk                清理垃圾（safe / all / 逗号分隔类别 id，执行前弹窗确认）
  delete_path               删除文件 / 文件夹（弹窗确认）
  delete_registry_key       删除注册表项（弹窗确认）
  delete_registry_value     删除注册表值，如开机启动项（弹窗确认）

安全边界（务必了解）：
  · 所有删除工具在执行前都会弹出确认框，写明要删的完整路径和模型给出的理由，
    默认按钮是「取消」；你点「允许删除」才会删除，拒绝后模型不会重试同一目标。
  · 本地硬性校验（不依赖模型自觉）：
    - 文件夹：拒绝 Windows 目录、盘符根、Program Files / ProgramData /
      用户目录等根目录，通用名目录（temp、tools、common 等）与过短路径
    - 文件：拒绝 Windows 目录下、盘符根目录下、.sys / .drv 驱动文件，
      单独的程序 / 库文件（.exe / .dll / .mui）不允许作为残留文件删除
    - 注册表：只允许 SOFTWARE\ 下的软件专属键（至少两级）、卸载登记项
      （...\CurrentVersion\Uninstall\<项>）与开机启动项值；SOFTWARE\Microsoft、
      SOFTWARE\Classes、SOFTWARE\Policies 等系统区域一律拒绝；
      Run / RunOnce / Uninstall 容器键本身不可删除
  · 配置（含 API Key）保存在本机 %APPDATA%\小轩清理大师\ai.cfg，
    不写入程序目录；分享程序或截图时不要带上该文件 / Key。
  · 请求只发往你填写的 API 地址；Ollama 本地模型可完全离线。

性能优化
--------------------------------
· 注册表与 Store 应用读取放到后台线程并行执行，界面不卡顿、可立即操作；
  注册表结果先到先显示，Store 结果到达后自动合并刷新
· 搜索输入 120ms 防抖，避免每敲一个字就重建列表
· 列表启用双缓冲、批量挂起布局；勾选统计避免重复 O(n²) 计算
· 去除 Application.DoEvents 反模式，卸载循环在后台线程执行，
  通过消息队列回调更新进度
· AI 请求与工具执行在后台线程进行，界面不卡顿，可随时点「停止」

注意事项
--------------------------------
1. 卸载 / 强制删除不可逆，请先用不重要的软件试用。
2. 不要卸载驱动、运行库、Microsoft Store 本体等系统组件；
   受保护组件已加确认保护，但仍请谨慎选择“仍要选择”。
3. Store 应用只对当前用户账户生效。
4. 首次运行时 Windows 可能提示“Windows 已保护你的电脑”：
   点“更多信息” → “仍要运行”。
5. 部分卸载程序会另起进程并立即返回，点“刷新”确认是否真的卸载成功。
6. AI Agent 由大模型决定调用哪个工具，虽然所有删除都必须人工确认且带本地
   安全校验，仍请看清弹窗里的路径与理由后再点「允许删除」。
7. 垃圾清理与回收站清空不可恢复；运行中的浏览器等程序占用的缓存文件会自动
   跳过，可先关闭相关程序再清理。

重新编译（可选）
--------------------------------
在 exe 所在目录打开 PowerShell 或命令提示符，执行：

& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:小轩清理大师.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll .\小轩清理大师.cs

32 位系统请把 Framework64 改为 Framework。
如只想以普通权限试跑界面，可加 /define:NO_ELEVATION 编译参数。
