**简体中文** · [English](README.en.md)

<img src="./docs/assets/bridge.webp" width="100%" alt="桌面显示器和横屏手机之间，一座石桥连接两位在营火旁会合的旅人">

# DS3 GameHub Co-op

在安卓手机上开房，让 Windows 电脑上的朋友加入你的《黑暗之魂 3》世界。游戏在手机的盖世游戏（GameHub）中本地运行。两人可以在同一局域网组队，也可以通过 Tailscale 异地联机。

[下载 Windows 工具包](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3-GameHub-Coop-win-x64.zip) · [安装指南](docs/SETUP.md) · [双端操作卡](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/) · [故障排查](docs/TROUBLESHOOTING.md)

[![Windows CI](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/actions/workflows/ci.yml)
[![GitHub Release](https://img.shields.io/github/v/release/Sanssssssssssssssss/ds3-gamehub-coop)](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest)
[![License](https://img.shields.io/badge/license-MIT-356555)](LICENSE)

## 🧭 开始之前

**先确认电脑和手机都能进入原版标题画面。** 如果手机仍然黑屏，先检查容器和图形驱动。

- 两端各自准备可用的授权游戏副本，版本 **1.15.2**，规则 **1.35**。实测使用 Seamless Co-op **0.1.1**，电脑保持 Steam 在线。
- 准备一份独立的游戏目录，备份存档。下载包提供手机启动器、ASI 适配器和配置工具。游戏、无缝本体和网络组件请从[上游项目](docs/SETUP.md)取得。
- 在 Windows 上解压工具包。用 PowerShell 5.1 或 7 打开解压目录。GitHub 自动生成的 Source code 压缩包需要[先编译](CONTRIBUTING.md)。

## ⚡ 第一次联机

**1. 检查依赖。** 把[四组组件](docs/SETUP.md)分别解压到 `parts` 的子目录。工具会按 SHA-256 识别文件，可以保留原来的目录结构。

```powershell
.\Prepare.ps1 -CheckOnly
```

**2. 生成配置。** 按提示依次输入电脑、手机的内网 IPv4。两台设备都拥有并安装了两部 DLC 时，在命令末尾加 `-BothDlc`。

```powershell
.\Prepare.ps1
```

**3. 分别复制。** 打开生成的 `Pair-…` 目录，把下表对应文件夹里的内容复制到各自 `DarkSoulsIII.exe` 旁。两个启动器同名，作用不同。

| 设备 | 从哪里复制 | 进入游戏后 | 联机存档 |
| --- | --- | --- | --- |
| 手机 | `Phone/Game/` | 从盖世启动，使用紫色结晶吊坠开房 | `.m58` |
| 电脑 | `PC/Game/` | 从独立目录启动，使用灰色石质吊坠加入 | `.u25` |

两端都选 `ds3sc_launcher.exe`。标题应显示 **Seamless Co-op v0.1.1**。新角色先在灰烬墓地第一个篝火休息，再使用吊坠。到同一区域，确认两人都能看到对方走动。

> [!IMPORTANT]
> 再次联机直接使用原入口。重新生成会创建新身份和房间密码。请私下保管 `Pair-…`，给朋友只发对应设备的文件夹。[给现有电脑加一台手机](docs/SETUP.md#add-phone)

## 📱 已验证的组合

| 手机 | 实机结果 |
| --- | --- |
| OPPO Find N2 | 手机开房，电脑加入。两端同场，玩家确认动作同步。 |
| Xiaomi 17 Pro Max | 无缝标题正常，电脑加入后房间显示两名玩家。 |

记录来自原始适配器。新版增加启动前检查，已验证编译和离线配对，仍需双机长时间测试。OPPO 曾出现 Vulkan 设备丢失，异地联机也出现过中断。[版本与测试范围](docs/VERIFICATION.md)

## 🧰 项目内容

[手机适配器分支](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/mod/gamehub) · [原始基线](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/gamehub-baseline) · [编译与测试](CONTRIBUTING.md) · [更新记录](CHANGELOG.md)

这是独立的社区适配项目。`SeamlessInit.asi` 调用已有的插件入口，`Prepare.ps1` 为两端生成配套配置。原版 Seamless Co-op 由 LukeYui 维护。本项目代码采用 [MIT 许可证](LICENSE)，[第三方组件](THIRD_PARTY.md)按各自许可使用。
