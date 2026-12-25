<h1><img src="docs/assets/title.svg" width="100%" alt="DS3 GameHub Co-op"></h1>

[English](README.en.md) · [安装指南](docs/SETUP.md) · [常见问题](docs/TROUBLESHOOTING.md) · [更新记录](CHANGELOG.md)

《黑暗之魂 3》无缝联机的 GameHub 适配工具。安卓手机用盖世游戏开房，Windows 电脑加入。同一局域网可以直连，异地用 Tailscale。

**[下载 DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe)**　[下载无缝联机 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files)　[手机教程](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?role=phone#play)

在 Windows x64 上运行。工具会从 GitHub 和 GitLab 下载其余组件，约 20 MB。[离线安装](docs/SETUP.md#offline) · [校验值](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS)

## 第一次安装

两边各自准备一份有授权的游戏，先确认都能进入标题画面，再退出并备份存档。左上角应显示应用版本 **1.15.2**、规则 **1.35**。电脑需要登录 Steam。手机要有能运行本体的盖世游戏容器。

1. 在电脑上新建一个空文件夹，把 `DS3Coop.exe` 放进去，双击打开。
2. 拖入无缝联机 ZIP。点「选择游戏」，选中原版的 `DarkSoulsIII.exe`。独立副本会保存在工具所在的文件夹，约需 25 GB。[已有独立副本](docs/SETUP.md#existing)
3. 填两台设备的 IPv4。异地联机时，两边都填 Tailscale 里的地址。点「生成联机包」。

<img src="docs/assets/setup-zh.png" width="610" alt="Windows 联机工具，已选无缝 ZIP，使用示例局域网地址，只生成 Mod 文件">

图中留空了「电脑游戏」，适用于已经备好副本的玩家。请换成自己的地址。

## 进房

工具会新建 `Pair-日期-时间` 文件夹。**只把里面的 `Phone.zip` 私发给手机玩家。** 房间密码已配好。

| | 手机开房 | 电脑加入 |
| --- | --- | --- |
| 安装 | 备份后把 `Phone.zip` 解压到手机的 `DarkSoulsIII.exe` 旁 | 选择了游戏就直接打开 `PC\Game`。留空时先把其中的文件复制到独立副本 |
| 启动 | 原盖世容器选 `ds3sc_launcher.exe`，`dinput` 和 `dinput8` 优先原装 | 登录 Steam，双击电脑副本里的 `ds3sc_launcher.exe` |
| 用道具 | 先用紫色 **结晶吊坠** | 再用灰色 **石质吊坠** |

两边标题都应显示 **Seamless Co-op v0.1.1**。新角色先在灰烬墓地第一个篝火坐一下。进房以后走到同一地点，两边都能看到对方移动就可以继续了。

> [!IMPORTANT]
> 下次直接用原来的两个启动器。重新生成会换身份和密码，可能看不到已有角色。电脑联机档用 `.u25`，手机用 `.m58`。保留原容器和 `LANProfile`，联机档请勿带回官方联机。

[手机只有普通标题](docs/TROUBLESHOOTING.md#title) · [搜不到房间](docs/TROUBLESHOOTING.md#room) · [新增手机或换地址](docs/SETUP.md#add-phone) · [恢复原版](docs/SETUP.md#restore)

## 兼容性

这是独立的 GameHub 适配器。原始版本在 OPPO Find N2 上验证了同场动作同步，在 Xiaomi 17 Pro Max 上确认了两人入房。v0.2.0 增加 Windows 配置工具，已验证下载、配包和文件检查，尚未使用新包重做双机联机。[测试记录与限制](docs/VERIFICATION.md)

[适配器源码](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/mod/gamehub/src) · [原始版本](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/gamehub-baseline) · [编译与测试](CONTRIBUTING.md) · [MIT](LICENSE) · [第三方组件](THIRD_PARTY.md)
