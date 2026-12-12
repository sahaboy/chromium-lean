<div align="center">

# Chromium Lean

**更轻量的 Chromium 发行版。**

同样的内核。同样的界面。同样可以登录 Google 账号并同步。
空闲时平均工作集比 Chrome 159 **低 8.1 倍**，私有内存**低 1.6 倍**，CPU 占用**低 1.5 倍**。

[**下载**](../../releases/latest) · [English](README.md) · [Русский](README.ru.md)

![Chromium](https://img.shields.io/badge/Chromium-159.0.8154.59-4285F4?style=flat-square)
![Platform](https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0078D6?style=flat-square)
![License](https://img.shields.io/badge/license-MIT%20%2B%20BSD--3--Clause-green?style=flat-square)

</div>

---

## 什么是 Chromium Lean？

Chromium Lean 是面向内存有限的电脑的轻量级 Chromium 构建。它保留熟悉的 Chromium 界面，
无需安装即可使用。

## 可用功能

- Chrome 应用商店与扩展
- 书签、密码和历史记录
- 55 种界面语言
- 便携运行：无需安装程序和管理员权限
- 没有更新器、系统服务和计划任务

---

## 性能测试

测试在同一台机器、同一 Chromium 159 内核、全新配置文件、仅打开一个较重页面的条件下进行。
CPU 按整个 4 核系统归一化。

**测试机：** Intel Core i5-2500K · 16 GB 内存 · Windows 10 22H2 · 64 位

### 两次测试的平均值

| 浏览器 | 进程数 | CPU（空闲） | 私有内存 | 工作集 |
|---|---:|---:|---:|---:|
| Chrome 159 | 8–9 | 4.6 % | 437 MB | 682 MB |
| **Chromium Lean** | 8 | **3.0 %** | **267 MB** | **84 MB** |
| **差异** | — | **低 1.5 倍** | **低 1.6 倍** | **低 8.1 倍** |

```
工作集，平均值（空闲）

Chrome 159     ████████████████████████████████  682 MB
Chromium Lean  ████                               84 MB
```

结果会因硬件、驱动和访问的网站而异。

---

## 安装

1. 打开[最新版本](../../releases/latest)。
2. 下载 `chromium-lean-159.0.8154.59-win64.zip` 及其 `.sha256` 文件。
3. 解压到任意文件夹（例如 `C:\ChromiumLean`）。
4. 运行 **`chrome.exe`**。

无需安装程序、管理员权限或注册表修改。卸载时关闭浏览器并删除文件夹即可。

> **Windows SmartScreen。** 可执行文件未进行代码签名，因此首次启动时 Windows 可能显示
> *“Windows 已保护你的电脑”*。点击**更多信息 → 仍要运行**。如需进一步确认，请先校验
> 压缩包的哈希（见下文）。

### 校验下载

```powershell
Get-FileHash .\chromium-lean-159.0.8154.59-win64.zip -Algorithm SHA256
Get-Content .\chromium-lean-159.0.8154.59-win64.zip.sha256
```

两个值必须一致。SHA-256 也会包含在版本说明中。

---

## 常见问题

**为什么 `chrome.exe` 只有 9 KB？**
它是一个小型启动器，用于启动实际浏览器 `chrome-bin.exe`。

**会自动更新吗？**
不会。更新通过下载新版本完成。没有后台更新器。

**安全吗？**
浏览器基于官方 Chromium 版本构建。启动器和脚本的源码在本仓库中公开，每个版本都附带
SHA-256 校验值。

**扩展和密码可用吗？**
可以。扩展、书签、密码和历史记录的行为与 Chromium 相同。

**应用商店提示“请改用 Chrome 浏览器”，这是问题吗？**
不是。该提示仅因本构建是 Chromium 而非 Chrome 才出现，不影响安装，扩展可以正常安装。

**支持 Windows 7 吗？**
内核为 Chromium 159，面向 Windows 10 和 11。上游构建不支持 Windows 7。

---

## 支持项目

Chromium Lean 免费提供并将一直免费。如果它为你的系统释放了数百兆内存，欢迎表达感谢：

**BTC**
```
bc1qjulp2pnqkwa60vrx3k8v970ryqehkvq5jqdfhv
```

**USDT / ETH / 任意 EVM 资产** —— Ethereum、Base、Polygon、Arbitrum、Optimism、BSC 及
其他 EVM 网络：
```
0x38ecb31d6c583f07397a75ed777fe2fd352efc96
```

谢谢。❤️

---

## 许可证

- 启动器、脚本和文档：**MIT** —— 见 [LICENSE](LICENSE)。
- Chromium 浏览器二进制和本地化资源：**BSD-3-Clause** —— 见 [NOTICE.md](NOTICE.md)。

Chromium 是 The Chromium Authors 的项目。Chromium Lean 是独立的重新打包。
