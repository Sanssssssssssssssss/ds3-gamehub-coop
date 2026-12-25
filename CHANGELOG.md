# Changelog

## [0.2.2](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/tag/v0.2.2)

工具会查找 Steam 库和旁边的无缝 ZIP。需要复制游戏时，点「使用检测到的游戏」。复制时按 1.15.2 的文件清单校验，发现损坏会提示具体文件。已有配对可以继续使用。

The app finds Steam libraries and a single Seamless ZIP beside the executable. Click **Use detected game** to make a separate copy. The app checks each file against the 1.15.2 manifest while copying and names any mismatched file. Existing pairs still work.

## [0.2.1](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/tag/v0.2.1)

升级时把新版 `DS3Coop.exe` 放到原来的配对目录旁即可。两端正在使用的启动器可继续用。

1. 打开工具先显示已有配对。生成新身份和密码前会提示确认。
2. 选错无缝 ZIP 时提示重选。混填局域网与 Tailscale 地址时提醒核对。
3. 发送前核对 `Phone.zip`、两端组件和 DLC 配置。完整工具包的 `Test-Pair.ps1` 支持 `-RequireArchive`。

Place the updated utility beside the existing pair folders. Keep your installed launchers.

1. The app opens an existing pair first and asks before assigning new identities.
2. A wrong mod ZIP stops setup even when an older copy is present. Mixing LAN and Tailscale addresses triggers a warning.
3. Check `Phone.zip`, components and DLC settings before sharing. Use `Test-Pair.ps1 -RequireArchive` when checking a desktop pair from PowerShell.

## [0.2.0](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/tag/v0.2.0)

[下载 DS3Coop.exe / Download for Windows](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/download/v0.2.0/DS3Coop.exe)

在 Windows 上选取无缝 ZIP，核对两端地址即可生成手机包。支持联网获取组件、离线导入、可选电脑副本和打开上次配对。已有 0.1.0 配对可以继续用，保留原入口和原身份。

Drop the original Seamless ZIP into the Windows app and check both addresses to create Phone.zip. Fetch components or use local files. The app can copy the PC game to a new folder and open a previous pair. Existing 0.1.0 players can keep their launchers and profiles.

## [0.1.0](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/tag/v0.1.0)

### 首次发布

- 在手机启动器中添加 `--check`，缺文件时列出具体文件名。
- 生成电脑和手机各自的配置，支持追加队友和离线校验。
- 简体中文文件缺失时回退到英文。默认配置按基础版生成。

### Initial release

- Check the phone installation with `--check` and get a list of missing files.
- Generate separate profiles, add a phone without replacing previous peers and verify the pair offline.
- Fall back to English when the optional Chinese locale is absent. Use a base-game profile by default.

[Changes since the original adapter](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/compare/gamehub-baseline...mod/gamehub) · [Test scope](docs/VERIFICATION.md)
