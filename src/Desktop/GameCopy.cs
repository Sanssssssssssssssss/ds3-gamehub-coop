using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

namespace GameHubCoop
{
    internal sealed class GameCopy
    {
        internal sealed class Entry
        {
            internal string Name, Hash;
            internal long Size;
        }
        readonly string source;
        readonly long total;
        readonly bool en;
        readonly List<Entry> files;

        internal static List<Entry> List(bool dlc)
        {
            var entries = new List<Entry>();
            var csv = Encoding.ASCII.GetString(Components.Resource("game-1.15.2.csv"));
            foreach (string line in csv.Split(new[]{'\n'}, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] data = line.Trim().Split(',');
                if (!dlc && data[0].StartsWith("DLC", StringComparison.Ordinal)) continue;
                entries.Add(new Entry { Name = data[0], Size = long.Parse(data[1]), Hash = data[2] });
            }
            return entries;
        }

        internal static string Digest(string path)
        {
            using (var hash = new SHA256CryptoServiceProvider())
            using (var file = File.OpenRead(path)) return BitConverter.ToString(hash.ComputeHash(file)).Replace("-", "");
        }

        internal static void Regular(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Use a regular file or directory: " + Path.GetFileName(path));
        }

        internal static string Find(string root)
        {
            var steam = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string;
            if (String.IsNullOrWhiteSpace(steam)) return "";
            return FindIn(steam, root);
        }

        internal static string FindIn(string steam, string root)
        {
            var libraries = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { steam };
            string vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
            if (File.Exists(vdf) && new FileInfo(vdf).Length < 1024 * 1024)
            {
                foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                    libraries.Add(m.Groups[1].Value.Replace(@"\\", @"\"));
            }
            foreach (string path in libraries)
            {
                if (!Regex.IsMatch(path, @"^[A-Za-z]:[\\/]")) continue;
                string exe = Path.Combine(path, @"steamapps\common\DARK SOULS III\Game\DarkSoulsIII.exe");
                if (File.Exists(exe) && !IsWithin(root, Path.GetDirectoryName(exe)) &&
                    !File.Exists(Path.Combine(Path.GetDirectoryName(exe), "ds3sc_launcher.exe"))) return exe;
            }
            return "";
        }

        internal static string FindArchive(string root)
        {
            var matches = Directory.EnumerateFiles(root, "*.zip")
                .Where(p => Path.GetFileName(p).IndexOf("seamless", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    (File.GetAttributes(p) & FileAttributes.ReparsePoint) == 0)
                .Take(2).ToList();
            return matches.Count == 1 ? matches[0] : "";
        }

        static bool IsWithin(string file, string parent)
        {
            return Path.GetFullPath(file).StartsWith(Path.GetFullPath(parent).TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);
        }

        internal GameCopy(string exe, string output, bool dlc, bool english)
        {
            en = english;
            if (String.IsNullOrWhiteSpace(exe) || !String.Equals(Path.GetFileName(exe), "DarkSoulsIII.exe", StringComparison.OrdinalIgnoreCase))
                throw new IOException(en ? "Select DarkSoulsIII.exe in the original game folder." : "请在原版游戏目录选 DarkSoulsIII.exe。");
            source = Path.GetDirectoryName(Path.GetFullPath(exe));
            Regular(source);
            if (IsWithin(output,source) || IsWithin(exe,output) || File.Exists(Path.Combine(source,"ds3sc_launcher.exe")))
                throw new IOException(en ? "Select a clean source and put DS3Coop.exe outside it." : "请选择原版游戏，并把 DS3Coop.exe 放到游戏目录外。");
            files = List(dlc);
            foreach (Entry file in files)
            {
                string path = Path.Combine(source,file.Name);
                var info = new FileInfo(path);
                if (!info.Exists || info.Length != file.Size)
                    throw new IOException((en ? "Missing or different game file: " : "游戏文件缺失或大小不符  ") + file.Name);
                Regular(path);
                if ((file.Name.EndsWith(".exe") || file.Name.EndsWith(".dll")) && Digest(path) != file.Hash)
                    throw new IOException((en ? "Expected original version 1.15.2: " : "请选择 1.15.2 原版文件  ") + file.Name);
                total += file.Size;
            }
            var drive = new DriveInfo(Path.GetPathRoot(output));
            if (drive.AvailableFreeSpace < total + 67108864 || drive.DriveFormat == "FAT32")
                throw new IOException(en ? "Allow 28 GB on an NTFS or exFAT volume." : "请使用有约 28 GB 空间的 NTFS 或 exFAT 盘。");
        }

        internal void Copy(string dest, Action<string> report, CancellationToken cancel)
        {
            byte[] chunk = new byte[1024*1024];
            long done = 0, last = -1;
            foreach (Entry entry in files)
            {
                if (entry.Name == "steam_api64.dll") continue; // verified at source, supplied by the LAN bridge in the copy
                string target = Path.Combine(dest, entry.Name);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                using (var stream = File.OpenRead(Path.Combine(source,entry.Name)))
                using (var writer = File.Open(target, FileMode.CreateNew, FileAccess.Write))
                using (var sha = new SHA256CryptoServiceProvider())
                {
                    int n;
                    while ((n = stream.Read(chunk,0,chunk.Length)) != 0)
                    {
                        cancel.ThrowIfCancellationRequested();
                        sha.TransformBlock(chunk,0,n,chunk,0);
                        writer.Write(chunk,0,n);
                        done += n;
                        long pct = done * 100 / total;
                        if (last != pct)
                        {
                            last = pct;
                            report((en ? "Copying PC files and checking their contents  " : "正在复制并校验游戏  ") + pct + "%");
                        }
                    }
                    sha.TransformFinalBlock(chunk,0,0);
                    if (writer.Length != entry.Size || BitConverter.ToString(sha.Hash).Replace("-", "") != entry.Hash)
                        throw new IOException((en ? "Version mismatch: " : "校验未通过  ") + entry.Name);
                }
            }
        }
    }
}
