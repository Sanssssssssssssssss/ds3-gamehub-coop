using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GameHubCoop
{
    // All paths are local to the selected output. The source installation is read-only.
    public sealed class Pair
    {
        public string Pc, Phone, Mod, GameExe, Root, Output;
        public bool Online, Expansions, English;
        public bool Chinese { get; private set; }
        public Action<string> Progress = s => {};
        public CancellationToken Cancel;

        internal static bool IsPrivate(string value)
        {
            IPAddress ip;
            if (!IPAddress.TryParse(value, out ip) || ip.ToString() != value) return false;
            byte[] b = ip.GetAddressBytes();
            return b.Length == 4 && (b[0] == 10 || b[0] == 192 && b[1] == 168 ||
                b[0] == 172 && b[1] >= 16 && b[1] < 32 || b[0] == 100 && b[1] >= 64 && b[1] < 128);
        }

        static string Player()
        {
            var data = new byte[4];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(data);
            long id = (1L << 56) + (1L << 52) + (1L << 32) + 1 + (BitConverter.ToUInt32(data, 0) % 2147483646);
            return id.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        static void Write(string dir, string name, string value)
        {
            var file = Path.Combine(dir, name);
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            using (var stream = File.Open(file, FileMode.CreateNew, FileAccess.Write))
            {
                var bytes = new UTF8Encoding(false).GetBytes(value);
                stream.Write(bytes, 0, bytes.Length);
            }
            if (File.ReadAllText(file) != value) throw new IOException("Write verification failed: " + name);
        }

        void Build(Components parts, string role, string folder, string player, string room)
        {
            bool phone = role == "Phone";
            foreach (var e in parts.Files.Where(x => x.Bytes != null && (x.Role == "Both" || x.Role == role)))
            {
                Cancel.ThrowIfCancellationRequested();
                string file = Path.Combine(folder, e.Target);
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                using (var stream = File.Open(file, FileMode.CreateNew, FileAccess.Write))
                    stream.Write(e.Bytes, 0, e.Bytes.Length);
                if (Components.Hash(File.ReadAllBytes(file)) != e.Hash) throw new IOException("Hash mismatch: " + e.Target);
            }
            string locale = Chinese ? "schinese" : "english";
            string settings = Encoding.UTF8.GetString(Components.Resource("settings.ini"))
                .Replace("@ROOM@", room).Replace("@EXT@", phone ? "m58" : "u25").Replace("@LOCALE@", locale);
            Write(folder, "SeamlessCoop/ds3sc_settings.ini", settings);
            if (phone) Write(folder, "SeamlessCoop/load_order.txt", "ds3sc.dll\r\n");
            Write(folder, "LANProfile/settings/user_steam_id.txt", player);
            Write(folder, "LANProfile/settings/account_name.txt", "DS3-" + role);
            Write(folder, "LANProfile/settings/language.txt", locale);
            Write(folder, "LANProfile/settings/listen_port.txt", "47584");
            Write(folder, "local_save.txt", "LANProfile");
            Write(folder, "steam_appid.txt", "374320");
            Write(folder, "steam_settings/steam_appid.txt", "374320");
            Write(folder, "steam_settings/custom_broadcasts.txt", phone ? Pc : Phone);
            Write(folder, "steam_settings/disable_overlay.txt", "");
            Write(folder, "steam_settings/build_id.txt", "10167187");
            Write(folder, "steam_settings/steam_interfaces.txt", Encoding.UTF8.GetString(Components.Resource("steam_interfaces.txt")).Trim());
            Write(folder, "steam_settings/DLC.txt", Expansions ? "506970=Ashes of Ariandel\n506971=The Ringed City\n" : "");
            Write(folder, "steam_settings/depots.txt", Expansions ? "374321\n506970\n506971\n" : "374321\n");
        }

        public async Task Create()
        {
            if (!IsPrivate(Pc) || !IsPrivate(Phone) || Pc == Phone)
                throw new ArgumentException(English ? "Enter two different LAN or Tailscale IPv4 addresses." : "请填两个不同的局域网或 Tailscale IPv4 地址。");
            string root = Path.GetFullPath(Root);
            string final = Path.GetFullPath(Output);
            if (!String.Equals(Path.GetDirectoryName(final).TrimEnd('\\'), root.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) ||
                 !Path.GetFileName(final).StartsWith("Pair-", StringComparison.Ordinal) ||
                 Directory.Exists(final) || File.Exists(final))
                throw new IOException(English ? "Select a new pair folder." : "目标目录已存在，请使用新的配对目录。");
            if (File.Exists(Path.Combine(root, "DarkSoulsIII.exe")))
                throw new IOException(English ? "Move DS3Coop.exe outside the game folder." : "请将 DS3Coop.exe 移到游戏目录之外。");
            var game = String.IsNullOrEmpty(GameExe) ? null : new GameCopy(GameExe, root, Expansions, English);
            var files = new Components(English, Progress, Cancel);
            await files.Collect(Mod, Path.Combine(root, "parts"), Online);
            Chinese = !English && files.Files.Any(x => x.Optional && x.Bytes != null);
            string id = Player(), mobile;
            do { mobile = Player(); } while (mobile == id);
            string room = Guid.NewGuid().ToString("N").Substring(0, 16);
            string stage = Path.Combine(root, "Pair.partial-" + Guid.NewGuid().ToString("N"));
            if (Directory.Exists(stage)) throw new IOException(stage);
            Directory.CreateDirectory(stage);
            try
            {
                Progress(English ? "Preparing the PC folder and Phone.zip…" : "正在生成电脑目录和 Phone.zip…");
                string computer = Path.Combine(stage, @"PC\Game");
                string phone = Path.Combine(stage, @"Phone\Game");
                Build(files, "PC", computer, id, room);
                Build(files, "Phone", phone, mobile, room);
                // Only the phone overlay goes in the archive. Never include the game or PC identity.
                string archive = Path.Combine(stage, "Phone.zip");
                using (var output = ZipFile.Open(archive, ZipArchiveMode.Create))
                {
                    foreach (var path in Directory.GetFiles(phone, "*", SearchOption.AllDirectories))
                    {
                        string relative = path.Substring(phone.Length + 1).Replace('\\', '/');
                        output.CreateEntryFromFile(path, relative, CompressionLevel.Optimal);
                    }
                }
                using (var zip = ZipFile.OpenRead(archive))
                {
                    if (zip.Entries.Count != Directory.GetFiles(phone, "*", SearchOption.AllDirectories).Length)
                        throw new InvalidDataException("Incomplete Phone.zip");
                    foreach (var e in zip.Entries)
                    {
                        using (var source = e.Open())
                        using (var buf = new MemoryStream())
                        {
                            source.CopyTo(buf);
                            if (!buf.ToArray().SequenceEqual(File.ReadAllBytes(Path.Combine(phone, e.FullName))))
                                throw new InvalidDataException(e.FullName);
                        }
                    }
                }
                if (game != null) game.Copy(computer, Progress, Cancel);
                Cancel.ThrowIfCancellationRequested();
                Directory.Move(stage, final);
            }
            catch
            {
                // Delete only the new, unique staging directory owned by this run.
                var tmp = new DirectoryInfo(stage);
                if (tmp.Exists && tmp.FullName == stage && tmp.Parent.FullName == new DirectoryInfo(root).FullName &&
                    (tmp.Attributes & FileAttributes.ReparsePoint) == 0)
                    try { tmp.Delete(true); } catch (IOException) {} catch (UnauthorizedAccessException) {}
                throw;
            }
        }
    }
}
