[首页](../README.md) · [English](SETUP.en.md) · [故障排查](TROUBLESHOOTING.md)

# 手机开房，电脑加入

**手机已收到 `Phone.zip`？** 直接看[盖世游戏设置](#android)。电脑玩家负责生成两端的文件。已经一起玩过，打开上次的两个启动器即可。

[电脑配对](#windows) · [进同一个世界](#play) · [换地址](#address) · [加手机](#new-phone) · [恢复原版](#restore)

<a id="windows"></a>
## 电脑上生成联机包

两人各自准备有授权的《黑暗之魂 3》。先用原来的入口启动，两端标题都应显示 **应用版本 1.15.2、规则 1.35**。退出游戏，分别备份游戏目录和存档。手机要保留原来能进游戏的盖世容器。

### 下载到同一个新文件夹

在 Windows x64 上准备 .NET Framework 4.8。在游戏目录外新建一个可写文件夹，例如 `D:\DS3Pair`，放入这两个文件。

| 文件 | 用途 |
| --- | --- |
| [DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe) | 在电脑上运行。程序未签名，可用 `Get-FileHash .\DS3Coop.exe` 核对同一版本的 [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS) |
| [Seamless Co-op 0.1.1 原始 ZIP](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | 在 Nexus Mods 选《黑暗之魂 3》版本，手动下载，保留 ZIP |

打开工具。文件名含 `Seamless` 的 ZIP 只有一份时，工具会自动选中。若显示的文件名不对，把正确的 ZIP 拖进窗口。

<a id="existing"></a>
### 选择电脑游戏目录

**第一次安装**　建议在工具所在的 NTFS 或 exFAT 盘预留 28 GB。点「使用检测到的游戏」选中 Steam 原版。鼠标停在按钮上能看到完整路径。未找到游戏时，在 Steam 库右键游戏，选「管理 → 浏览本地文件」，从 `Game` 文件夹拖入 `DarkSoulsIII.exe`。

工具会按 [1.15.2 清单](../templates/game-1.15.2.csv)复制和校验游戏。生成后点「打开电脑目录」，即可在 `PC\Game` 里找到启动器 `ds3sc_launcher.exe`。

**已备好独立游戏副本**　将「复制电脑游戏」留空，已选路径可点「清除」。生成后把 `PC\Game` **里面的文件和文件夹**复制到独立副本的 `DarkSoulsIII.exe` 旁。覆盖前先备份。保留 Steam 安装目录供原版使用。

<a id="network"></a>
### 填两个地址，生成一次

| 你们在哪里玩 | 「电脑 IPv4」和「手机 IPv4」各填什么 |
| --- | --- |
| 同一局域网 | 各自的内网 IPv4。示例中电脑为 `10.0.0.10`，手机为 `10.0.0.11` |
| 异地 | 两端连接 [Tailscale](https://tailscale.com/download)，确认能看到对方设备，分别从客户端复制各自的 Tailscale IPv4 |

只填四段数字，去掉端口。电脑有多张网卡时，请核对自动填写的地址。若提示混用地址，先检查是否一端填了 Wi-Fi 地址，另一端填了 Tailscale 地址。

![电脑端示例，已识别无缝 ZIP 和游戏，尚未选中复制游戏](assets/setup-zh.png)

两人都拥有并安装两部 DLC 才勾选该项，其余情况用基础版。点「生成联机包」。首次约需下载 20 MB 组件，下载失败可[离线补齐](#offline)。

看到「联机包已保存」后，点「定位 Phone.zip」，**只把 `Phone.zip` 私发给手机玩家**。压缩包包含房间密码、手机身份和电脑地址，不含游戏本体或角色存档。

```text
DS3Coop.exe
Pair-日期-时间/
  PC/Game/       电脑端文件
  Phone.zip      发给手机
  Phone/Game/    手机包的原始内容，用 USB 传输时可直接复制里面的文件
```

<a id="android"></a>
## 手机收到 Phone.zip 后

1. **先确认原版能开。** 用盖世游戏里原来的入口进标题，确认版本为 1.15.2 / 1.35。记下启动程序和 DLL 设置，退出游戏，备份手机游戏目录和存档。
2. **解压到游戏所在目录。** 找到原来的 `DarkSoulsIII.exe`，把 `Phone.zip` 里的全部内容解压到它旁边。若多出一层 `Phone` 文件夹，把里面的内容移上来。同名文件确认已备份后再覆盖。
3. **核对两个 EXE 在同一层。** 下面只列关键文件。手机必须用 `Phone.zip` 里的 `ds3sc_launcher.exe`，电脑端同名文件是另一个启动器。

```text
DARK SOULS III/
  DarkSoulsIII.exe
  ds3sc_launcher.exe
  dinput8.dll
  SeamlessInit.asi
  SeamlessCoop/
    ds3sc.dll
    ds3sc_settings.ini
  LANProfile/settings/
  steam_settings/custom_broadcasts.txt
```

4. **改原来的盖世入口。** 「选择启动程序」改为 `ds3sc_launcher.exe`，工作目录指向这两个 EXE 所在目录，启动参数留空。保留原容器、显卡驱动和转译配置。
5. **调整 DLL 设置。** 在容器里把 `dinput` 和 `dinput8` 都设为优先原装（Native）。启动后确认标题上有 **Seamless Co-op v0.1.1**。只有原版「登录」时，先查[手机启动日志](TROUBLESHOOTING.md#title)。

<a id="oppo"></a>
<details>
<summary>OPPO Find N2 的实测配置</summary>

| 设置 | 测试值 |
| --- | --- |
| 盖世游戏 | 6.3.2 |
| 兼容层 | Proton 11.0 ARM64X，FEX 20260103 游戏预设，ESync 开 |
| 图形 | Turnip 24.3.0 R12，DXVK 1.10.3，VKD3D 2.12 |
| 游戏 | 1280 × 720，低画质 |
| 环境变量 | `TU_DEBUG=noconform` |

这台 OPPO 曾遇到 Vulkan 设备丢失。其他机型请优先沿用能进原版的配置。[测试范围](VERIFICATION.md)

</details>

<a id="play"></a>
## 第一次会合

电脑登录 Steam，运行**独立副本**里的 `ds3sc_launcher.exe`。确认两边标题都有 **Seamless Co-op v0.1.1**。房间密码已写好。各自进入自己的角色，新角色先在灰烬墓地第一个篝火休息一次。

| 顺序 | 谁操作 | 背包道具 |
| --- | --- | --- |
| 开房 | 手机 | 紫色「结晶吊坠」Crystalline Pendant |
| 加入 | 电脑 | 灰色「石质吊坠」Stone Pendant |
| 断开 | 结束联机时 | 「锈蚀吊坠」Rusted Pendant |

两人在同一个篝火旁轮流移动，确认都能看见对方的动作。找不到房间时[检查两端地址](TROUBLESHOOTING.md#room)。默认关闭入侵，开启客机进度同步。断开后，各自从游戏菜单保存退出。

<a id="add-phone"></a>
## 继续原角色

下次直接用原来的启动器和盖世容器。保留各自的 `LANProfile` 和存档备份，电脑用 `.u25`，手机用 `.m58`。`Phone.zip` 只保存最初的安装文件。

升级工具时把新版 `DS3Coop.exe` 放在 `Pair-…` **旁边**。工具默认打开最新创建的一组。若有多组，从列表里选上次用的目录。点「检查手机包和配置」只会核对电脑上这份配对。[按钮变灰时找回原包](TROUBLESHOOTING.md#archive)。「新建其他配对」会回到填写页。点「生成联机包」后才会分配新身份和密码。旧配对仍可从列表选回。

<img src="assets/ready-zh.png" width="580" alt="重新打开已有配对后，可以定位手机包和电脑目录。">

<a id="address"></a>
### 换网后地址变了

退出游戏，备份**实际启动游戏的目录**下的 `steam_settings\custom_broadcasts.txt`。文件内每行一个对方地址。保留其他设备的行和原来的密码、身份。

| 哪一端换了地址 | 改哪里 |
| --- | --- |
| 手机 | 电脑游戏副本里的文件，替换旧手机地址 |
| 电脑 | 手机游戏目录里的文件，填新电脑地址 |
| 两端 | 分别按上面两行操作，保存后重启两端游戏 |

电脑上留存的 `Phone\Game` 要和 `Phone.zip` 保持一致。以后若重新解压旧包，记得在手机上更新电脑地址。

<a id="new-phone"></a>
### 给同一台电脑增加一部手机

只有新玩家才需要这一步。新手机会获得独立身份，电脑沿用原身份、房间密码和已有手机地址。

1. 下载并解压[完整工具包](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3-GameHub-Coop-win-x64.zip)。从[组件表](#offline)下载三份 ZIP，各解压到 `parts` 下的独立子目录，把两个 DLL 放入 `parts\Bridge`。只有图形工具能直接读取 ZIP。
2. 在工具包目录打开 PowerShell，把示例换成**电脑实际启动游戏的目录**、电脑地址和新手机地址。原配对启用了两部 DLC 时，在 `Prepare.ps1` 命令末尾加 `-BothDlc`。输出目录须为尚未使用的路径。

```powershell
$pc = 'D:\DS3Pair\Pair-home\PC\Game'
.\Prepare.ps1 -ExistingPC $pc -PCAddress 10.0.0.10 -PhoneAddress 10.0.0.12 -OutputDirectory .\Pair-next
.\Test-Pair.ps1 -Pair .\Pair-next -ExistingPC $pc
```

3. **先检查，再替换。** 此脚本只生成文件夹，检查时会提示 `Folder check only. No Phone.zip present.`。看到 `Offline folder checks passed.` 后，把 `Pair-next\Phone\Game` **里面的文件和文件夹**交给新手机，按[手机设置](#android)安装。
4. 备份电脑游戏副本的地址文件，再将 `Pair-next\PC-network-only\Game\steam_settings\custom_broadcasts.txt` 复制到副本的 `steam_settings` 中。三人同时联机尚未实测。

<a id="offline"></a>
## 离线准备组件

点「打开离线目录」，将报错的组件放入 `parts`，其余组件可继续在线获取。完全离线生成时，放齐下表文件并取消勾选下载。

| 组件 | 下载文件 | 在 `parts` 中的放法 |
| --- | --- | --- |
| Seamless | [无缝联机 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | 保留原始 ZIP，或在窗口选中原包 |
| Loader | [Ultimate ASI Loader 10.1.4 x64](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/download/v10.1.4/Ultimate-ASI-Loader-NoPDB_x64.zip) | 保留原始 ZIP |
| Bridge | [steam_api64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steam_api64.dll) 和 [steamclient64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steamclient64.dll) | 两个文件放进 `parts\Bridge` |
| Goldberg | [构建 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) | 保留完整 ZIP，工具选择常规 x64 版 |

窗口已选中的无缝 ZIP 会先单独校验。想只从 `parts` 读取时，把原包移入 `parts`，将错误的 ZIP 移到工具目录外，重开工具并确认 ZIP 一栏为空。

手动解压时让 Bridge 和 Goldberg 分开存放，两者都有 `steam_api64.dll`。工具根据 [SHA-256 清单](../parts.csv)识别文件。没有匹配的简体中文文本时，联机道具显示英文。

<a id="restore"></a>
## 恢复原版

退出游戏，单独备份联机存档。电脑从 Steam 启动原始安装。手机恢复安装前备份的完整游戏目录，入口改回 `DarkSoulsIII.exe`，恢复原来的 DLL 设置。保留联机存档供下次使用，请勿改名为 `.sl2` 进入官方联机。
