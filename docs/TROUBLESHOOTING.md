[首页](../README.md) · [安装指南](SETUP.md) · [English](#english)

# 常见问题

## 生成联机包时出错

| 提示 | 怎么处理 |
| --- | --- |
| Seamless 缺失或版本不符 | 选择《黑暗之魂 3》无缝联机 **0.1.1** 的完整 ZIP。只选启动器或单独的 DLL 都不够 |
| Loader、Bridge 或 Goldberg 下载失败 | 打开[离线安装](SETUP.md#offline)，只补提示的组件。把损坏的旧压缩包移出 `parts` 后再试 |
| 地址无效 | 填两个不同的内网 IPv4。去掉端口、斜杠和空格。检查电脑地址是否取自正确的网卡 |
| 复制失败 | 退出游戏。选择原安装的 `DarkSoulsIII.exe`，把工具移到有足够空间的 NTFS 或 exFAT 盘。已有独立副本时留空游戏路径 |

<a id="archive"></a>
## 「定位 Phone.zip」变灰了

打开工具看当前的 `Pair-…` 路径。选错组就从下拉框切回上次的目录。按窗口里的提示处理，再点「检查手机包和配置」。

| 提示 | 处理方法 |
| --- | --- |
| `Phone.zip` 缺失或内容不同 | 先找回这次配对时私发的原包，放回 `Pair-…`。如仍报错，从同一份备份恢复 `Phone\Game` |
| 文件缺失或被改动 | 按提示中的相对路径从备份恢复。两个 `ds3sc_launcher.exe` 不能互换 |
| `DLC.txt` 或 `depots.txt` 有误 | 确认双方使用相同的基础版或双 DLC 配置。恢复同一组备份中的两个文件 |
| 一边是局域网，另一边是 Tailscale | 两台设备都在同一局域网时填内网地址。异地时从各自的 Tailscale 客户端复制 IPv4 |

原来的两台设备还能一起玩时，继续用原来的启动器即可。不要为找回一个压缩包重新配对。

<a id="title"></a>
## 手机黑屏或只有原版标题

**原版本体也黑屏。** 先在原容器恢复原版启动。可参考 [OPPO 设置](SETUP.md#android)。先让游戏进标题，再装联机包。

**只有原版标题或提示服务器登录失败。** 点取消，先找标题上的 `Seamless Co-op v0.1.1`。看不到版本号时按顺序查这三处。

1. 在 `DarkSoulsIII.exe` 同一层找 `SeamlessInit.asi`。缺少它通常是解压时多了一层目录，或者拿了电脑端文件。
2. 盖世入口选手机包里的 `ds3sc_launcher.exe`。临时加启动参数 `--check` 运行一次，查看同目录的 `GameHub-check.txt`。`Missing files: 0` 表示文件在位。**检查完清空启动参数。**
3. `dinput` 和 `dinput8` 设为优先原装，重新启动。看 `SeamlessInit.log` 最近一次记录。应依次出现 `modengine_ext_init returned 1` 和 `extension present 1`。没有新记录时先核对容器、入口和 DLL 设置。

<a id="room"></a>
## 能开房，搜不到对方

1. 看两端标题上的游戏版本和无缝版本。确认 `Phone.zip` 来自这台电脑当前的配对目录。手机用结晶吊坠，电脑用石质吊坠。
2. 各自打开 `steam_settings\custom_broadcasts.txt`，里面应写对方的地址。换网时按[地址变更](SETUP.md#add-phone)更新。两人端口都为 `47584`，身份不同，密码一致。
3. 异地联机时，在电脑运行一次 `tailscale ping <手机地址>`，用手机 Tailscale IPv4 替换尖括号部分。首包可能经过中继。切网后一直超时就固定网络重连，并允许手机 Tailscale 在后台联网。[连接方式](https://tailscale.com/docs/reference/connection-types) · [安卓切网记录](https://github.com/tailscale/tailscale/issues/19783)

### 画面卡住或中途断开

游戏进程退出时先核对崩溃时间。若房间还在而画面停止，查手机 `DS3Diag` 中是否有 `VK_ERROR_DEVICE_LOST`。若两端游戏仍在运行，再核对上述网络步骤。单凭断开提示无法定位原因。另有 VPN 或代理时，确认手机地址走 Tailscale。[多 VPN 说明](https://tailscale.com/docs/reference/faq/other-vpns)

### 看不到原来的角色

先别重新配对。找回上次的游戏目录、盖世容器和 `LANProfile`。检查电脑 `.u25`、手机 `.m58` 各自的存档备份。最初的 `Phone.zip` 不包含后续游戏进度。

<a id="english"></a>
# Troubleshooting

[Installation guide](SETUP.en.md)

## Pair creation failed

| Message | What to try |
| --- | --- |
| Missing or mismatched Seamless files | Select the complete Dark Souls III Seamless Co-op **0.1.1** ZIP. A launcher alone is insufficient. |
| Loader, Bridge or Goldberg download failed | Follow [offline setup](SETUP.en.md#offline) for the named component. Remove corrupt archives from `parts` before retrying. |
| Address error | Enter two different private IPv4 addresses without ports. Check the detected PC network. |
| Copy failed | Quit the game. Select the original executable and use an NTFS or exFAT drive with enough space. Leave the game field blank if you already have a separate copy. |

## Show Phone.zip is disabled

Select the original `Pair-…` folder. Restore the exact archive you shared with your friend. If it still differs, restore `Phone\Game` from the same backup. For a changed file, restore the path shown in the app. The PC and Android launchers have the same filename and different contents.

For a DLC mismatch, check that both players use the base game or both expansions. Restore `DLC.txt` and `depots.txt` together. For a network warning, use either two LAN addresses or two Tailscale addresses.

Click **Check files** again. If both devices still work, keep using the original launchers. Creating a new pair changes both identities.

## Black screen or vanilla title

If the original game also fails to launch, restore the original GameHub entry first. See [OPPO settings](SETUP.en.md#android). If you see the regular server login prompt, cancel it and look for `Seamless Co-op v0.1.1`. If the mod version is missing, check in order.

1. Look for `SeamlessInit.asi` beside `DarkSoulsIII.exe`. Check for an extra directory level or a PC launcher on the phone.
2. Set the GameHub entry to the phone's `ds3sc_launcher.exe`. Run it once with `--check`. Read `GameHub-check.txt` in the same directory. `Missing files: 0` confirms file presence. **Clear the launch arguments** before playing.
3. Prefer Native for `dinput` and `dinput8`, then relaunch. In the latest session in `SeamlessInit.log`, look for `modengine_ext_init returned 1` followed by `extension present 1`. No new log usually means the adapter never loaded.

## Can't find the host

Check both title screens. Use `Phone.zip` from the PC's current pair. Host with the Crystalline Pendant and join with the Stone Pendant. Each `steam_settings\custom_broadcasts.txt` should contain the other player's address. Both players use port `47584`, separate identities and the same password.

For remote sessions, run `tailscale ping <phone-ip>` once on Windows, replacing the placeholder with the phone's Tailscale IPv4. A relay on the first packet is normal. Reconnect after changing networks and allow Tailscale to run in the background. [Connection types](https://tailscale.com/docs/reference/connection-types) · [Android network changes](https://github.com/tailscale/tailscale/issues/19783)

## Freeze or disconnect

If a process exited, check the crash time. If the picture froze while the lobby stayed up, check `DS3Diag` for `VK_ERROR_DEVICE_LOST`. If both processes are running, check connectivity and confirm the phone route uses Tailscale. [Other VPNs](https://tailscale.com/docs/reference/faq/other-vpns)

## Missing characters

Reuse the previous game folder, GameHub container and `LANProfile`. Check your `.u25` PC or `.m58` phone backup before creating a new pair. The original `Phone.zip` contains the initial setup only.
