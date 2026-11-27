# 时刻 Minute Mark

离线批量图片时间地点水印工具，当前源码为 V1.8 测试版。

## 使用
用现代浏览器打开 src/index.html，无需联网或安装依赖。

## 功能
按上传顺序随机分配分钟时间、三种水印、样式设置、左右键预览、拖拽上传、ZIP 导出；框选本地纹理修补、放大镜、清晰度柔化与撤销；本工具新版导出图片可保留底图与编辑信息，再导入修改。

## 结构
- src/：完整网页源码与图标
- assets/：图标 PNG 和 ICO
- windows/Setup.cs：Windows 安装器源码

## 验证与限制
这是测试中的开发备份，尚未完成浏览器及安装流程全面验证。修补只能复制附近纹理，无法恢复被遮挡的真实物体细节。编辑信息附加在导出图片末尾，转码或压缩可能丢失，并使文件变大。
Windows 安装器仍是旧构建配置，后续正式打包需加入新增 studio.js 资源并更新版本号。

## Windows 构建
使用 .NET Framework C# 编译器，引用 System.Windows.Forms.dll、Microsoft.CSharp.dll；将 src 中全部文件以同名嵌入资源打包，使用 assets 中 ICO 作为 win32icon。