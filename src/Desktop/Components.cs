using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GameHubCoop
{
    // Only manifest names are read. Never extract a path supplied by an archive.
    sealed class Components
    {
        internal sealed class Entry
        {
            internal string Target, Role, Source, Hash;
            internal byte[] Bytes;
            internal bool Optional { get { return Target.EndsWith("/schinese.json"); } }
            internal string Name { get { return Path.GetFileName(Target); } }
        }

        internal readonly List<Entry> Files = new List<Entry>();
        readonly bool en;
        readonly Action<string> status;
        readonly CancellationToken cancel;
        const int MaxInput = 12 * 1024 * 1024;
        const int MaxTransfer = 32 * 1024 * 1024;
        const string Bridge = "https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/";
        const string Loader = "https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/download/v10.1.4/Ultimate-ASI-Loader-NoPDB_x64.zip";
        const string Gold = "https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download";

        internal static byte[] Resource(string name)
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            {
                if (s == null) throw new InvalidDataException(name);
                return ReadLimited(s, MaxInput);
            }
        }

        static byte[] ReadLimited(Stream input, int limit)
        {
            using (var output = new MemoryStream())
            {
                byte[] buf = new byte[32768];
                int n;
                while ((n = input.Read(buf, 0, buf.Length)) != 0)
                {
                    if (output.Length + n > limit) throw new InvalidDataException("File exceeds size limit.");
                    output.Write(buf, 0, n);
                }
                return output.ToArray();
            }
        }

        internal static string Hash(byte[] b)
        {
            using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(b)).Replace("-", "");
        }

        internal Components(bool english, Action<string> progress, CancellationToken token)
        {
            en = english;
            status = progress;
            cancel = token;
            var csv = Encoding.UTF8.GetString(Resource("parts.csv"));
            foreach (var line in csv.Split(new[]{'\n'}, StringSplitOptions.RemoveEmptyEntries).Skip(1))
            {
                string[] fields = line.Trim().Replace("\"", "").Split(',');
                Files.Add(new Entry { Target = fields[0], Role = fields[1], Source = fields[2], Hash = fields[3] });
            }
            foreach (string name in new[]{"ds3sc_launcher.exe", "SeamlessInit.asi"})
            {
                var data = Resource(name);
                Files.Add(new Entry { Target = name, Role = "Phone", Source = "Local", Hash = Hash(data), Bytes = data });
            }
        }

        bool Wanted(string name)
        {
            return Files.Any(e => e.Bytes == null && (e.Name.Equals(name, StringComparison.OrdinalIgnoreCase) ||
                (e.Source == "Goldberg" && name.Equals("steam_api64.dll", StringComparison.OrdinalIgnoreCase))));
        }

        void Match(byte[] bytes)
        {
            string digest = Hash(bytes);
            foreach (var e in Files.Where(e => e.Hash == digest)) e.Bytes = bytes;
        }

        void ImportZip(Stream stream)
        {
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                if (zip.Entries.Count > 5000) throw new InvalidDataException("ZIP entry limit exceeded.");
                long total = 0;
                foreach (var entry in zip.Entries)
                {
                    cancel.ThrowIfCancellationRequested();
                    if (!Wanted(entry.Name) || entry.Length > MaxInput) continue;
                    total += entry.Length;
                    if (total > 2 * MaxTransfer) throw new InvalidDataException("ZIP size limit exceeded.");
                    using (var input = entry.Open()) Match(ReadLimited(input, MaxInput));
                }
            }
        }

        void Import(string path, int depth)
        {
            cancel.ThrowIfCancellationRequested();
            var flags = File.GetAttributes(path);
            if ((flags & FileAttributes.ReparsePoint) != 0) return;
            if ((flags & FileAttributes.Directory) != 0)
            {
                if (depth < 6)
                    foreach (var child in Directory.EnumerateFileSystemEntries(path)) Import(child, depth + 1);
                return;
            }
            if (path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                if (new FileInfo(path).Length > 128 * 1024 * 1024) return;
                try { using (var s = File.OpenRead(path)) ImportZip(s); }
                catch (InvalidDataException)
                {
                    throw new InvalidDataException(Path.GetFileName(path) + (en ?
                        " is unreadable. Download the ZIP again or use the extracted files." :
                        " 无法读取。请重新下载 ZIP，或将解压后的文件放进 parts。"));
                }
            }
            else if (Wanted(Path.GetFileName(path)))
            {
                using (var s = File.OpenRead(path)) Match(ReadLimited(s, MaxInput));
            }
        }

        void Require(string group)
        {
            var names = Files.Where(e => e.Source == group && e.Bytes == null && !e.Optional)
                             .Select(e => e.Name).ToArray();
            if (names.Length == 0) return;
            string hint = group == "Seamless" ?
                (en ? "Select the DS3 Seamless Co-op 0.1.1 ZIP." : "请选择黑魂 3 无缝联机 0.1.1 的原始 ZIP。") :
                (en ? "Place the matching version under parts and retry." : "把对应版本放进 parts 后重试。");
            throw new InvalidDataException(group + "  ·  " + string.Join(", ", names) +
                (en ? " missing or wrong version. " : " 缺失或版本不符。") + hint);
        }

        internal async Task Collect(string archive, string parts, bool online)
        {
            status(en ? "Checking the mod files…" : "正在核对无缝联机文件…");
            // A file the player explicitly chose must work on its own. Otherwise stale
            // copies in parts could silently replace a wrong or incomplete download.
            if (!String.IsNullOrEmpty(archive))
            {
                if (!File.Exists(archive) || !archive.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException(en ? "Select the original Seamless Co-op ZIP." : "请选择无缝联机原始 ZIP 文件。");
                Import(archive, 0);
                Require("Seamless");
            }
            if (Directory.Exists(parts)) Import(parts, 0);
            Require("Seamless");
            foreach (string group in new[]{"Loader", "Bridge", "Goldberg"})
            {
                if (online && Files.Any(e => e.Source == group && e.Bytes == null))
                {
                    status((en ? "Downloading and checking " : "正在下载并校验 ") + group + "…");
                    try
                    {
                        if (group == "Bridge")
                        {
                            foreach (var entry in Files.Where(e => e.Source == group && e.Bytes == null))
                                Match(await Fetch(Bridge + entry.Name));
                        }
                        else ImportZip(new MemoryStream(await Fetch(group == "Loader" ? Loader : Gold)));
                    }
                    catch (Exception ex)
                    {
                        cancel.ThrowIfCancellationRequested();
                        throw new IOException(group + (en ? " download failed. Add the files to parts and retry."
                            : " 下载失败。请按离线说明把文件放进 parts 再重试。"), ex);
                    }
                }
                Require(group);
            }
        }

        async Task<byte[]> Fetch(string url)
        {
            // No account, cookies, telemetry, local paths or player addresses are sent.
            using (var handler = new HttpClientHandler { UseCookies = false, AllowAutoRedirect = false })
            using (var client = new HttpClient(handler))
            using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancel))
            {
                deadline.CancelAfter(TimeSpan.FromSeconds(100));
                var token = deadline.Token;
                var uri = new Uri(url);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("DS3-GameHub-Coop/0.2");
                for (int i = 0; i < 6; ++i)
                {
                    if (uri.Scheme != "https" || !uri.IsDefaultPort || uri.UserInfo != "" ||
                        !new[]{"github.com","release-assets.githubusercontent.com","objects.githubusercontent.com",
                            "raw.githubusercontent.com","gitlab.com","storage.googleapis.com","cdn.artifacts.gitlab-static.net"}
                            .Contains(uri.Host)) throw new InvalidDataException("Unexpected download host");
                    using (var resp = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, token))
                    {
                        if ((int)resp.StatusCode >= 300 && (int)resp.StatusCode < 400 && resp.Headers.Location != null)
                        {
                            uri = new Uri(uri, resp.Headers.Location);
                            continue;
                        }
                        resp.EnsureSuccessStatusCode();
                        if (resp.Content.Headers.ContentLength > MaxTransfer) throw new InvalidDataException();
                        using (var s = await resp.Content.ReadAsStreamAsync())
                        using (var data = new MemoryStream())
                        {
                            var buf = new byte[65536];
                            int n;
                            while ((n = await s.ReadAsync(buf, 0, buf.Length, token)) > 0)
                            {
                                if (data.Length + n > MaxTransfer) throw new InvalidDataException();
                                data.Write(buf, 0, n);
                            }
                            return data.ToArray();
                        }
                    }
                }
                throw new InvalidDataException("Too many redirects");
            }
        }
    }
}
