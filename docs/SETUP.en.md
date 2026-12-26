[Home](../README.en.md) · [简体中文](SETUP.md) · [Troubleshooting](TROUBLESHOOTING.md#english)

# Host on Android and join from Windows

**Already have `Phone.zip`?** Go straight to [GameHub setup](#android). The Windows player prepares both sets of files. If you’ve played together before, use the same two launchers.

[Windows setup](#windows) · [Meet in game](#play) · [Change an address](#address) · [Add a phone](#new-phone) · [Restore the original game](#restore)

<a id="windows"></a>
## Create a pair on Windows

Both players need a licensed copy of Dark Souls III. Start each copy as usual and check for **App Ver. 1.15.2** and **Regulation Ver. 1.35** on the title screen. Quit and back up the game folders and saves. Keep the working GameHub container on the phone.

### Download two files

Use 64-bit Windows with .NET Framework 4.8. Create a writable folder outside the game, such as `D:\DS3Pair`. Put both files there.

| File | What to do |
| --- | --- |
| [DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe) | Run this on Windows. The app is unsigned. Compare `Get-FileHash .\DS3Coop.exe` with [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS) for the same release. |
| [Seamless Co-op 0.1.1 ZIP](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | Use the manual download for Dark Souls III on Nexus Mods. Keep the ZIP intact. |

Open the app. It selects the ZIP if exactly one filename contains `Seamless`. If the field is empty or shows the wrong file, drag the correct ZIP into the window.

<a id="existing"></a>
### Choose where to run the PC game

**First installation** — Set aside 28 GB on the NTFS or exFAT drive containing the app. Click **Use detected game** to select the original Steam installation. Hover over the button to see the full path. If the game is missing, right-click it in Steam, choose **Manage → Browse local files** and drop `DarkSoulsIII.exe` from the `Game` folder into the app.

The app copies and checks game files against the [1.15.2 manifest](../templates/game-1.15.2.csv). Once setup finishes, **Open PC folder** takes you to the playable copy in `PC\Game`.

**Already made a separate copy** — Leave **Copy the PC game** blank. Click **Clear** if a path is selected. After setup, copy the **contents** of `PC\Game` next to `DarkSoulsIII.exe` in your separate copy. Back up before replacing any files. Keep your Steam installation for the original game.

<a id="network"></a>
### Enter the two addresses

| Network | PC IPv4 and Phone IPv4 |
| --- | --- |
| Same LAN | Enter each device’s local IPv4. The example uses `10.0.0.10` for the PC and `10.0.0.11` for the phone. |
| Different networks | Connect both devices to [Tailscale](https://tailscale.com/download). Check that they can see each other, then copy each device’s own Tailscale IPv4. |

Enter four numbers separated by dots. Omit the port. Check the suggested PC address if you have several adapters. If you see a mixed network warning, check that you haven’t entered a Wi-Fi address on one side and a Tailscale address on the other.

![The app found the mod ZIP and a Steam installation. Copying the game is still optional.](assets/setup-en.png)

Enable DLC only if both players own and have installed both expansions. Otherwise leave it unchecked for the base game. Click **Create pair**. The first run downloads about 20 MB of components. Use [offline setup](#offline) if a download fails.

When you see **Pair created**, click **Show Phone.zip**. **Send only `Phone.zip` privately to the Android player.** It contains the room password, phone identity and PC address. Each player supplies their own game and saves.

```text
DS3Coop.exe
Pair-YYYYMMDD-HHMMSS/
  PC/Game/       Windows files
  Phone.zip      Send to the Android player
  Phone/Game/    Same contents as Phone.zip, ready for USB transfer
```

<a id="android"></a>
## Install Phone.zip in GameHub

1. **Check the original game.** Use your usual GameHub entry and check the title screen for 1.15.2 / 1.35. Note the startup program and DLL settings. Quit and back up the game directory and saves.
2. **Extract the archive.** Find the existing `DarkSoulsIII.exe` and extract everything in `Phone.zip` beside it. If your file manager adds a `Phone` folder, move its contents up one level. Check your backup before replacing files.
3. **Check that both EXEs are side by side.** The layout below shows the key files. Both launchers are named `ds3sc_launcher.exe`. Use the one from `Phone.zip` on Android.

```text
DARK SOULS III/
  DarkSoulsIII.exe
  ds3sc_launcher.exe
  dinput8.dll
  SeamlessInit.asi
  SeamlessCoop/
    ds3sc.dll
    ds3sc_settings.ini
  LANProfile/settings/
  steam_settings/custom_broadcasts.txt
```

4. **Edit your existing GameHub entry.** Set the startup program to `ds3sc_launcher.exe`. Use the folder containing both EXEs as the working directory. Leave launch arguments empty. Keep your working container, driver and translation settings.
5. **Set the DLL overrides.** Set both `dinput` and `dinput8` to prefer **Native**. Launch and look for **Seamless Co-op v0.1.1** on the title screen. If you only see the usual login option, [check the Android launcher logs](TROUBLESHOOTING.md#title-en).

<a id="oppo"></a>
<details>
<summary>OPPO Find N2 settings used during testing</summary>

| GameHub 6.3.2 | Setting |
| --- | --- |
| Compatibility | Proton 11.0 ARM64X, FEX 20260103 game preset, ESync on |
| Graphics | Turnip 24.3.0 R12, DXVK 1.10.3, VKD3D 2.12 |
| Display | 1280 × 720, low in-game graphics |
| Environment variable | `TU_DEBUG=noconform` |

The OPPO encountered a Vulkan device loss. On other phones, start with settings that already run the original game. [Test results](VERIFICATION.md#english)

</details>

<a id="play"></a>
## Meet in game

On Windows, sign in to Steam and run `ds3sc_launcher.exe` from the **separate game copy**. Both title screens should show **Seamless Co-op v0.1.1**. The room password is already set. Load your own characters. For a new character, rest at the first bonfire in the Cemetery of Ash.

| Action | Player | Item |
| --- | --- | --- |
| Open the world | Android | Purple **Crystalline Pendant** |
| Join the host | Windows | Grey **Stone Pendant** |
| Disconnect | At the end of the session | **Rusted Pendant** |

Meet at the same bonfire. Take turns moving and check that you can see each other move. If the host doesn’t appear, [check both addresses](TROUBLESHOOTING.md#room-en). Guest progress sync is on and invasions are off by default. After disconnecting, save and quit from each game menu.

<a id="add-phone"></a>
## Keep your characters

Use the same launchers and GameHub container next time. Keep both `LANProfile` folders. Back up `.u25` saves on Windows and `.m58` saves on Android separately. `Phone.zip` only contains the initial setup files.

To update, place the new `DS3Coop.exe` **beside** the `Pair-…` folders. The app opens the newest pair first. Select the folder you played with if several are listed. **Check files** checks the pair stored on the PC. [Restore the matching archive](TROUBLESHOOTING.md#archive-en) if **Show Phone.zip** is disabled. **New pair** opens the form. **Create pair** assigns new player IDs and a new password. The old pair stays in the list.

<img src="assets/ready-en.png" width="580" alt="Reopening a pair lists the phone archive and the PC folder.">

<a id="address"></a>
### Change an address

Quit both games and back up `steam_settings\custom_broadcasts.txt` in the **game folder you actually launch**. Use one peer address per line. Keep other entries, player IDs and the password.

| What changed | Which file to edit |
| --- | --- |
| Phone address | In the PC game copy, replace the old phone address. |
| PC address | In the game folder on Android, enter the new PC address. |
| Both addresses | Make both edits and restart both games. |

Keep `Phone\Game` on the PC identical to `Phone.zip`. If you reinstall the original archive later, update the PC address on the phone again.

<a id="new-phone"></a>
### Add a second phone

Use this for a new player. The phone gets its own identity. The PC keeps its identity, room password and previous phone addresses.

1. Extract the [full toolkit](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3-GameHub-Coop-win-x64.zip). Download the [components](#offline). Extract the three ZIPs to separate folders under `parts` and put both DLLs in `parts\Bridge`. Only the desktop app reads ZIPs directly.
2. Open PowerShell in the toolkit folder. Substitute the **PC game folder you launch**, the PC address and the new phone address. If the existing pair uses both expansions, append `-BothDlc` to the `Prepare.ps1` command. Choose an unused output path.

```powershell
$pc = 'D:\DS3Pair\Pair-home\PC\Game'
.\Prepare.ps1 -ExistingPC $pc -PCAddress 10.0.0.10 -PhoneAddress 10.0.0.12 -OutputDirectory .\Pair-next
.\Test-Pair.ps1 -Pair .\Pair-next -ExistingPC $pc
```

3. **Check before replacing files.** This script produces folders, so expect `Folder check only. No Phone.zip present.` Once you see `Offline folder checks passed.`, transfer the **contents** of `Pair-next\Phone\Game` to the new phone and follow [GameHub setup](#android).
4. Back up the PC address list, then copy `Pair-next\PC-network-only\Game\steam_settings\custom_broadcasts.txt` into `steam_settings` in the PC game copy. Three-player sessions remain untested.

<a id="offline"></a>
## Offline setup

Click **Open parts**. Add the component named in the error and leave downloads enabled for the rest. To prepare the pair offline, supply all four groups and uncheck downloads.

| Component | Download | Placement under `parts` |
| --- | --- | --- |
| Seamless | [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | Keep the original ZIP or select it in the app. |
| Loader | [Ultimate ASI Loader 10.1.4 x64](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/download/v10.1.4/Ultimate-ASI-Loader-NoPDB_x64.zip) | Keep the original ZIP. |
| Bridge | [steam_api64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steam_api64.dll) and [steamclient64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steamclient64.dll) | Put both files in `parts\Bridge`. |
| Goldberg | [Build 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) | Keep the entire ZIP. The app selects the regular x64 build. |

The app checks a selected Seamless ZIP first. To load everything from `parts`, move the correct ZIP there, move any incorrect ZIP out of the app folder, reopen the app and check that the ZIP field is blank.

If extracting by hand, keep Bridge and Goldberg in different subfolders. Both include `steam_api64.dll`. The app checks the [SHA-256 manifest](../parts.csv). Missing Simplified Chinese text falls back to English.

<a id="restore"></a>
## Restore the original game

Quit and back up the co-op saves separately. Launch the original PC installation through Steam. On Android, restore the backed-up game folder, set GameHub’s startup program back to `DarkSoulsIII.exe` and restore your original DLL settings. Keep co-op saves for future use. Never rename them to `.sl2` for official multiplayer.
