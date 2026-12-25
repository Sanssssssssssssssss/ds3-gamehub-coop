[首页](../README.md) · [English](#english)

# 测试范围

| 环境 | 验证到哪一步 |
| --- | --- |
| 原始适配器，OPPO Find N2 开房 | 电脑加入灰烬墓地，两人同场，玩家确认同步。之后有一次 Vulkan 设备丢失。 |
| 原始适配器，Xiaomi 17 Pro Max 开房 | 双端进入同一房间，成员数为 2。另一次异地测试中途中断，原因未定。 |
| v0.1.0，Windows x64 | 使用本地依赖重新生成两端文件。双 DLC 配置和实测清单的 37 个固定文件中，35 个哈希一致。其余两个是本次重编的手机启动器和 ASI。 |
| v0.2.0，Windows x64 | 使用当前实测版本的无缝 ZIP，联网取回其余三组组件。双端文件通过独立脚本校验。 |
| v0.2.0，模拟游戏目录 | 触发桌面按钮生成，检查压缩包层级、可选副本、损坏输入、复制时取消、保护旧配置和原目录。 |
| v0.2.1，升级 | 新工具读取 v0.2.0 生成的配对副本，直接显示原目录。 |
| v0.2.1，异常输入 | 核对选错的 ZIP、已损坏的手机包、PC 组件被替换、错误的 DLC 列表、混填地址和从备份恢复压缩包。 |
| v0.2.2，Windows x64 | 找到实际 Steam 安装和同目录 ZIP，核对游戏清单中的文件大小、程序与动态库的 SHA-256。打开 v0.2.1 配对副本，原手机包校验通过。 |
| v0.2.2，模拟文件 | 测试多个 Steam 库、多个候选 ZIP、游戏文件同长度损坏、复制时取消和排除额外文件。 |
| 自动化测试 | PowerShell 5.1 和 7，合成依赖，验证配对、追加手机、拒绝错误文件与启动前检查。 |

新版尚未重做手机实机联机或整份游戏复制。基础版和英文回退只通过离线检查。三人同场和长时间稳定性仍待验证。

<a id="english"></a>
# Test scope

[English README](../README.en.md)

| Environment | Evidence |
| --- | --- |
| Original adapter, OPPO Find N2 hosting | Both players met in the Cemetery of Ash and confirmed sync. A later launch hit a Vulkan device loss. |
| Original adapter, Xiaomi 17 Pro Max hosting | Both clients joined one lobby with two members. A remote session also disconnected for an undetermined reason. |
| v0.1.0, Windows x64 | The two-expansion profile produced 35 matching hashes out of 37 fixed files compared with the earlier setup. The rebuilt launcher and ASI account for the two changes. |
| v0.2.0, Windows x64 | Imported the tested Seamless ZIP, downloaded three dependencies and validated both profiles with an independent script. |
| v0.2.0, synthetic game | Exercised the desktop button, Android ZIP layout, optional copy, broken archives, cancellation during copy and preservation of earlier files. |
| v0.2.1, upgrade | Opened a copy of an existing v0.2.0 pair and verified its original files. |
| v0.2.1, error handling | Checked a wrong input ZIP, a damaged phone archive, a changed PC component, inconsistent DLC lists, mixed network types and recovery from backup. |
| v0.2.2, Windows x64 | Found a Steam installation and adjacent ZIP. Checked file sizes and the SHA-256 of the executable and libraries. Reopened an existing v0.2.1 pair and verified its phone archive. |
| v0.2.2, synthetic files | Checked a second Steam library, ambiguous ZIPs, same-size corruption, cancellation and exclusion of extra files. |
| Automated tests | Windows PowerShell 5.1 and PowerShell 7 use synthetic dependencies for pairing, adding a phone, failure cases and launcher preflight. |

A live phone session and a full game copy with the new build are pending. Base-game and English fallback checks were offline only. Three-player sync and sustained play remain unverified.
