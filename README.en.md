# DS3 GameHub&nbsp;Co-op

[简体中文](README.md) · [Manual](docs/SETUP.en.md) · [Illustrated guide](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?lang=en) · [Troubleshooting](docs/TROUBLESHOOTING.md#english) · [Two Windows PCs](https://github.com/Sanssssssssssssssss/ds3-lan-coop/blob/main/README.en.md)

Host Dark Souls III in GameHub on Android and join from Windows. The PC player sets up both profiles. On Android, send your IPv4 address to the PC player, then follow the [phone instructions](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?lang=en&role=phone#play) when you receive `Phone.zip`.

**[Download DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe)** · [Get Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) · [Checksums](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS)

<img src="docs/assets/transfer.svg" width="100%" alt="Android sends its IPv4 address to the PC player, who sends Phone.zip back privately.">

**Played together before?** Use the same launchers and GameHub container. Creating another pair changes both player IDs and the password. [Change an address](docs/SETUP.en.md#address) · [Find a character](docs/TROUBLESHOOTING.md#saves-en)

## Prepare both profiles on Windows

Start each licensed copy once. Look for **App Ver. 1.15.2** and **Regulation Ver. 1.35** on both title screens. Quit, then back up both saves and the Android game folder.

1. Place both downloads in a new folder outside the game. Open `DS3Coop.exe`. If the original mod ZIP did not appear, drop it into the window.
2. Click **Use detected game** for a separate copy. If the button is missing, use **Select game…** to pick the original Steam `DarkSoulsIII.exe`. Set aside **28 GB**. If you already have a separate copy, [leave the field blank](docs/SETUP.en.md#existing).
3. Use two LAN addresses on the same network or [two Tailscale addresses](docs/SETUP.en.md#network) across networks. Check the suggested PC address. Select DLC only if both players own and installed both expansions.
4. Click **Create pair**, then **Show Phone.zip**. Send only `Phone.zip` privately to the Android player. It contains the room password and a private address.

<details>
<summary>See the Windows app and download requirements</summary>

<img src="docs/assets/setup-en.png" width="580" alt="Steam game detected but copying is optional. Replace the sample addresses with yours.">

Windows x64 and .NET Framework 4.8. The app is unsigned. The first run downloads about 20 MB of components. [Offline setup](docs/SETUP.en.md#offline)

</details>

## Start the game

**Android**　Extract the contents of `Phone.zip` beside `DarkSoulsIII.exe`. Edit the existing GameHub entry. Select `ds3sc_launcher.exe` and set both `dinput` and `dinput8` to prefer Native. [Check the folder layout](docs/SETUP.en.md#android)

**Windows**　Sign in to Steam, then click **Open PC folder**. If you left **Copy the PC game** blank, copy everything in this folder next to `DarkSoulsIII.exe` in your separate copy. Run `ds3sc_launcher.exe` from the separate game copy. The Android launcher has the same name but different contents. Keep each launcher on its own device.

## Meet at a bonfire

Look for **Seamless Co-op v0.1.1** on both title screens. With a new character, rest at the first bonfire in the Cemetery of Ash.

| Order | Device | Use this item |
| --- | --- | --- |
| Host first | Android | Purple **Crystalline Pendant** |
| Then join | Windows | Grey **Stone Pendant** |

[Vanilla title](docs/TROUBLESHOOTING.md#title-en) · [Missing room](docs/TROUBLESHOOTING.md#room-en) · [Backups and removal](docs/SETUP.en.md#restore)

Players confirmed movement on an OPPO Find N2 and two lobby members on a Xiaomi 17 Pro Max with the original adapter. The current tool has passed file and configuration checks. A fresh phone session is pending. [Test results](docs/VERIFICATION.md#english)

[Adapter source](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/mod/gamehub/src) · [Build](CONTRIBUTING.md) · [Dependencies](THIRD_PARTY.md) · [Changelog](CHANGELOG.md) · [MIT](LICENSE)
