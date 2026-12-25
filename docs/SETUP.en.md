[Back to the README](../README.en.md) · [简体中文](SETUP.md)

# Play your first session

You need a Windows PC and an Android phone that can already run Dark Souls III in GameHub. Confirm that each installation reaches the title screen. Back up both saves and game directories. Work on copies.

## 1. Get the tools and dependencies

Download `DS3-GameHub-Coop-win-x64.zip` and `SHA256SUMS` from [Releases](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest). Compare the output of `Get-FileHash .\DS3-GameHub-Coop-win-x64.zip` against the checksum, then extract the ZIP. Run all commands from the extracted directory.

Create a `parts` directory here. Extract each dependency into a separate subdirectory. Two of them ship a file named `steam_api64.dll`. Keep both original filenames.

| Component | Files to place under `parts` |
| --- | --- |
| [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | Extract the archive. Keep the PC launcher, `ds3sc.dll`, Crashpad and the English locale. Simplified Chinese is optional. |
| [Ultimate ASI Loader 10.1.4](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/tag/v10.1.4) | Use the x64 `dinput8.dll` build. |
| [DS3 LAN bridge](https://github.com/DaughterOfMars/ds3-seamless-splitscreen/tree/b24e372922edc747074d087a8b555425104060bc/prebuilt) | Take `steam_api64.dll` and `steamclient64.dll` from `prebuilt` at commit `b24e372`. |
| [Goldberg 475342f0](https://mr_goldberg.gitlab.io/goldberg_emulator/) | Use the regular x64 `steam_api64.dll` from the archive root. The tool renames the copy during generation. |

The [manifest](../parts.csv) pins the tested SHA-256 hashes. An upstream update can change them. Look for the corresponding release if a hash differs. Omit `schinese.json` to use English. A mismatched optional file will fail validation. All checks run locally.

## 2. Generate the profiles

For remote play, join the same [Tailscale network](https://tailscale.com/download) and copy each device's IPv4 address from its client. On a local network, you can use reachable private addresses instead. Keep game ports private.

Replace these LAN examples with your own addresses, or run `.\Prepare.ps1` for interactive prompts.

```powershell
.\Prepare.ps1 -CheckOnly
.\Prepare.ps1 -PCAddress 10.0.0.10 -PhoneAddress 10.0.0.11 -OutputDirectory .\Pair-home
.\Test-Pair.ps1 -Pair .\Pair-home
```

The default profile targets the base game. Append `-BothDlc` to the generation command only when both players own and have installed both expansions. Use `-Parts D:\MyParts` to read files from another location. Choose a new output directory.

## 3. Launch each copy

1. Leave Steam signed in on Windows. Copy the contents of `Pair-home\PC\Game` next to `DarkSoulsIII.exe` in your PC game copy.
2. Transfer the contents of `Pair-home\Phone\Game` to the corresponding directory on the phone. Check for `SeamlessInit.asi`. Keep the PC and phone launchers separate.
3. In the existing GameHub container, select `ds3sc_launcher.exe`, set the working directory to the game folder and leave arguments blank. Set `dinput` and `dinput8` to prefer Native.
4. Run the PC's own `ds3sc_launcher.exe`. Check the mod version on both title screens before choosing characters.

We used the following settings on the OPPO Find N2. Use drivers that already work with your GPU.

| GameHub 6.3.2 | Setting |
| --- | --- |
| Compatibility | Proton 11.0 ARM64X, FEX 20260103 game preset, ESync on |
| Graphics | Turnip 24.3.0 R12, DXVK 1.10.3, VKD3D 2.12 |
| Display | 1280 × 720, low in-game graphics |
| Device-specific environment | `TU_DEBUG=noconform` |

## 4. Meet and save

Rest at the first bonfire in the Cemetery of Ash to obtain the items. Host with the purple crystal pendant on the phone and join with the grey stone pendant on the PC. Move both characters in the same area. Check what the other player sees on each screen.

Guest progress sync is enabled. Invasions are disabled. Use the rusted pendant to disconnect, then save and exit through the game menu. Keep the container, `LANProfile` and a private backup of `Pair-home`. Saves use `.u25` on the PC and `.m58` on the phone. Keep these files separate from vanilla saves and official multiplayer.

<a id="add-phone"></a>
## 5. Add a phone without replacing the PC profile

Start with a PC configured by this kit. Point `$pc` at its actual game directory. Include `-BothDlc` again if the original pair used it.

```powershell
$pc = 'D:\DS3-Coop\Game'
.\Prepare.ps1 -ExistingPC $pc -PCAddress 10.0.0.10 -PhoneAddress 10.0.0.12 -OutputDirectory .\Pair-next
.\Test-Pair.ps1 -Pair .\Pair-next -ExistingPC $pc
```

Give the new phone its own `Phone\Game` folder. Exit the PC game. Back up `steam_settings\custom_broadcasts.txt` and replace only that file with the copy under `PC-network-only\Game`. The new list retains existing peers. To change an existing phone's address, edit its entry instead of regenerating its identity.

## Restore your setup

Exit the game and keep backups of your mod saves and identities. Switch back to the untouched copy or restore the original game directory. Removing individual DLLs can leave replaced files behind. See [troubleshooting](TROUBLESHOOTING.md#english) for common symptoms.
