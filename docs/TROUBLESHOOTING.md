[首页](../README.md) · [安装指南](SETUP.md) · [English](#english)

# 故障排查

[生成失败](#build) · [无法定位手机包](#archive) · [手机黑屏或原版标题](#title) · [搜不到房间](#room) · [掉线](#disconnect) · [角色不见了](#saves)

<a id="build"></a>
## 电脑没生成联机包

| 窗口提示 | 先查这里 |
| --- | --- |
| Seamless 缺失或版本不符 | 把《黑暗之魂 3》无缝联机 **0.1.1** 的完整原包拖进窗口。已选 ZIP 会先单独校验，`parts` 中有正确文件也无法补齐错选的 ZIP |
| Loader、Bridge 或 Goldberg 下载失败 | [只补提示的组件](SETUP.md#offline)。如果报某个压缩包无法读取，把它移出 `parts` 后重试 |
| 地址无效或混用了网络 | [核对两端 IPv4](SETUP.md#network)，应当互不相同，不带端口。异地时，两边都填 Tailscale 地址 |
| 找不到原版或校验未通过 | [选择原版文件](SETUP.md#existing)，工具放在游戏目录外。检查报错中的文件和 DLC 选项。若 Steam 原版被改过，先备份并移走额外的 `ds3sc_launcher.exe` 和其他 Mod 文件，再用 Steam 验证游戏文件完整性 |
| 复制空间不足 | 工具所在的 NTFS 或 exFAT 盘建议预留 28 GB。已有独立副本可点「清除」，生成后手动复制 `PC\Game` 的内容 |

<a id="archive"></a>
## 「定位 Phone.zip」变灰了

把 `DS3Coop.exe` 放在 `Pair-…` 旁边，重开工具。有多组时，从列表选回上次玩的配对。若找不到它，请检查 `PC\Game` 和 `Phone\Game` 是否都在。按报错恢复文件，点「检查手机包和配置」。**检查范围是电脑里的配对目录。** 手机实际解压位置需在手机上另查。

| 报错 | 处理方法 |
| --- | --- |
| `Phone.zip` 缺失、损坏或与 `Phone\Game` 不一致 | 找回当时私发的原包，放回对应的 `Pair-…`。仍不一致时，从同一份备份恢复 `Phone\Game` |
| 文件缺失或被改动 | 按窗口中的相对路径恢复。两端的 `ds3sc_launcher.exe` 同名，不能互换 |
| `DLC.txt` 或 `depots.txt` 有误 | 从同一组备份恢复两个文件。两端都用基础版或都用双 DLC |
| 身份、密码或存档后缀有误 | 核对是否混用了两组配对，按[原角色恢复步骤](#saves)找回对应目录 |

如果两端仍能一起玩，继续用原来的启动器。无需为补一个压缩包新建配对。

<a id="title"></a>
## 手机黑屏或只看到原版标题

**原版本体也黑屏**　先[恢复原来的游戏目录和入口](SETUP.md#restore)，确认盖世容器能进原版标题，再装联机包。[OPPO 实测设置](SETUP.md#oppo)供参考。

**提示无法登录服务器**　取消重试，找标题上的 `Seamless Co-op v0.1.1`。两边都有标记就查[搜房步骤](#room)。手机缺少标记时按顺序检查。

1. **看目录。** `DarkSoulsIII.exe`、`ds3sc_launcher.exe`、`SeamlessInit.asi` 和 `dinput8.dll` 应[在同一层](SETUP.md#android)。盖世入口必须选手机包里的 `ds3sc_launcher.exe`。
2. **查缺失文件。** 临时将启动参数设为 `--check`，运行一次。这次只会写出 `GameHub-check.txt`，随后退出。打开游戏目录里这份新报告。`Missing files: 0` 表示检查的 11 个文件都在。有 `Missing:` 就按路径补齐。没有新报告时，核对启动器来源、参数和目录写权限。**检查完清空启动参数。**
3. **查加载记录。** 将 `dinput` 和 `dinput8` 都设为优先原装（Native），正常启动一次。`SeamlessInit.log` 每次追加记录，请看文件末尾最近一次 `ASI ready` 后面的内容。

| 最新记录 | 接下来做什么 |
| --- | --- |
| 没有新的 `ASI ready` | 核对是否仍在原容器，检查 DLL 设置和解压层级 |
| `ds3sc.dll unavailable`、`LoadLibrary failed` 或 `entry point missing` | 核对 `SeamlessCoop\ds3sc.dll` 来自本次手机包，确认版本为 0.1.1。保留错误行末尾的数字 |
| `another loader already active` | 已有加载器载入同一 DLL，本次跳过。检查是否还在使用另一套 Mod 加载配置 |
| `initialization incomplete` | 本次初始化没有完成。保留从 `ASI ready` 开始的记录，注明盖世、兼容层和转译器版本 |
| `modengine_ext_init returned 1` 后接 `extension present 1` | 初始化已返回成功。回到标题确认无缝版本，再进角色 |

<a id="room"></a>
## 两边都有无缝标记，搜不到房间

1. 确认两边都为 **1.15.2 / 1.35** 和 **Seamless Co-op v0.1.1**。手机先用紫色「结晶吊坠」（Crystalline Pendant），电脑再用灰色「石质吊坠」（Stone Pendant）。[查看会合步骤](SETUP.md#play)
2. 如果看到 `No sessions found`，先检查手机包来自这台电脑当前的配对。退出游戏，打开两边**实际启动的游戏目录**，按下表核对。曾换网络时，按[地址变更](SETUP.md#address)处理。
3. 异地时，在 Windows 终端执行 `tailscale ping <手机地址>`，把尖括号和其中的文字一起换成手机的 Tailscale IPv4。收到 `pong` 表示组网有回应，仍需进游戏确认能入房。`via DERP` 表示经过中继。[连接方式](https://tailscale.com/docs/reference/connection-types)

| 相对游戏目录的文件 | 预期值 |
| --- | --- |
| `steam_settings\custom_broadcasts.txt` | 电脑列出手机地址，手机写电脑地址 |
| `LANProfile\settings\listen_port.txt` | 两边都是 `47584` |
| `LANProfile\settings\user_steam_id.txt` | 两边编号不同 |
| `SeamlessCoop\ds3sc_settings.ini` | `cooppassword` 相同。`save_file_extension` 在电脑为 `u25`，在手机为 `m58` |

<a id="disconnect"></a>
## 画面卡住或中途断开

**进程退出**　记录哪一端先退出和当时的时间。手机画面冻结时，查看游戏目录的 `DS3Diag` 下，同一时间的图形日志是否有 `VK_ERROR_DEVICE_LOST`。

**两端游戏还在运行**　重复上面的网络检查。手机从 Wi-Fi 切到流量后一直超时，可固定一种网络，重新连接 Tailscale，确认应用能在后台联网。检查手机是否开启了其他 VPN。[安卓切网案例](https://github.com/tailscale/tailscale/issues/19783) · [多 VPN 限制](https://tailscale.com/docs/reference/faq/other-vpns)

<a id="saves"></a>
## 看不到原来的角色

先保留现状，暂缓新建配对。找回上次用的游戏副本、盖世容器和各自的 `LANProfile`。在备份里核对电脑 `.u25`、手机 `.m58` 存档。`Phone.zip` 里没有角色进度。[继续原角色](SETUP.md#add-phone)

反馈时写清两端版本、最后成功的一步和出错的那一行。遮住个人路径、地址和玩家编号。不要公开 `Phone.zip`、配置文件、房间密码或存档。

---

<a id="english"></a>
# Troubleshooting

[Installation guide](SETUP.en.md) · [Pair creation](#build-en) · [Phone.zip](#archive-en) · [Android launch](#title-en) · [Missing host](#room-en) · [Disconnects](#disconnect-en) · [Missing characters](#saves-en)

<a id="build-en"></a>
## Pair creation failed

| Message | First check |
| --- | --- |
| Missing or mismatched Seamless files | Drop the complete Dark Souls III **Seamless Co-op 0.1.1** ZIP into the window. The selected ZIP must pass on its own, even if `parts` has a valid copy. |
| Loader, Bridge or Goldberg download failed | [Add the named component](SETUP.en.md#offline). Move any unreadable archive out of `parts` and retry. |
| Invalid addresses or mixed networks | [Check both IPv4 addresses](SETUP.en.md#network). Use two different addresses without ports. For remote play, use both Tailscale addresses. |
| Original game missing or a file differs | [Select the original game](SETUP.en.md#existing). Keep the app outside the game folder. Check the named file and DLC selection. If you modified the Steam installation, back up and move any extra `ds3sc_launcher.exe` and other mod files out of the folder before verifying game files in Steam. |
| Insufficient space | Allow 28 GB on the NTFS or exFAT drive containing the app. If you already have a separate copy, click **Clear** and install the contents of `PC\Game` manually after setup. |

<a id="archive-en"></a>
## Show Phone.zip is disabled

Reopen `DS3Coop.exe` beside the `Pair-…` folders. If several pairs appear, select the one you used last. If yours is missing, check for both `PC\Game` and `Phone\Game` inside it. Restore the files listed in the error, then click **Check files**. This checks the pair stored on Windows. Check the extraction location separately on the phone.

| Message | What to restore |
| --- | --- |
| `Phone.zip` is missing, damaged or differs from `Phone\Game` | Put the archive you originally shared back in the matching `Pair-…` folder. If it still differs, restore `Phone\Game` from the same backup. |
| Missing or changed file | Restore the relative path shown. The two `ds3sc_launcher.exe` files have different contents. Keep each on its own device. |
| `DLC.txt` or `depots.txt` mismatch | Restore both files from the same backup. Both players must use the base game or both expansions. |
| Player ID, password or save extension error | Check for files from another pair. [Find your original profiles](#saves-en). |

If you can still play together, keep using the current launchers. Creating a new pair to replace a missing ZIP will change both identities.

<a id="title-en"></a>
## Black screen or vanilla title on Android

**The original game also shows a black screen.** [Restore the original folder and entry](SETUP.en.md#restore). Get the game to the title screen before installing the mod. See [OPPO settings](SETUP.en.md#oppo) for one tested configuration.

**Server login failed.** Cancel the retry prompt. Look for `Seamless Co-op v0.1.1`. If both players see it, go to [Missing host](#room-en). If the phone lacks the mod label, check these in order.

1. **Check the folder.** `DarkSoulsIII.exe`, `ds3sc_launcher.exe`, `SeamlessInit.asi` and `dinput8.dll` should be [side by side](SETUP.en.md#android). The GameHub entry should point to the launcher from the phone archive.
2. **Check for missing files.** Temporarily set the launch arguments to `--check`. Run once. The launcher writes `GameHub-check.txt` and exits without starting the game. Look in the game folder for the new report. `Missing files: 0` means all 11 files checked are present. Restore any paths listed after `Missing:`. If no fresh report appears, check the launcher, arguments and write permissions. **Clear the launch arguments when done.**
3. **Read the latest launch log.** Set both `dinput` and `dinput8` to prefer **Native** and launch normally. `SeamlessInit.log` appends each new run to the file. Start at the last `ASI ready` line.

| Latest entry | Next step |
| --- | --- |
| No new `ASI ready` | Check the container, DLL preferences and folder layout. |
| `ds3sc.dll unavailable`, `LoadLibrary failed` or `entry point missing` | Check that `SeamlessCoop\ds3sc.dll` came from the matching phone archive for 0.1.1. Keep the numeric error at the end of the line. |
| `another loader already active` | The DLL is already loaded. Check for a second mod loader in this game copy. |
| `initialization incomplete` | Save the lines from `ASI ready` onward and note the GameHub, compatibility layer and translator versions. |
| `modengine_ext_init returned 1` followed by `extension present 1` | Initialization succeeded. Check the title screen for the mod version before loading a character. |

<a id="room-en"></a>
## Both players see the mod but the host is missing

1. Check **1.15.2 / 1.35** and **Seamless Co-op v0.1.1** on both title screens. Android opens the world with the purple **Crystalline Pendant**. Windows joins with the grey **Stone Pendant**. [Meet in game](SETUP.en.md#play)
2. If you see `No sessions found`, confirm the phone received the PC’s current pair. Quit and check the files below in the **game folder each player launches**. If you changed networks, [update the addresses](SETUP.en.md#address).
3. On different networks, run `tailscale ping <phone-ip>` in a Windows terminal. Replace the entire placeholder with the phone’s Tailscale IPv4. A `pong` confirms a Tailscale response. You still need to join in game. `via DERP` indicates a relay. [Connection types](https://tailscale.com/docs/reference/connection-types)

| File relative to the game folder | Expected value |
| --- | --- |
| `steam_settings\custom_broadcasts.txt` | The PC lists the phone address. The phone lists the PC address. |
| `LANProfile\settings\listen_port.txt` | `47584` on both devices |
| `LANProfile\settings\user_steam_id.txt` | Different IDs |
| `SeamlessCoop\ds3sc_settings.ini` | Matching `cooppassword`. Set `save_file_extension` to `u25` on PC and `m58` on Android. |

<a id="disconnect-en"></a>
## Freeze or disconnect

**A game exited.** Record which game exited first and when. If the phone display froze, check for `VK_ERROR_DEVICE_LOST` at that time in the game’s `DS3Diag` graphics logs.

**Both games are still running.** Repeat the connection check. If the phone times out after switching from Wi-Fi to mobile data, stay on one network and reconnect Tailscale. Allow it to run in the background. Check for a second VPN on the phone. [Android network changes](https://github.com/tailscale/tailscale/issues/19783) · [Other VPNs](https://tailscale.com/docs/reference/faq/other-vpns)

<a id="saves-en"></a>
## Missing characters

Keep your current files and avoid creating another pair. Find your previous game copy, GameHub container and `LANProfile` folders. Check your backups for `.u25` saves on PC and `.m58` saves on Android. `Phone.zip` contains no character progress. [Keep your characters](SETUP.en.md#add-phone)

When reporting a problem, include both versions, the last successful step and the error line. Redact personal paths, addresses and player IDs. Keep phone archives, settings, room passwords and saves private.
