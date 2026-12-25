# DS3 GameHub Co-op

[English](README.en.md) · [安装指南](docs/SETUP.md) · [故障排查](docs/TROUBLESHOOTING.md) · [更新记录](CHANGELOG.md) · [两台电脑联机请用 DS3 LAN](https://github.com/Sanssssssssssssssss/ds3-lan-coop)

用盖世游戏（GameHub）在安卓手机上开房，Windows 玩家通过《黑暗之魂 3》无缝联机加入。支持局域网和 Tailscale。

**[下载 DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe)**　[无缝联机 0.1.1 原包](https://www.nexusmods.com/darksouls3/mods/1895?tab=files)　[把手机步骤发给队友](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?role=phone#play)

已经联过机的玩家直接用原来的 `ds3sc_launcher.exe`。升级工具时，把新版放到原来的 `Pair-…` 文件夹旁边。**重新配对会换身份和密码。**

## 电脑上准备

两端各自准备有授权的游戏，确认都能进标题画面，左上角显示 **1.15.2 / 1.35**。退出游戏，备份存档和手机游戏目录。

1. 在游戏目录外新建文件夹，把 `DS3Coop.exe` 和无缝联机 ZIP 放在一起，打开工具。若未识别到 ZIP，直接拖入窗口。
2. 点「使用检测到的游戏」，或拖入 Steam 版的 `DarkSoulsIII.exe`。复制前请预留 28 GB。[已有独立副本可以留空](docs/SETUP.md#existing)。
3. 填两台设备的局域网 IPv4。异地联机时两边都填 Tailscale 地址。核对 DLC，点「生成联机包」。
4. 点「定位 Phone.zip」，只把这个包私发给手机玩家。包里有房间密码和内网地址。

<details>
<summary>查看 Windows 窗口和下载要求</summary>

<img src="docs/assets/setup-zh.png" width="600" alt="已提前准备独立副本，游戏路径留空。下方两格是示例局域网地址。">

需要 Windows x64 和 .NET Framework 4.8。程序未签名，可核对 [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS)。首次从 GitHub 和 GitLab 下载约 20 MB 组件。[离线安装](docs/SETUP.md#offline)

</details>

## 手机开房，电脑加入

**手机**　把 `Phone.zip` 解压到 `DarkSoulsIII.exe` 旁。在原来的盖世游戏容器里把启动程序改为 `ds3sc_launcher.exe`，将 `dinput` 和 `dinput8` 设为优先原装。[看手机目录示例](docs/SETUP.md#android)

**电脑**　登录 Steam，运行独立副本里的 `ds3sc_launcher.exe`。两端的启动器同名，文件不同。

两端标题都应显示 **Seamless Co-op v0.1.1**。新角色先在灰烬墓地第一个篝火休息。手机先用**紫色结晶吊坠**，电脑再用**灰色石质吊坠**。

## 常见问题

[只有原版标题](docs/TROUBLESHOOTING.md#title) · [搜不到房间](docs/TROUBLESHOOTING.md#room) · [找回原角色或换地址](docs/SETUP.md#add-phone) · [恢复原版](docs/SETUP.md#restore)

电脑联机档用 `.u25`，手机用 `.m58`。保留原来的 `LANProfile` 和盖世容器，另行备份进度。联机档请勿用于官方服务器。

原始适配器在 OPPO Find N2 上验证过同场同步，在 Xiaomi 17 Pro Max 上确认过两人进入同一房间。新版工具的检查仅覆盖文件和配置。[测试记录](docs/VERIFICATION.md)

[GameHub 分支](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/mod/gamehub/src) · [编译和测试](CONTRIBUTING.md) · [MIT](LICENSE) · [第三方组件](THIRD_PARTY.md)
