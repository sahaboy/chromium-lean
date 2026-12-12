<div align="center">

# Chromium Lean

**A lightweight distribution of Chromium.**

Same engine. Same UI. Same Google sign-in and Sync.
On average **8.1× less working set**, **1.6× less private memory** and **1.5× less CPU** at idle compared to Chrome 159.

[**Download**](../../releases/latest) · [Русский](README.ru.md) · [中文](README.zh-CN.md)

![Chromium](https://img.shields.io/badge/Chromium-159.0.8154.59-4285F4?style=flat-square)
![Platform](https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0078D6?style=flat-square)
![License](https://img.shields.io/badge/license-MIT%20%2B%20BSD--3--Clause-green?style=flat-square)

</div>

---

## What is Chromium Lean?

Chromium Lean is a lightweight build of Chromium for computers with limited RAM. It keeps the
familiar Chromium interface and works without installation.

## What works

- Chrome Web Store and extensions
- Bookmarks, passwords and history
- 55 interface languages
- Portable operation: no installer, no administrator rights
- No updater, no services, no scheduled tasks

---

## Benchmarks

Measurements were taken on a single machine with the same Chromium 159 engine, a fresh
profile and one heavy page open. CPU is normalised to the whole 4-core system.

**Test machine:** Intel Core i5-2500K · 16 GB RAM · Windows 10 22H2 · 64-bit

### Average of two idle tests

| Browser | Processes | CPU (idle) | Private memory | Working set |
|---|---:|---:|---:|---:|
| Chrome 159 | 8–9 | 4.6 % | 437 MB | 682 MB |
| **Chromium Lean** | 8 | **3.0 %** | **267 MB** | **84 MB** |
| **Difference** | — | **1.5× less** | **1.6× less** | **8.1× less** |

```
Working set, average (idle)

Chrome 159     ████████████████████████████████  682 MB
Chromium Lean  ████                               84 MB
```

Results depend on hardware, drivers and the sites visited.

---

## Installation

1. Open the [latest release](../../releases/latest).
2. Download `chromium-lean-159.0.8154.59-win64.zip` and its `.sha256` file.
3. Extract the archive to any folder (for example `C:\ChromiumLean`).
4. Run **`chrome.exe`**.

No installer, administrator rights or registry changes are required. To uninstall, close the
browser and delete the folder.

> **Windows SmartScreen.** The executables are not code-signed, so on first launch Windows
> may display *“Windows protected your PC”*. Click **More info → Run anyway**. For additional
> assurance, verify the archive hash first (below).

### Verify the download

```powershell
Get-FileHash .\chromium-lean-159.0.8154.59-win64.zip -Algorithm SHA256
Get-Content .\chromium-lean-159.0.8154.59-win64.zip.sha256
```

Both values must match. The SHA-256 is also included in the release description.

---

## FAQ

**Why is `chrome.exe` only 9 KB?**
It is a small launcher that starts the actual browser, `chrome-bin.exe`.

**Does it update automatically?**
No. Updates are installed by downloading a new release. There is no background updater.

**Is it safe?**
The browser is built from the official Chromium release. The launcher and script sources are
provided in this repository, and every release includes a SHA-256 checksum.

**Will extensions and passwords work?**
Yes. Extensions, bookmarks, passwords and history work as in Chromium.

**The store says "switch to Chrome browser". Is that a problem?**
No. The notice appears because this build is Chromium rather than Chrome, and it does not affect
installation — extensions install as usual.

**Does it work on Windows 7?**
The engine is Chromium 159, which targets Windows 10 and 11. Windows 7 is not supported by the
upstream build.

---

## Support the project

Chromium Lean is free of charge and will remain so. If it has freed several hundred megabytes
of RAM on your system, you may express your gratitude:

**BTC**
```
bc1qjulp2pnqkwa60vrx3k8v970ryqehkvq5jqdfhv
```

**USDT / ETH / any EVM asset** — Ethereum, Base, Polygon, Arbitrum, Optimism, BSC and other
EVM networks:
```
0x38ecb31d6c583f07397a75ed777fe2fd352efc96
```

Thank you. ❤️

---

## License

- Launcher, scripts and documentation: **MIT** — see [LICENSE](LICENSE).
- Chromium browser binaries and locale resources: **BSD-3-Clause** — see [NOTICE.md](NOTICE.md).

Chromium is a project of The Chromium Authors. Chromium Lean is an independent repackaging.
