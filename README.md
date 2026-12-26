# DS3 GameHub&nbsp;Co-op

[English](README.en.md)　[完整手册](docs/SETUP.md)　[图文指南](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/)　[常见问题](docs/TROUBLESHOOTING.md)　[两台电脑联机](https://github.com/Sanssssssssssssssss/ds3-lan-coop)

在安卓的盖世游戏里开《黑暗之魂 3》的世界，朋友从 Windows 加入。配对由电脑完成。手机玩家把自己的 IPv4 地址告诉电脑玩家，收到 `Phone.zip` 后按[手机步骤](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?role=phone#play)安装。

**[下载 DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe)**　[无缝 0.1.1 ZIP](https://www.nexusmods.com/darksouls3/mods/1895?tab=files)　[校验值](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS)

<img src="docs/assets/transfer.svg" width="100%" alt="安卓先把 IPv4 告诉电脑玩家，电脑生成 Phone.zip 后私发回手机。">

**以前一起玩过？** 继续用原来的启动器和盖世容器。新建配对会更换玩家身份和密码。[地址变了](docs/SETUP.md#address) · [找回角色](docs/TROUBLESHOOTING.md#saves)

## 电脑生成联机包

先在各自设备上启动一次有授权的游戏。确认两边的标题都显示 **1.15.2 / 1.35**，退出游戏，备份两端存档和手机上的游戏目录。

1. 把上面两个下载文件放在游戏目录外的新文件夹里，打开 `DS3Coop.exe`。如果没识别出无缝 ZIP，直接拖进窗口。
2. 点「使用检测到的游戏」创建独立副本，建议预留 **28 GB**。没看到按钮时，点「选择游戏…」，选 Steam 原版的 `DarkSoulsIII.exe`。已有独立副本时[把这一栏留空](docs/SETUP.md#existing)。
3. 同一局域网填两台设备的内网 IPv4。异地时[两边都填 Tailscale 地址](docs/SETUP.md#network)。检查自动填入的电脑地址。双方都拥有并安装了两部 DLC 才勾选。
4. 点「生成联机包」，完成后点「定位 Phone.zip」。只把 `Phone.zip` 私发给手机玩家。里面有房间密码和内网地址。

<details>
<summary>查看电脑配对窗口和下载要求</summary>

<img src="docs/assets/setup-zh.png" width="580" alt="已找到 Steam 安装，尚未选用。示例内网地址请换成自己两台设备的地址。">

Windows x64，.NET Framework 4.8。程序未签名。首次下载约 20 MB 组件。[离线准备](docs/SETUP.md#offline)

</details>

## 两人各自启动

**手机**　解压 `Phone.zip`，把包里的文件放到 `DarkSoulsIII.exe` 旁边。编辑原来的盖世游戏入口，选 `ds3sc_launcher.exe`，将 `dinput` 和 `dinput8` 设为优先原装（Native）。[核对文件位置](docs/SETUP.md#android)

**电脑**　登录 Steam，点「打开电脑目录」。如果生成时把「复制电脑游戏」留空，先把打开目录里的全部内容复制到独立副本的 `DarkSoulsIII.exe` 旁。再从独立副本运行 `ds3sc_launcher.exe`。两端的启动器同名，手机用的是专用版本，不能互换。

## 在篝火会合

两端标题都要有 **Seamless Co-op v0.1.1**。新角色先在灰烬墓地的第一个篝火休息。

| 顺序 | 设备 | 背包里的道具 |
| --- | --- | --- |
| 先开房 | 安卓手机 | 紫色「结晶吊坠」 `Crystalline Pendant` |
| 再加入 | Windows 电脑 | 灰色「石质吊坠」 `Stone Pendant` |

[只有原版标题](docs/TROUBLESHOOTING.md#title) · [找不到房间](docs/TROUBLESHOOTING.md#room) · [备份与恢复](docs/SETUP.md#restore)

原始适配器在 OPPO Find N2 上确认过角色同步，在 Xiaomi 17 Pro Max 上确认过两人进房。新版配对工具已核对文件和配置，手机实机联机尚未复测。[测试记录](docs/VERIFICATION.md)

[适配器源码](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/mod/gamehub/src) · [构建](CONTRIBUTING.md) · [组件来源](THIRD_PARTY.md) · [更新记录](CHANGELOG.md) · [MIT](LICENSE)
