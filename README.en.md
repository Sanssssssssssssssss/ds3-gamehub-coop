[简体中文](README.md) · **English**

<img src="./docs/assets/bridge.webp" width="100%" alt="Two travelers meet at a campfire on a bridge between a desktop monitor and a phone">

# DS3 GameHub Co-op

Play Dark Souls III on an Android phone running GameHub and join the same Seamless Co-op world from a Windows PC. The phone runs the game locally. Connect over a LAN or use Tailscale across networks.

[Download for Windows](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3-GameHub-Coop-win-x64.zip) · [Setup](docs/SETUP.en.md) · [Two-player guide](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?lang=en) · [Troubleshooting](docs/TROUBLESHOOTING.md#english)

[![Windows CI](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/actions/workflows/ci.yml)
[![GitHub Release](https://img.shields.io/github/v/release/Sanssssssssssssssss/ds3-gamehub-coop)](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest)
[![License](https://img.shields.io/badge/license-MIT-356555)](LICENSE)

## 🧭 Prerequisites

**Reach the unmodified title screen on both devices first.** If the phone still shows a black screen, check the container and graphics driver before adding mods.

- Use a licensed copy on each device. We tested game **1.15.2**, regulation **1.35** and Seamless Co-op **0.1.1**, with Steam online on the PC.
- Work in separate game directories and back up your saves. The ZIP includes the phone launcher, ASI adapter and configuration tools. Supply the game and [third-party components](docs/SETUP.en.md) separately.
- Extract the release ZIP on Windows. Open PowerShell 5.1 or 7 in the extracted folder. If you downloaded a GitHub source archive, [build the tools](CONTRIBUTING.md) first.

## ⚡ Start a session

**1. Check your files.** Extract the [four dependencies](docs/SETUP.en.md) into separate folders under `parts`. The script checks each file by SHA-256, so you can keep the upstream directory structure.

```powershell
.\Prepare.ps1 -CheckOnly
```

**2. Create a pair.** Enter the PC's private IPv4 address first, then the phone's. Add `-BothDlc` only if both players own and have installed both expansions.

```powershell
.\Prepare.ps1
```

**3. Copy the files.** Open the new `Pair-…` directory. Copy the contents of each folder below next to `DarkSoulsIII.exe` on the corresponding device. The two launchers share a filename but perform different jobs.

| Device | Copy from | In game | Save |
| --- | --- | --- | --- |
| Phone | `Phone/Game/` | Host with the purple crystal pendant | `.m58` |
| PC | `PC/Game/` | Join with the grey stone pendant | `.u25` |

Start `ds3sc_launcher.exe` on each device. Look for **Seamless Co-op v0.1.1** on both title screens. With a new character, rest at the first bonfire in the Cemetery of Ash to receive the items. Meet in the same area and check that each player can see the other move.

> [!IMPORTANT]
> Reuse these profiles for your next session. Generating a new pair changes both identities and the password. Keep the pair private and share only the folder for your teammate's device. [Add a phone to an existing PC](docs/SETUP.en.md#add-phone)

## 📱 Device reports

| Phone | Observed result |
| --- | --- |
| OPPO Find N2 | The phone hosted. Both players met in the same area and confirmed synchronized movement. |
| Xiaomi 17 Pro Max | The mod title appeared. The lobby reported two members after the PC joined. |

These sessions used the original adapter. The new preflight build passed offline checks and still needs a sustained two-device test. We saw a Vulkan device loss on the OPPO and a disconnect during a remote session. [Test scope and limitations](docs/VERIFICATION.md#english)

## 🧰 Development

[GameHub branch](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/mod/gamehub) · [Original source](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/gamehub-baseline) · [Build and test](CONTRIBUTING.md) · [Changelog](CHANGELOG.md)

This is an independent community project. `SeamlessInit.asi` loads the existing mod through its extension entry point. `Prepare.ps1` creates matching profiles. LukeYui maintains the original Seamless Co-op mod. The [MIT license](LICENSE) covers our code. [Third-party components](THIRD_PARTY.md) retain their own licenses.
