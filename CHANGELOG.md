# Changelog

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
