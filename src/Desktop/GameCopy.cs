using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace GameHubCoop
{
    sealed class GameCopy
    {
        readonly string source;
        readonly List<string> files = new List<string>();
        readonly long total;
        readonly bool en;

        static void Regular(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Use a local copy without links: " + Path.GetFileName(path));
        }

        void Media(string name, string[] allowed)
        {
            string folder = Path.Combine(source, name);
            Regular(folder);
            foreach (var file in Directory.GetFiles(folder))
            {
                if (allowed.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                    files.Add(Path.Combine(name, Path.GetFileName(file)));
            }
            foreach (var dir in Directory.GetDirectories(folder)) Media(Path.Combine(name, Path.GetFileName(dir)), allowed);
        }

        internal GameCopy(string exe, string root, bool both, bool english)
        {
            en = english;
            if (!Path.GetFileName(exe).Equals("DarkSoulsIII.exe", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Select DarkSoulsIII.exe");
            source = Path.GetDirectoryName(Path.GetFullPath(exe));
            Regular(source);
            if ((root + "\\").StartsWith(source + "\\", StringComparison.OrdinalIgnoreCase))
                throw new IOException(en ? "Move the tool outside the game folder." : "请将工具移到游戏目录之外。");
            files.AddRange(new[]{"DarkSoulsIII.exe", "binkw64.dll", "fmod_event64.dll", "fmodex64.dll"});
            for (int i = 0; i <= 5; i++) { files.Add("Data" + i + ".bdt"); files.Add("Data" + i + ".bhd"); }
            if (both) files.AddRange(new[]{"DLC1.bdt", "DLC1.bhd", "DLC2.bdt", "DLC2.bhd"});
            Media("movie", new[]{".bik"});
            Media("sound", new[]{".fev", ".fsb", ".mch", ".mix", ".rpc"});
            foreach (var file in files)
            {
                var info = new FileInfo(Path.Combine(source, file));
                if (!info.Exists || info.Length == 0)
                    throw new IOException((en ? "Game file missing: " : "缺少游戏文件  ") + file);
                Regular(info.FullName);
                total += info.Length;
            }
            var disk = new DriveInfo(Path.GetPathRoot(root));
            if (disk.AvailableFreeSpace < total + 67108864 || (total > 4294967295 && disk.DriveFormat == "FAT32"))
                throw new IOException(en ? "Choose an NTFS or exFAT drive with room for another copy." : "请将工具移至空间充足的 NTFS 或 exFAT 盘。");
        }

        internal void Copy(string output, Action<string> report, CancellationToken cancel)
        {
            var chunk = new byte[1024 * 1024];
            long done = 0, shown = -1;
            foreach (string name in files)
            {
                string dest = Path.Combine(output, name);
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                using (var input = File.OpenRead(Path.Combine(source, name)))
                using (var writer = File.Open(dest, FileMode.CreateNew, FileAccess.Write))
                {
                    int n;
                    while ((n = input.Read(chunk, 0, chunk.Length)) > 0)
                    {
                        cancel.ThrowIfCancellationRequested();
                        writer.Write(chunk, 0, n);
                        done += n;
                        long pct = 100 * done / total;
                        if (shown != pct)
                        {
                            report((en ? "Copying PC game   " : "正在复制电脑本体   ") + pct + "%");
                            shown = pct;
                        }
                    }
                    if (writer.Length != input.Length) throw new IOException(name);
                }
            }
            if (done != total) throw new IOException("Source files changed during copy.");
        }
    }
}
