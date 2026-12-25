# Build and test / 编译与测试

Use Windows x64 with .NET Framework 4.8 and a Visual Studio 2022 x64 Developer PowerShell with Desktop development with C++ and a Windows SDK. Start at the repository root. You can build and test without installing the game.

使用 Windows x64 和 .NET Framework 4.8。在 Visual Studio 2022 中安装「使用 C++ 的桌面开发」和 Windows SDK。从 x64 开发者 PowerShell 进入仓库根目录执行以下命令。构建和自动化测试无需游戏文件。

```powershell
.\src\Build.ps1
.\tests\Offline.ps1
powershell.exe -NoProfile -File .\tests\Offline.ps1
powershell.exe -NoProfile -Sta -File .\tests\Desktop.ps1
.\tools\Package.ps1
```

The launcher and ASI are written to `src/build`. DS3Coop.exe, the ZIP and SHA256SUMS are written to `dist`. For a session with real components, follow [Setup](docs/SETUP.en.md).

`src/build` 存放启动器和 ASI，`dist` 存放 DS3Coop.exe、ZIP 和校验值。接入真实依赖时请遵循[安装指南](docs/SETUP.md)。

## Architecture / 工作原理

The desktop app uses WPF and C#. The build embeds the two native components, the manifest and the settings templates. It reads the selected ZIP in memory. The optional PC copy only reads the listed game files and media. The scripts remain available for adding a second phone. Desktop tests pass generated profiles to the same independent verifier.

桌面程序使用 WPF 和 C#。编译时嵌入两个原生组件、文件清单和模板。新建配对只在本地处理所选 ZIP。选择复制游戏时只读取指定本体和音视频文件。脚本用于追加手机及独立校验桌面版产物。

1. `Prepare.ps1` reads local archives after extraction. It matches the files against `parts.csv` and assembles two directories. `Test-Pair.ps1` checks the files and configuration before the result is renamed into place.
2. The phone launcher selects its own working directory and waits for the game. Ultimate ASI Loader loads `SeamlessInit.asi`. The adapter calls `modengine_ext_init` from the supplied mod. The PC uses the upstream launcher.
3. Local identities differ. Room passwords match. Each peer list points to the other device. The game owns the save files.

生成工具校验本地文件后分别组装两个目录。手机启动器设置工作目录，ASI 通过插件接口初始化无缝，电脑沿用上游入口。两端各用独立身份，共用房间密码，分别维护自己的存档。

## Pull requests / 提交修改

Report the device, game and mod versions, the last successful step, and a minimal reproduction. Keep game files, real addresses, account IDs, room passwords, saves, crash dumps and complete logs private. Add a regression test for behavioral changes.

请说明设备、游戏和模组版本、最后成功的步骤和最小复现过程。请勿上传本体、真实地址、账户信息、房间密码、存档、转储或完整日志。行为变更请附回归测试。
