[Home](../README.en.md) · [简体中文](SETUP.md) · [Troubleshooting](TROUBLESHOOTING.md#english)

# Host on Android and join from Windows

One person prepares both players' files on Windows. If your friend already sent you `Phone.zip`, skip to [GameHub setup](#android).

## Before you start

Check that both licensed copies reach the original title screen with App Ver. **1.15.2** and Regulation Ver. **1.35**. Quit both games and back up the game directories and saves. Keep the GameHub container that already works on the phone.

Use the LAN IPv4 of each device at home. For remote play, make sure both devices can see each other in [Tailscale](https://tailscale.com/download) and use their Tailscale addresses. Enter four numbers separated by dots, without the port. Check the suggested PC address if you have more than one network. If the app detects a mix of LAN and Tailscale addresses, check that you picked the right network on both devices.

## Create a pair

1. On 64-bit Windows with .NET Framework 4.8, put [DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe) in an empty folder, for example `D:\DS3Pair`. The executable is unsigned. Check it against [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS).
2. Download **Seamless Co-op 0.1.1 for Dark Souls III** manually from [Nexus Mods](https://www.nexusmods.com/darksouls3/mods/1895?tab=files). Keep the ZIP next to the app. The app selects it at startup if exactly one ZIP has `Seamless` in its name. If several match, drop the one you want into the window.
3. To make a new copy, click **Use detected game**. Hover over the button for the full path. If the game was not found, right-click it in Steam, choose **Manage → Browse local files** and drag `DarkSoulsIII.exe` from `Game` into the window. Leave this blank if you have a separate copy.
4. Check both addresses. Enable DLC only if both players own and have installed both expansions. Click **Create pair**. The app downloads missing components and verifies the files.

<a id="existing"></a>
| PC game | Next step |
| --- | --- |
| Selected `DarkSoulsIII.exe` | Allow 28 GB on the NTFS or exFAT drive containing the tool. The app checks each copy against the [1.15.2 manifest](../templates/game-1.15.2.csv). If a file differs, check the version, the DLC selection and the original installation. Click **Open PC folder** to find the launcher. |
| Left blank | Back up your separate game copy. Copy the **contents** of `PC\Game` next to its `DarkSoulsIII.exe`. Keep this copy separate from Steam. |

![Windows setup with example LAN addresses and no game copy selected](assets/setup-en.png)

The app checks every file in `Phone.zip` against `Phone\Game`. Click **Show Phone.zip**. Send that archive privately to the phone player. It contains the room password, phone identity and PC address. Keep it out of public uploads and bug reports.

```text
Pair-…/
  PC/Game/        Windows files
  Phone.zip       Send this archive to the Android player
  Phone/Game/     Same files as Phone.zip, ready for USB transfer
```

<a id="android"></a>
## GameHub setup

1. Quit the game. Back up the phone game folder and saves. Extract `Phone.zip` next to `DarkSoulsIII.exe`. Confirm you have a backup before replacing files.
2. Check the layout below. If the archive tool created an extra `Phone` folder, move its contents up one level.
3. Edit the entry that already launches the game in GameHub. Set the startup program to **`ds3sc_launcher.exe`** in that folder. Use the game folder as the working directory. Leave arguments blank.
4. Set `dinput` and `dinput8` to prefer **Native** in the container's DLL settings. Keep the graphics and translation settings that worked with the original game.
5. Look for **Seamless Co-op v0.1.1** on the title screen. If you only see the usual login option, check [Troubleshooting](TROUBLESHOOTING.md#english).

```text
DARK SOULS III/
  DarkSoulsIII.exe
  ds3sc_launcher.exe
  dinput8.dll
  SeamlessInit.asi
  SeamlessCoop/ds3sc.dll
  LANProfile/settings/
  steam_settings/
```

<details>
<summary>OPPO Find N2 settings used during testing</summary>

| GameHub 6.3.2 | Setting |
| --- | --- |
| Compatibility | Proton 11.0 ARM64X, FEX 20260103 game preset, ESync on |
| Graphics | Turnip 24.3.0 R12, DXVK 1.10.3, VKD3D 2.12 |
| Display | 1280 × 720, low in-game graphics |
| Device-specific environment | `TU_DEBUG=noconform` |

Use settings that work with your GPU. We encountered a Vulkan device loss on the OPPO.
</details>

## Join the host

Sign in to Steam and run `ds3sc_launcher.exe` in the PC copy. The PC uses the upstream launcher. The phone uses the GameHub adapter. Keep each launcher on its own device.

Rest at the first bonfire in the Cemetery of Ash with a new character. On Android, use the purple **Crystalline Pendant**. On Windows, use the grey **Stone Pendant**. Meet at the same bonfire and take turns moving. Check that each player can see the other move.

Guest progress sync is on. Invasions are off. Use the **Rusted Pendant** to disconnect, then save and quit from the menu. Keep the original launchers, GameHub container and `LANProfile`. Back up saves separately. They use `.u25` on Windows and `.m58` on Android.

<a id="offline"></a>
## Offline setup

If you selected a ZIP, the app checks it first. Select the correct archive or reopen the app with the ZIP field empty to use only the files in `parts`.

Click **Open parts** and supply the component named in the error. Leave downloads on for the rest. For a fully offline run, supply all four groups and uncheck downloads.

| Name | Get | Put under `parts` |
| --- | --- | --- |
| Seamless | [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | Use the original ZIP or select it in the app. |
| Loader | [Ultimate ASI Loader 10.1.4 x64](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/download/v10.1.4/Ultimate-ASI-Loader-NoPDB_x64.zip) | `Ultimate-ASI-Loader-NoPDB_x64.zip` |
| Bridge | [steam_api64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steam_api64.dll) and [steamclient64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steamclient64.dll) | Place both in `parts\Bridge`. |
| Goldberg | [Build 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) | Keep the ZIP intact. The app selects the regular x64 build. |

You can extract each project to a separate folder. Bridge and Goldberg both include `steam_api64.dll`. Keep them apart. The app checks each component against [parts.csv](../parts.csv). The optional Chinese translation falls back to English when missing.

<a id="add-phone"></a>
## Existing pairs

**Continue playing.** Keep using the original launchers. Put the updated `DS3Coop.exe` next to your `Pair-…` folders. The app opens the newest pair. If you have several, select the folder you played with. Click **New pair** only if you want new player IDs and a new password.

**Check files.** The app reads the files in the selected pair on your PC. You still need to check the extraction path on Android and join a session in game. If **Show Phone.zip** is disabled, [check the error](TROUBLESHOOTING.md#english), restore the original files and click **Check files** again.

**Change an address.** Quit the game. Back up `steam_settings\custom_broadcasts.txt`. If the phone address changed, update the PC file. If the PC address changed, update the phone file. Keep one peer per line and leave both identities and the password alone.

**Add another phone.** Extract the [full toolkit](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3-GameHub-Coop-win-x64.zip). Extract the four dependencies into separate folders under `parts`. In the toolkit folder, run the commands below with your own path and addresses. Add `-BothDlc` to the first script if the original pair uses both expansions.

```powershell
$pc = 'D:\DS3-Coop\Game'
.\Prepare.ps1 -ExistingPC $pc -PCAddress 10.0.0.10 -PhoneAddress 10.0.0.12 -OutputDirectory .\Pair-next
.\Test-Pair.ps1 -Pair .\Pair-next -ExistingPC $pc
```

Copy the contents of `Pair-next\Phone\Game` to the new phone. Back up the PC address file, then install the replacement under `Pair-next\PC-network-only\Game`. This preserves the previous peer list. Three-player sessions remain untested.

<a id="restore"></a>
## Restore the original game

Quit the game. Launch the original PC installation through Steam. On the phone, restore the backed-up game folder and previous DLL settings. Point GameHub back to `DarkSoulsIII.exe`. Retain co-op saves for future play. Never rename them to `.sl2` for official multiplayer.
