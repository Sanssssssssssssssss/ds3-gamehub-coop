[首页](../README.md) · [English](#english)

# 故障排查

先看最后一个成功的步骤。电脑能连到手机，只能说明网络有响应。确认角色同步需要两人到同一区域各自移动。

| 现象 | 下一步 |
| --- | --- |
| 缺少或不匹配的文件 | 将解压的依赖按项目分开，重新运行 `.\Prepare.ps1 -CheckOnly`。用 `Get-FileHash` 对照 [parts.csv](../parts.csv)。两份同名 DLL 都要保留。 |
| 原版也黑屏 | 从未改动的副本确认原版能进标题。优先检查 GPU 驱动、转译器和容器。 |
| 只出现普通标题 | 确认手机复制了 `Phone/Game`，检查 Native DLL 设置。查看 `SeamlessInit.log` 最后一次启动的记录。应先后出现 `modengine_ext_init returned 1` 和 `extension present 1`。 |
| 手机提示缺文件 | 在手机启动器参数中临时填 `--check`，启动一次后读同目录 `GameHub-check.txt`。此模式只检查文件是否存在。清空参数再正常启动。 |
| 角色消失 | 确认入口、容器、身份和存档后缀。优先恢复原来的配置与存档备份。不要反复生成身份。 |
| 能开房但搜不到 | 核对两端版本和房间密码。确认 `custom_broadcasts.txt` 指向对方，同一端口为 47584。两人各用自己的身份。 |
| 画面停止，队友仍在房间 | 在 `DS3Diag` 中找 `VK_ERROR_DEVICE_LOST`。曾在 OPPO 上遇到。保留存档后用已验证的图形设置重试。 |

### Tailscale 与代理

在电脑端运行一次 `tailscale ping <手机的 Tailscale IPv4>`，将尖括号及其内容替换为手机地址。首包经中继可能是正常的。若切网后显示在线却收不到回应，固定一条网络后重新连接。允许 Tailscale 在后台联网。[连接说明](https://tailscale.com/docs/reference/connection-types) · [安卓切网记录](https://github.com/tailscale/tailscale/issues/19783)

电脑同时用 v2rayN TUN 时，先确认手机地址走 Tailscale。我们的电脑在规则模式下把 `tailscaled.exe` 的 UDP 设为直连，并对本机源端口 41641 设置了 CS4 标记。标记会覆盖同端口其他隧道流量，效果取决于网络设备。此工具不修改系统网络、代理或防火墙。没有证据表明这些设置能解决游戏崩溃。[多 VPN 说明](https://tailscale.com/docs/reference/faq/other-vpns) · [Tailscale 端口](https://tailscale.com/docs/reference/faq/firewall-ports)

<a id="english"></a>
# Troubleshooting

[English README](../README.en.md)

Start with the last step that worked. Network reachability, lobby membership and synchronized movement are three separate checks.

| Symptom | Try this |
| --- | --- |
| Missing or mismatched files | Extract dependencies separately. Run `.\Prepare.ps1 -CheckOnly` and compare `Get-FileHash` output to [parts.csv](../parts.csv). Keep both same-name DLLs. |
| Black screen without mods | Verify the untouched installation first. Check the graphics driver, translator and container. |
| Vanilla title | Check the phone overlay and Native DLL settings. In the latest session of `SeamlessInit.log`, look for `modengine_ext_init returned 1` followed by `extension present 1`. |
| Missing phone files | Launch the phone starter once with `--check`. Read `GameHub-check.txt` in the game directory. It checks file presence only. Clear the launch arguments before playing. |
| Missing characters | Restore the original container, profile and matching save extension. Avoid creating more identities. |
| No lobby | Match versions, password and port 47584. Use different local IDs. Check the other device's address in `custom_broadcasts.txt`. |
| Frozen picture, lobby still visible | Check `DS3Diag` for `VK_ERROR_DEVICE_LOST`. We saw this on the OPPO. Back up saves and retry with known working graphics settings. |

### Tailscale and other VPNs

Run `tailscale ping <phone-ip>` once from Windows, replacing the placeholder with the phone's Tailscale IPv4. The first packet can use a relay. If a network change leaves the device online but unreachable, reconnect on a single network. Allow Tailscale to run in the background. [Connection types](https://tailscale.com/docs/reference/connection-types) · [Android report](https://github.com/tailscale/tailscale/issues/19783)

When using v2rayN TUN, check the route to the phone first. Our PC used a direct UDP rule for `tailscaled.exe` in rule mode and a CS4 mark on source port 41641. This also marks unrelated tunnels using the same port. Network equipment can ignore it. The kit leaves host networking, proxies and firewall rules alone. We have no evidence that either setting prevents game crashes. [VPN coexistence](https://tailscale.com/docs/reference/faq/other-vpns) · [Tailscale ports](https://tailscale.com/docs/reference/faq/firewall-ports)
