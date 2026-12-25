# Third-party components / 第三方组件

The app embeds our launcher, ASI adapter, templates and manifest. Supply the game and Seamless Co-op. With downloads enabled, the app fetches the loader and LAN components from their upstream projects. Their original terms apply. The pinned file list is in [parts.csv](parts.csv).

桌面工具内含自编译的启动器、适配器、配置模板和清单。玩家自备游戏和无缝 Mod。勾选下载后工具从上游获取加载器和局域网组件。项目与以下作者及发行商没有隶属关系。

| Project | Role |
| --- | --- |
| [Dark Souls III](https://store.steampowered.com/app/374320/) | Game by FromSoftware. Each player supplies their own licensed installation. |
| [Seamless Co-op by LukeYui](https://www.nexusmods.com/darksouls3/mods/1895) | Upstream mod, PC launcher and locales. The Android path is an independent experiment. |
| [Ultimate ASI Loader](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/tag/v10.1.4) | Loads the ASI inside the phone container. |
| [DS3 Seamless Co-op split-screen](https://github.com/DaughterOfMars/ds3-seamless-splitscreen/tree/b24e372922edc747074d087a8b555425104060bc) | LAN bridge and its [MIT notice](https://github.com/DaughterOfMars/ds3-seamless-splitscreen/blob/b24e372922edc747074d087a8b555425104060bc/LICENSE). |
| [Goldberg](https://gitlab.com/Mr_Goldberg/goldberg_emulator) | LAN discovery and per-player settings. |
| [me3 discussion](https://github.com/garyttierney/me3/discussions/118) | Reference for the extension initialization contract. |
| [Tailscale](https://tailscale.com/download) | Optional connectivity between private networks. |

The Windows game detection and copy code and the file manifest come from [DS3 LAN](https://github.com/Sanssssssssssssssss/ds3-lan-coop/tree/v0.1.0) under the [MIT license](https://github.com/Sanssssssssssssssss/ds3-lan-coop/blob/v0.1.0/LICENSE). The manifest contains names, sizes and SHA-256 hashes.

The names of the game and of the third-party tools identify compatibility. Setup screenshots show the actual Windows interface with example addresses.
