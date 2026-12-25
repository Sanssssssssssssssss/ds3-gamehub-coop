[返回首页](../README.md) · [English](SETUP.en.md)

# 第一次和朋友联机

准备一台 Windows 电脑和一部已能用盖世游戏运行《黑暗之魂 3》的安卓手机。两端都要能独立进入标题画面。先备份各自的存档和游戏目录，再在副本里操作。

## 1. 下载工具和依赖

从 [Releases](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest) 下载 `DS3-GameHub-Coop-win-x64.zip` 和 `SHA256SUMS`。用 `Get-FileHash .\DS3-GameHub-Coop-win-x64.zip` 比对校验值，再解压。以下命令在解压后的工具目录运行。

在工具目录新建 `parts`。为每个项目单独建一个子目录，保留解压后的文件名。两个项目都提供了 `steam_api64.dll`，放在同一目录会互相覆盖。

| 取得组件 | 放入 `parts` 的文件 |
| --- | --- |
| [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | 解压完整压缩包。需要电脑启动器、`ds3sc.dll`、Crashpad 和英文语言文件。简体中文文件可选。 |
| [Ultimate ASI Loader 10.1.4](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/tag/v10.1.4) | x64 版本的 `dinput8.dll`。 |
| [DS3 LAN bridge](https://github.com/DaughterOfMars/ds3-seamless-splitscreen/tree/b24e372922edc747074d087a8b555425104060bc/prebuilt) | 固定提交 `b24e372` 的 `prebuilt` 目录，包含 `steam_api64.dll` 和 `steamclient64.dll`。 |
| [Goldberg 475342f0](https://mr_goldberg.gitlab.io/goldberg_emulator/) | 原项目的 Windows x64 常规构建，取压缩包根目录的 `steam_api64.dll`。工具复制时自动改名。 |

[依赖清单](../parts.csv)列出了每份文件的 SHA-256。当前只接受实测版本。若上游的最新包已变，按清单核对旧版。缺少可选的 `schinese.json` 时使用英文，版本不匹配时请移出错误文件。工具只在本地读文件。

## 2. 生成一对配置

异地联机先让两台设备加入同一个 [Tailscale 网络](https://tailscale.com/download)，从各自客户端读取 IPv4 地址。同一局域网也可以使用相互可达的内网地址。无需把游戏端口映射到公网。

以下用局域网示例地址。请将它们换成自己的地址，或直接运行 `.\Prepare.ps1` 按提示输入。

```powershell
.\Prepare.ps1 -CheckOnly
.\Prepare.ps1 -PCAddress 10.0.0.10 -PhoneAddress 10.0.0.11 -OutputDirectory .\Pair-home
.\Test-Pair.ps1 -Pair .\Pair-home
```

默认生成基础版配置。双方都拥有并安装两部 DLC 时，给生成命令加 `-BothDlc`。可用 `-Parts D:\MyParts` 指定其他依赖目录。生成位置必须是新目录。

## 3. 分别启动

1. 电脑保持 Steam 登录。把 `Pair-home\PC\Game` 里的内容复制到电脑的游戏副本，和 `DarkSoulsIII.exe` 放在同一层。
2. 把 `Pair-home\Phone\Game` 里的内容传到手机上对应位置。确认手机这份有 `SeamlessInit.asi`。不要覆盖电脑端的启动器。
3. 在盖世游戏的同一个容器里选择 `ds3sc_launcher.exe`，工作目录为对应的 Game 目录，启动参数留空。将 `dinput`、`dinput8` 设为优先原装（Native）。
4. 电脑运行自己那份 `ds3sc_launcher.exe`。两边都看到无缝版本号以后再选角色。

**OPPO Find N2 的实测设置**见下表。其他 GPU 请沿用能进入游戏的驱动组合。

| 盖世游戏 6.3.2 | 选项 |
| --- | --- |
| 兼容层 | Proton 11.0 ARM64X，FEX 20260103 游戏预设，ESync 开 |
| 图形 | Turnip 24.3.0 R12，DXVK 1.10.3，VKD3D 2.12 |
| 画面 | 1280 × 720，游戏内低画质 |
| 该设备的环境变量 | `TU_DEBUG=noconform` |

## 4. 确认同场并保存

新角色先在灰烬墓地第一个篝火休息。手机用紫色结晶吊坠开房，电脑用灰色石质吊坠加入。两人走到同一地点，分别移动，互相确认。仅能看到房间人数时，还差这一步。

默认同步客机进度，关闭入侵。退出时先用锈蚀吊坠断开，再通过游戏菜单保存并退出。保留原容器、`LANProfile` 和两端的 `Pair-home` 备份。电脑联机档后缀为 `.u25`，手机为 `.m58`。不要把联机存档改成原版后缀或用于官方联机。

<a id="add-phone"></a>
## 5. 保留电脑角色，再加一台手机

以下示例假设电脑已有本工具生成的配置。把 `$pc` 换为对应的游戏副本路径。若原来用了 `-BothDlc`，本次也使用同一选项。

```powershell
$pc = 'D:\DS3-Coop\Game'
.\Prepare.ps1 -ExistingPC $pc -PCAddress 10.0.0.10 -PhoneAddress 10.0.0.12 -OutputDirectory .\Pair-next
.\Test-Pair.ps1 -Pair .\Pair-next -ExistingPC $pc
```

将 `Phone\Game` 交给新手机。电脑只需在游戏退出后备份并替换 `steam_settings\custom_broadcasts.txt`，使用 `PC-network-only\Game` 下对应的文件。新文件保留原有队友。手机换网后需要重新配置地址时，手动更新原来那条地址，继续使用原身份。

## 恢复原状

退出游戏，保留联机档和身份备份。改回导入前的独立目录或还原完整的原目录备份。直接删除几个 DLL 可能留下被覆盖的入口。遇到问题先看[故障排查](TROUBLESHOOTING.md)。
