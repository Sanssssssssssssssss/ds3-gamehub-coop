# DS3 GameHub Co-op

[简体中文](README.md) · [Setup guide](docs/SETUP.en.md) · [Troubleshooting](docs/TROUBLESHOOTING.md#english) · [Changelog](CHANGELOG.md) · [Two Windows PCs](https://github.com/Sanssssssssssssssss/ds3-lan-coop/blob/main/README.en.md)

Host Dark Souls III in GameHub on Android and join from Windows with Seamless Co-op. Play on the same LAN or connect over Tailscale.

**[Download DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe)** · [Get Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) · [Send the Android instructions to your friend](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?lang=en&role=phone#play)

Already played together? Keep using your original `ds3sc_launcher.exe` files. To update the utility, put it next to your existing `Pair-…` folder. **Creating another pair assigns new player IDs and a new password.**

## Prepare both profiles on Windows

Each player needs a licensed copy that reaches the title screen. Check for **App Ver. 1.15.2 / Regulation Ver. 1.35** on both devices. Quit, then back up your saves and the game folder on Android.

1. Put `DS3Coop.exe` and the Seamless ZIP in a new folder outside the game. Open the app. If the ZIP is missing from the window, drop it in.
2. Click **Use detected game** or drop in the Steam copy of `DarkSoulsIII.exe`. Set aside 28 GB. [Skip this if you already have a copy](docs/SETUP.en.md#existing).
3. Enter both LAN IPv4 addresses. For remote play use both Tailscale addresses. Check the DLC option and click **Create pair**.
4. Click **Show Phone.zip**. Send only that file to the Android player in private. It contains the room password and the PC address.

<details>
<summary>Windows screenshot and requirements</summary>

<img src="docs/assets/setup-en.png" width="600" alt="Example LAN addresses with the optional game copy left blank.">

Requires Windows x64 and .NET Framework 4.8. The executable is unsigned. Check [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS). The first run fetches about 20 MB from GitHub and GitLab. [Offline setup](docs/SETUP.en.md#offline)

</details>

## Host on Android and join from Windows

**Android** — Extract `Phone.zip` beside `DarkSoulsIII.exe`. In your existing GameHub container, select `ds3sc_launcher.exe` and set `dinput` and `dinput8` to prefer Native. [Check the folder layout](docs/SETUP.en.md#android)

**Windows** — Sign in to Steam. Run `ds3sc_launcher.exe` from the separate PC copy. The two launchers share a name but have different contents.

Look for **Seamless Co-op v0.1.1** on both title screens. Rest at the first bonfire in the Cemetery of Ash with a new character. Use the purple **Crystalline Pendant** on Android, then the grey **Stone Pendant** on Windows.

## Troubleshooting

[Vanilla title or missing host](docs/TROUBLESHOOTING.md#english) · [Reuse characters or change an address](docs/SETUP.en.md#add-phone) · [Restore the original game](docs/SETUP.en.md#restore)

Back up your `.u25` saves on PC and `.m58` saves on Android. Keep your `LANProfile` folders and GameHub container. Keep co-op saves off the official servers.

The original adapter was tested with an OPPO Find N2 host for in-game sync and a Xiaomi 17 Pro Max host for lobby membership. Checks on the new utility cover files and settings only. [Test results](docs/VERIFICATION.md#english)

[GameHub branch](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/mod/gamehub/src) · [Build and test](CONTRIBUTING.md) · [MIT](LICENSE) · [Third-party components](THIRD_PARTY.md)
