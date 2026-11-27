# 时刻 macOS Monterey 测试版

目标系统：macOS 12.7.6（最低声明 12.0）。Electron 固定在 43 主版本，不升级至已移除 macOS 12 支持的 44。

GitHub Actions 构建 x64（Intel）与 arm64（Apple 芯片）的 DMG 和 ZIP。进入 Actions → Build macOS 12 compatible app → 成功运行 → Artifacts 下载。DMG 打开后将“时刻”拖入应用程序；ZIP 解压后得到应用。

目前没有 Developer ID 签名和 Apple 公证，系统可能阻止启动。这是测试构建，不能视为正式签名发行版。不提供关闭系统安全功能的脚本。

云端启动检查只验证当前云 Mac 上界面初始化，不代表已在 macOS 12.7.6 实测。安装、图片选择、拖入、预览、修补、下载及再次导入仍需在目标系统验证。应用本身使用本地网页和内置 Chromium，不需要用户安装浏览器或 Node。
