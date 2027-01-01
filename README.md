# AppUninstaller v2.2

Windows 应用卸载工具（C# WinForms 单文件，不依赖任何第三方组件）—— GitHub Dark 极客终端风界面，提供批量卸载桌面程序与 Microsoft Store 应用的能力，并对系统保留组件 / 运行库框架做了保护。

![界面截图](screenshot.png)

## 特性

- **GitHub Dark 极客界面**：[GitHub Primer](https://primer.style/foundations/color) 官方暗色令牌；英文/数字使用开源等宽字体 Cascadia Code，中文使用微软雅黑 UI；高分屏 DPI 感知，125% / 150% / 200% 缩放下文字按物理像素绘制不发糊
- **科技感层次**：渐变标题栏 + 发光竖条 + 版本/权限徽章；渐变高亮分隔线；点阵背景；卡片四角科技角标；类型列彩色圆角徽章；激活页签下划线；渐变进度条；暗色滚动条
- **Store 应用友好名称**：按 应用清单 DisplayName → 开始菜单名 → 安装目录名 → 包身份名 依次解析，把 `3AD8A913.xxx` 这类乱码包名显示成可读名称
- **类型标注**：`桌面`（注册表安装）/ `Store` / `框架`（运行库）/ `系统`（Windows 保留）
- **受保护组件保护**：
  - 点击 `系统` / `框架` 的勾选框会弹出说明原因的确认框，默认按钮为「取消」，回车不会误确认，选择「仍要选择」才会生效
  - 「全选」自动跳过受保护组件
  - 「卸载选中」的确认框会再次列出受保护组件及原因
- **性能**：注册表与 Store 应用双路后台并行加载（先到先显示）、120ms 搜索防抖、DataGridView 双缓冲、卸载循环后台线程执行
- **批量卸载**：静默卸载（QuietUninstallString / msiexec 静默）、可选移除 Store 预装包（移除后新用户不再预装）
- **快捷键**：`Ctrl+F` 搜索、`F5` 刷新、`Esc` 清空、`↓` 从搜索框跳到列表

## 类型说明

| 类型 | 含义 | 是否受保护 |
| ---- | ---- | ---- |
| 桌面 | 注册表 `Uninstall` 中登记的传统桌面程序 | 否 |
| Store | 普通 Microsoft Store 应用 | 否 |
| 框架 | 运行库 / 依赖框架包，被多个 Store 应用共享 | 是（确认后可选） |
| 系统 | Windows 保留的系统组件（NonRemovable） | 是（确认后可选） |

## 使用

1. 下载 `AppUninstaller-v2.exe` 双击运行（会请求管理员权限，卸载必需）
2. 首次运行若提示「Windows 已保护你的电脑」，点「更多信息」→「仍要运行」
3. 搜索或筛选要卸载的应用，勾选后点「卸载选中」
4. 受保护组件需单独点击勾选框，阅读原因并确认「仍要选择」

> 卸载不可逆，请谨慎操作。Store 应用只对当前用户账户生效。

## 重新编译

源码为 C# 5，使用系统自带的 .NET Framework 4.x 编译器即可（Windows 10/11 自带）：

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /out:AppUninstaller-v2.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll AppUninstaller-v2.cs
```

32 位系统把 `Framework64` 改为 `Framework`。只想以普通权限试跑界面可加 `/define:NO_ELEVATION`。

## 文件

| 文件 | 说明 |
| ---- | ---- |
| `AppUninstaller-v2.exe` | 主程序（WinForms，.NET Framework 4.6.2+） |
| `AppUninstaller-v2.cs` | 完整源码（单文件） |
| `README.txt` | 纯文本版说明（随附 exe 分发） |
| `screenshot.png` | 界面截图 |
