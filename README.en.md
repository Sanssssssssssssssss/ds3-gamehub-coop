<h1><img src="docs/assets/title.svg" width="100%" alt="DS3 GameHub Co-op"></h1>

[简体中文](README.md) · [Setup](docs/SETUP.en.md) · [Troubleshooting](docs/TROUBLESHOOTING.md#english) · [Changelog](CHANGELOG.md)

Host a Dark Souls III Seamless Co-op session on an Android phone running GameHub. Join from a Windows PC on the same LAN, or use Tailscale if you're on different networks.

**[Download DS3Coop.exe](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/DS3Coop.exe)**　[Get Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files)　[Android guide](https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?lang=en&role=phone#play)

You need these two files on Windows x64. The app fetches the other components from GitHub and GitLab (about 20 MB). [Offline setup](docs/SETUP.en.md#offline) · [Checksums](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/releases/latest/download/SHA256SUMS)

## Install

Each player needs a licensed copy. Start the game on both devices and look for **App Ver. 1.15.2** and **Regulation Ver. 1.35** on the title screen. Quit and back up your saves. Sign in to Steam on the PC. Use a GameHub container that already runs the game on the phone.

1. Put `DS3Coop.exe` in an empty folder on the PC and open it.
2. Drop in the Seamless Co-op ZIP. Choose **Select game** and point to the original `DarkSoulsIII.exe`. The app makes a separate game copy next to the tool (about 25 GB). [Already have a copy?](docs/SETUP.en.md#existing)
3. Enter both IPv4 addresses. For remote play, use the Tailscale address of each device. Click **Create pair**.

<img src="docs/assets/setup-en.png" width="610" alt="The Windows app with a Seamless ZIP, example LAN addresses and the optional game copy left blank">

The example shows a player who already has a game copy. Use your own addresses.

## Join a session

Open the new `Pair-…` folder. **Send only `Phone.zip` to the phone player in private.** The app has already set a shared password.

| | Android host | Windows guest |
| --- | --- | --- |
| Install | Back up the phone game and extract `Phone.zip` next to `DarkSoulsIII.exe`. | If you selected the game, open `PC\Game`. Otherwise copy its contents into your separate installation. |
| Launch | In the same GameHub container, prefer Native for `dinput` and `dinput8`. Select `ds3sc_launcher.exe`. | Sign in to Steam and run `ds3sc_launcher.exe` in the PC copy. |
| In game | Use the purple **Crystalline Pendant** first. | Then use the grey **Stone Pendant**. |

Both title screens should show **Seamless Co-op v0.1.1**. With a new character, rest at the first bonfire in the Cemetery of Ash. Meet in the same area and check that each player can see the other move.

> [!IMPORTANT]
> Reuse both launchers next time. Creating a new pair changes the local identities and password. Keep the GameHub container and `LANProfile`. The PC uses `.u25` saves and the phone uses `.m58`. Keep co-op saves away from official multiplayer.

[Vanilla title](docs/TROUBLESHOOTING.md#english) · [No lobby](docs/TROUBLESHOOTING.md#english) · [Add a phone or change an address](docs/SETUP.en.md#add-phone) · [Restore the original game](docs/SETUP.en.md#restore)

## Compatibility

This is an independent GameHub adapter. Players confirmed synchronized movement on an OPPO Find N2 and a two-member lobby on a Xiaomi 17 Pro Max with the original adapter. We tested downloads, packaging and file checks in the new Windows app. A live session with the v0.2.0 output is still pending. [Test results and limits](docs/VERIFICATION.md#english)

[Adapter source](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/mod/gamehub/src) · [Original adapter](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/tree/gamehub-baseline) · [Building and testing](CONTRIBUTING.md) · [MIT](LICENSE) · [Dependencies](THIRD_PARTY.md)
