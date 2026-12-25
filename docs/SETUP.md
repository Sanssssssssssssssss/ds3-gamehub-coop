[首页](../README.md) · [English](SETUP.en.md) · [故障排查](TROUBLESHOOTING.md)

# 手机开房，电脑加入

只需要一个人在 Windows 上做配对。负责配对的人准备无缝联机原包和两台设备的地址。手机玩家收到 `Phone.zip` 后，可以直接从[手机设置](#android)开始。

## 准备

| 检查 | 需要看到什么 |
| --- | --- |
| 游戏 | 两端的原版都能进标题，版本 1.15.2，规则 1.35。手机上已用盖世游戏运行过这份游戏 |
| 电脑 | 64 位 Windows、.NET Framework 4.8、已登录的 Steam。工具需要一个可写的本地文件夹 |
| 备份 | 保留游戏原目录、当前存档和盖世游戏原容器。开始复制前退出两端游戏 |
| 地址 | 同一局域网用各自的内网 IPv4。异地先让两台设备在 [Tailscale](https://tailscale.com/download) 里互相可见，再从客户端复制地址 |

异地时两边通常都是 `100.` 开头的地址。填四段数字，不加端口。手机和电脑应使用同一种网络。已经填写的电脑地址来自本机网卡，使用多条网络时请核实。若工具提示两个地址来自不同网络，先检查是否把 Wi-Fi 地址和 Tailscale 地址混填了。

## 在电脑上配对

1. 新建一个空目录，例如 `D:\DS3Pair`。放入 [DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe)。发布版没有代码签名，可先核对 [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS)。
2. 到 [Nexus Mods](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) 下载 **Dark Souls III 的 Seamless Co-op 0.1.1**。保留原始 ZIP，放在工具旁。打开工具时，它会选择同目录中唯一一个文件名含 `Seamless` 的 ZIP。若有多个候选，请把需要的 ZIP 拖进窗口。
3. 要新建电脑副本，点「使用检测到的游戏」。鼠标停在按钮上能看到完整路径。若没找到游戏，在 Steam 库右键游戏，选「管理 → 浏览本地文件」，从 `Game` 文件夹拖入 `DarkSoulsIII.exe`。如果已经准备了独立副本，这一栏留空。
4. 确认电脑和手机地址。双方都拥有并安装两部 DLC 才勾选该项。点「生成联机包」。工具会获取缺少的组件，检查每个文件并生成两套配置。

<a id="existing"></a>
| 「复制电脑游戏」 | 完成后怎么做 |
| --- | --- |
| 选了 `DarkSoulsIII.exe` | 在工具所在的 NTFS 或 exFAT 盘预留 28 GB。工具会按 [1.15.2 文件清单](../templates/game-1.15.2.csv)复制并校验文件。若提示版本不符，先核对文件名和 DLC，再检查原版安装。点「打开电脑目录」即可找到启动器 |
| 留空 | 使用事先备好的独立游戏副本。把 `PC\Game` **里面的文件**复制到该副本的 `DarkSoulsIII.exe` 旁。覆盖前先备份。不要直接覆盖 Steam 安装目录 |

![Windows 配对界面，示例为已有独立副本的情况](assets/setup-zh.png)

生成完成后点「定位 Phone.zip」。工具已逐一比对压缩包和 `Phone\Game` 目录中的文件。把这个压缩包私发给手机玩家。它带有房间密码、手机身份和电脑内网地址。请勿上传到公开网盘、仓库或问题反馈中。

```text
Pair-…/
  PC/Game/         电脑端文件
  Phone.zip        发给手机，在游戏目录解压
  Phone/Game/      和 Phone.zip 内容相同，方便用 USB 复制
```

<a id="android"></a>
## 手机设置

1. 退出游戏。先备份当前游戏目录和存档。解压 `Phone.zip`，把解压出来的文件放到 `DarkSoulsIII.exe` 所在目录。同名文件确认已有备份后再覆盖。
2. 打开手机文件管理器核对层级。应看到下面列出的文件并排出现。如果解压工具额外建了 `Phone` 文件夹，把里面的内容移出来。
3. 打开盖世游戏，编辑原来能运行本体的入口。在「选择启动程序」里改选同目录的 **`ds3sc_launcher.exe`**。工作目录选该目录，启动参数留空。
4. 在容器的 DLL 设置里，把 `dinput` 和 `dinput8` 设为优先原装（Native）。沿用原来能进游戏的驱动和转译设置。
5. 启动一次。标题应有 **Seamless Co-op v0.1.1**。若只看到原版「登录」，先查[无缝未加载](TROUBLESHOOTING.md#title)。

```text
DARK SOULS III/
  DarkSoulsIII.exe
  ds3sc_launcher.exe
  dinput8.dll
  SeamlessInit.asi
  SeamlessCoop/ds3sc.dll
  LANProfile/settings/
  steam_settings/
```

<details>
<summary>OPPO Find N2 实测环境，供原版本体黑屏时参考</summary>

| 设置 | 测试值 |
| --- | --- |
| 盖世游戏 | 6.3.2 |
| 兼容层 | Proton 11.0 ARM64X，FEX 20260103 游戏预设，ESync 开 |
| 图形 | Turnip 24.3.0 R12，DXVK 1.10.3，VKD3D 2.12 |
| 游戏 | 1280 × 720，低画质 |
| 环境变量 | `TU_DEBUG=noconform` |

其他机型优先使用能运行本体的配置。曾在这台 OPPO 上遇到 Vulkan 设备丢失。

</details>

## 第一次会合

电脑登录 Steam，运行电脑副本里的 `ds3sc_launcher.exe`。两个启动器同名，电脑用无缝原版启动器，手机用本项目的适配器。不要互换。

| 顺序 | 操作 | 确认 |
| --- | --- | --- |
| 1 | 两人分别进自己的角色。新角色在灰烬墓地第一个篝火休息 | 背包出现联机吊坠 |
| 2 | 手机用紫色「结晶吊坠」 | 手机已开房 |
| 3 | 电脑用灰色「石质吊坠」 | 进入对方世界 |
| 4 | 两人到同一篝火，轮流移动 | 双方都能看到对方的动作 |

默认关闭入侵，开启客机进度同步。离开时用「锈蚀吊坠」断开，再从游戏菜单保存退出。下次直接用原来的入口。电脑端存档为 `.u25`，手机为 `.m58`。保留各自的容器、`LANProfile` 和存档。`Phone.zip` 只含最初的配置，游戏进度要另外备份。

<a id="offline"></a>
## 离线安装

如果已经在窗口里选了 ZIP，工具会先核对这个包。选错时直接改选完整原包。想完全从 `parts` 加载可以重开工具，留空 ZIP 一栏。

在线生成失败时，先看报错里写的是哪一项。点「打开离线目录」，将缺少的文件放入 `parts`。只需补失败的项，其余项可以继续在线获取。完全离线时放齐下表四组文件，取消勾选下载。

| 报错项 | 取得文件 | 放进 `parts` |
| --- | --- | --- |
| Seamless | [无缝联机 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | 原始 ZIP，也可在窗口选取 |
| Loader | [Ultimate ASI Loader 10.1.4 x64](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/download/v10.1.4/Ultimate-ASI-Loader-NoPDB_x64.zip) | `Ultimate-ASI-Loader-NoPDB_x64.zip` |
| Bridge | [steam_api64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steam_api64.dll) 和 [steamclient64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steamclient64.dll) | 两个文件放进 `parts\Bridge` |
| Goldberg | [构建 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) | 完整 ZIP，使用里面的常规 x64 版本 |

也可以分别解压到各自的子目录。Bridge 和 Goldberg 都有 `steam_api64.dll`，不要把两份解压在同一层。工具只接受[文件清单](../parts.csv)中 SHA-256 相符的组件。简体中文文本可选，缺少时使用英文。

<a id="add-phone"></a>
## 已有配对

**继续原角色。** 日常玩直接用原来的两个启动器。升级时把新版 `DS3Coop.exe` 放到 `Pair-…` 目录的上一级。工具打开后自动显示最近创建的一组。列表里有多组时，按目录名选之前用的那组。只有想换身份和密码时才点「新建其他配对」。

**检查文件。** 点「检查手机包和配置」。工具只读电脑上这组配对的文件，无法检查手机上实际解压的位置，也无法判断房间是否可加入。若「定位 Phone.zip」变灰，按[错误提示](TROUBLESHOOTING.md#archive)修复后再检查。

**地址变了。** 退出游戏并备份 `steam_settings\custom_broadcasts.txt`。手机地址变了就改电脑上的文件，电脑地址变了就改手机上的文件。每行一个对方地址。保留原身份和密码。

**给原有电脑再加一部手机。** 下载[完整工具包](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3-GameHub-Coop-win-x64.zip)并解压，将四组组件分开解压到 `parts`。从工具包目录运行以下命令，替换示例路径和地址。原来启用了两部 DLC 时，在第一条脚本命令末尾加 `-BothDlc`。

```powershell
$pc = 'D:\DS3Pair\Pair-home\PC\Game'
.\Prepare.ps1 -ExistingPC $pc -PCAddress 10.0.0.10 -PhoneAddress 10.0.0.12 -OutputDirectory .\Pair-next
.\Test-Pair.ps1 -Pair .\Pair-next -ExistingPC $pc
```

将 `Pair-next\Phone\Game` 中的文件交给新手机。备份电脑的地址文件，再复制 `Pair-next\PC-network-only\Game` 中的地址文件到对应位置。地址文件会保留旧手机的记录，三人同时游戏尚未实测。

<a id="restore"></a>
## 恢复原版

退出游戏。电脑从 Steam 的原始安装目录启动。手机恢复安装前备份的完整游戏目录，入口改回 `DarkSoulsIII.exe`，恢复之前的 DLL 设置。保留联机存档供下次使用，切勿将它们改成 `.sl2` 进入官方联机。
