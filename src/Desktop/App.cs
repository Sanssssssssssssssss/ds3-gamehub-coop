using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.Win32;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
[assembly: System.Reflection.AssemblyTitle("DS3 GameHub Co-op")]
[assembly: System.Reflection.AssemblyProduct("DS3 GameHub Co-op")]
[assembly: System.Reflection.AssemblyVersion("0.2.2.0")]

namespace GameHubCoop
{
    public sealed class App
    {
        const string Site = "https://sanssssssssssssssss.github.io/ds3-gamehub-coop/";
        const string Nexus = "https://www.nexusmods.com/darksouls3/mods/1895?tab=files";
        readonly string root = Path.GetDirectoryName(typeof(App).Assembly.Location);
        string mod = "", game = "", steamGame = "", previous, detected = "";
        bool en, done, returning;
        Pair pair;
        CancellationTokenSource running;
        public readonly Window View;

        [STAThread]
        public static void Main()
        {
            try
            {
                if (System.Net.ServicePointManager.SecurityProtocol != System.Net.SecurityProtocolType.SystemDefault)
                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                var application = new Application();
                var form = new App(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "zh", true);
                application.Run(form.View);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "DS3 GameHub Co-op");
            }
        }

        public App(bool english, bool detect)
        {
            en = english;
            using (var s = new MemoryStream(Components.Resource("Main.xaml")))
                View = (Window)XamlReader.Load(s);
            View.MaxHeight = Math.Max(360, SystemParameters.WorkArea.Height - 16);
            if (detect)
            {
                try
                {
                    var choices = NetworkInterface.GetAllNetworkInterfaces()
                        .Where(n => n.OperationalStatus == OperationalStatus.Up)
                        .SelectMany(n => n.GetIPProperties().UnicastAddresses.Select(u => new { Network = n, Ip = u.Address }))
                        .Where(u => u.Ip.AddressFamily == AddressFamily.InterNetwork && Pair.IsPrivate(u.Ip.ToString())).ToList();
                    var tail = choices.Where(x => x.Ip.ToString().StartsWith("100.") &&
                        (x.Network.Name + " " + x.Network.Description).IndexOf("Tailscale", StringComparison.OrdinalIgnoreCase) >= 0)
                        .Select(x => x.Ip.ToString()).Distinct().ToList();
                    var local = choices.Where(x => !x.Ip.ToString().StartsWith("100.")).Select(x => x.Ip.ToString()).Distinct().ToList();
                    if (tail.Count == 1) detected = tail[0];
                    else if (tail.Count == 0 && local.Count == 1) detected = local[0];
                    Box("PC").Text = detected;
                }
                catch (NetworkInformationException) {}
                // Suggest locations without opting the player into a full copy.
                try { steamGame = GameCopy.Find(root); } catch (Exception) { steamGame = ""; }
                try { mod = GameCopy.FindArchive(root); } catch (IOException) {} catch (UnauthorizedAccessException) {}
                var list = (ComboBox)View.FindName("History");
                var folders = Directory.GetDirectories(root, "Pair-*")
                    .Where(p => (File.GetAttributes(p) & FileAttributes.ReparsePoint) == 0 &&
                        Directory.Exists(Path.Combine(p, "PC", "Game")) && Directory.Exists(Path.Combine(p, "Phone", "Game")))
                    .OrderByDescending(Directory.GetCreationTimeUtc).ToArray();
                if (folders.Length > 0)
                {
                    previous = folders[0];
                    list.ItemsSource = folders.Select(Path.GetFileName).ToArray();
                    list.SelectedIndex = 0;
                    list.SelectionChanged += delegate {
                        if (list.SelectedIndex >= 0) ShowExisting(folders[list.SelectedIndex]);
                    };
                }
            }
            Box("PC").TextChanged += delegate { UpdateDetected(); };
            Box("Phone").TextChanged += delegate { UpdateDetected(); };
            Btn("Verify").Click += delegate { CheckFiles(); };
            Btn("Nexus").Click += delegate { Open(Nexus); };
            Btn("Help").Click += delegate { Open(Site + (en ? "?lang=en" : "")); };
            Btn("Language").Click += delegate { en = !en; Render(); };
            Btn("Offline").Click += delegate
            {
                try
                {
                    string parts = Path.Combine(root, "parts");
                    Directory.CreateDirectory(parts);
                    Open(parts);
                    Info(T("将各组件 ZIP 或解压目录放在这里，取消勾选下载即可离线生成。",
                        "Put ZIPs or extracted components here. Uncheck downloads to work offline."), false);
                }
                catch (Exception ex) { Info(ex.Message, true); }
            };
            Btn("Recent").Click += delegate {
                if (running != null) return;
                if (!done) { ShowExisting(previous); return; }
                done = false;
                returning = false;
                pair = null;
                Render();
            };
            Btn("PickMod").Click += delegate { Choose(true); };
            Btn("UseSteam").Click += delegate { game = steamGame; Render(); };
            Btn("PickGame").Click += delegate { Choose(false); };
            Btn("ClearGame").Click += delegate { game = ""; Render(); };
            Btn("Make").Click += async delegate { await Run(); };
            Btn("ShowZip").Click += delegate
            {
                try { Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), "/select,\"" + Path.Combine(pair.Output, "Phone.zip") + "\""); }
                catch (Exception ex) { Info(ex.Message, true); }
            };
            Btn("ShowPC").Click += delegate { Open(Path.Combine(pair.Output, "PC", "Game")); };
            View.PreviewDragOver += (sender, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    e.Effects = running == null && !done ? DragDropEffects.Copy : DragDropEffects.None;
                    e.Handled = true;
                }
            };
            View.PreviewDrop += (sender, e) =>
            {
                if (running != null || done || !e.Data.GetDataPresent(DataFormats.FileDrop)) return;
                var chosen = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (chosen.Length == 1 && chosen[0].EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                { mod = chosen[0]; Render(); }
                else if (chosen.Length == 1 && String.Equals(Path.GetFileName(chosen[0]), "DarkSoulsIII.exe", StringComparison.OrdinalIgnoreCase))
                { game = chosen[0]; Render(); }
                else Info(T("请拖入一个无缝联机 ZIP 或 DarkSoulsIII.exe。", "Drop a single Seamless ZIP or DarkSoulsIII.exe."), true);
                e.Handled = true;
            };
            View.Closing += (sender, e) => { if (running != null) { e.Cancel = true; running.Cancel(); } };
            if (previous == null) Render();
            else ShowExisting(previous);
        }

        string T(string zh, string english) { return en ? english : zh; }
        Button Btn(string name) { return (Button)View.FindName(name); }
        TextBox Box(string name) { return (TextBox)View.FindName(name); }
        TextBlock Label(string name) { return (TextBlock)View.FindName(name); }
        CheckBox Flag(string name) { return (CheckBox)View.FindName(name); }

        void Open(string value)
        {
            try { Process.Start(new ProcessStartInfo(value) { UseShellExecute = true }); }
            catch (Exception ex) { Info(ex.Message, true); }
        }

        void UpdateDetected()
        {
            var hint = Label("NetworkHint");
            var mixed = Pair.Mixed(Box("PC").Text.Trim(), Box("Phone").Text.Trim());
            hint.Text = mixed ? T("两个地址来自不同的网络。异地联机时两边都填 Tailscale 地址。",
                "These look like different networks. For remote play enter both Tailscale addresses.") :
                T("异地用两端的 Tailscale 地址，同一局域网用内网地址。", "Use two Tailscale addresses for remote play or two LAN addresses at home.");
            hint.Foreground = mixed ? Brushes.Maroon : (Brush)View.Resources["Muted"];
            Label("Auto").Text = detected.Length != 0 && Box("PC").Text == detected ? T("已识别", "Detected") : "";
        }

        void Choose(bool archive)
        {
            var picker = new OpenFileDialog { CheckFileExists = true, Multiselect = false,
                Filter = archive ? "Seamless Co-op 0.1.1 (*.zip)|*.zip" : "DarkSoulsIII.exe|DarkSoulsIII.exe" };
            if (picker.ShowDialog(View) != true) return;
            if (archive) mod = picker.FileName;
            else game = picker.FileName;
            Render();
        }

        void Info(string text, bool error)
        {
            Label("Status").Text = text;
            Label("Status").Foreground = error ? Brushes.Maroon :
                (Brush)View.Resources["Muted"];
        }

        void CheckFiles()
        {
            string folder = pair.Output;
            try
            {
                Pair.VerifyDelivery(folder, en);
                Info(T("Phone.zip 与手机目录一致。两端组件和配置检查通过。网络需在游戏中确认。",
                    "Phone.zip matches the phone folder. Files and settings checked. Test the connection in game."), false);
                Btn("ShowZip").IsEnabled = true;
            }
            catch (Exception ex)
            {
                Info(ex.Message, true);
                Btn("ShowZip").IsEnabled = false;
            }
        }

        void ShowExisting(string path)
        {
            previous = path;
            done = true;
            returning = true;
            pair = new Pair { Output = path };
            Render();
        }

        void Render()
        {
            Btn("Language").Content = T("English", "简体中文");
            Btn("Help").Content = T("安装说明", "Guide");
            Btn("Recent").Visibility = previous == null ? Visibility.Collapsed : Visibility.Visible;
            Btn("Recent").Content = done ? T("新建其他配对…", "New pair…") : T("返回已有配对", "Back to existing pair");
            Btn("Make").Content = done ? T("完成", "Done") : T("生成联机包", "Create pair");
            ((FrameworkElement)View.FindName("Done")).Visibility = done ? Visibility.Visible : Visibility.Collapsed;
            ((FrameworkElement)View.FindName("Setup")).Visibility = done ? Visibility.Collapsed : Visibility.Visible;
            Label("Heading").Text = T("黑暗之魂 3 无缝联机", "Dark Souls III Co-op");
            if (done)
            {
                var list = (ComboBox)View.FindName("History");
                list.Visibility = returning && list.Items.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
                bool gameCopied = File.Exists(Path.Combine(pair.Output, @"PC\Game\DarkSoulsIII.exe"));
                Label("Ready").Text = returning ? T("继续用原来的启动器和角色，无需重新生成。", "Keep using the same launchers and characters.") :
                    T("联机包已保存。房间密码已填好。", "Pair created. Both players have the same room password.");
                Label("Folder").Text = pair.Output;
                Label("Transfer").Text = T("手机：把 Phone.zip 私发给队友。备份后解压到游戏目录，用盖世游戏启动 ds3sc_launcher.exe。",
                    "Android: Send Phone.zip privately. Back up the phone game, extract beside DarkSoulsIII.exe and select ds3sc_launcher.exe in GameHub.");
                Btn("ShowZip").Content = T("定位 Phone.zip", "Show Phone.zip");
                Btn("ShowZip").IsEnabled = File.Exists(Path.Combine(pair.Output,"Phone.zip"));
                Btn("Verify").Content = T("检查手机包和配置", "Check files");
                Label("Start").Text = gameCopied ?
                    T("电脑：登录 Steam，在 PC\\Game 中运行 ds3sc_launcher.exe。", "PC: Sign in to Steam and run ds3sc_launcher.exe in PC\\Game.") :
                    T("电脑：首次安装时把 PC\\Game 里的内容复制到独立游戏副本。登录 Steam，运行副本里的 ds3sc_launcher.exe。",
                    "PC: On first use, copy the contents of PC\\Game to a separate game copy. Sign in to Steam and run ds3sc_launcher.exe there.");
                Btn("ShowPC").Content = T("打开电脑目录", "Open PC folder");
                if (returning) CheckFiles();
                else Info(T("手机先用结晶吊坠，电脑再用石质吊坠。", "Use the Crystalline Pendant on Android, then the Stone Pendant on PC.") +
                    (!pair.Chinese && !en ? "  本包的无缝道具使用英文。" : ""), false);
                return;
            }
            Label("ModLabel").Text = T("无缝联机 0.1.1", "Seamless Co-op 0.1.1");
            Btn("Nexus").Content = T("在 Nexus Mods 下载", "Get the mod on Nexus Mods");
            Box("Archive").Text = mod == "" ? T("拖入无缝联机原始 ZIP", "Drop the original mod ZIP here") : Path.GetFileName(mod);
            Box("Archive").ToolTip = mod == "" ? null : mod;
            Btn("PickMod").Content = T("选择 ZIP…", "Select ZIP…");
            Label("GameLabel").Text = T("复制电脑游戏（可选）", "Copy the PC game (optional)");
            Btn("PickGame").Content = T("选择游戏…", "Select game…");
            Btn("ClearGame").Content = T("清除", "Clear");
            Btn("ClearGame").Visibility = game == "" ? Visibility.Collapsed : Visibility.Visible;
            Btn("UseSteam").Content = T("使用检测到的游戏", "Use detected game");
            Btn("UseSteam").ToolTip = steamGame;
            Btn("UseSteam").Visibility = steamGame != "" && game == "" ? Visibility.Visible : Visibility.Collapsed;
            Box("Game").Text = game == "" ? T("已有游戏副本就留空", "Leave blank if you already have a separate copy") : game;
            Box("Game").ToolTip = game == "" ? null : game;
            if (game.Length > 58)
                Box("Game").Text = Path.GetPathRoot(game) + @"…\" + Path.GetFileName(Path.GetDirectoryName(game)) + @"\" + Path.GetFileName(game);
            Label("GameHint").Text = game.Length == 0 && steamGame.Length != 0 ?
                T("已在 " + Path.GetPathRoot(steamGame) + " 找到游戏。选用后会创建独立副本，请预留 28 GB。",
                  "Found the game on " + Path.GetPathRoot(steamGame) + ". Allow 28 GB if you choose to copy it.") :
                T("选中 DarkSoulsIII.exe 后会复制并校验游戏，请预留 28 GB。", "Allow 28 GB to copy and verify the game if you select DarkSoulsIII.exe.");
            Label("PCLabel").Text = T("电脑 IPv4", "PC IPv4");
            Label("PhoneLabel").Text = T("手机 IPv4", "Phone IPv4");
            UpdateDetected();
            Flag("Online").Content = T("从 GitHub 和 GitLab 下载缺少的组件（约 20 MB）", "Download missing files from GitHub and GitLab (about 20 MB)");
            Btn("Offline").Content = T("打开离线目录", "Open parts");
            Flag("Dlc").Content = T("双方都拥有并安装了两部 DLC", "Both players own and have installed both DLCs");
            Info(previous == null ? T("工具会在当前目录新建 Pair-日期-时间 文件夹。", "The new pair goes next to this app.") :
                T("新配对会使用新身份和密码。已有角色请返回原配对。", "A new pair creates new identities and a new password."), false);
        }

        async Task Run()
        {
            if (done) { View.Close(); return; }
            if (running != null) { running.Cancel(); return; }
            if (mod == "" && !Directory.Exists(Path.Combine(root, "parts")))
            {
                Info(T("先选择无缝联机 0.1.1 的 ZIP。", "Choose the Seamless Co-op 0.1.1 ZIP."), true);
                Btn("PickMod").Focus();
                return;
            }
            string pc = Box("PC").Text.Trim(), mobile = Box("Phone").Text.Trim();
            if (!Pair.IsPrivate(pc) || !Pair.IsPrivate(mobile) || pc == mobile)
            {
                Info(T("请填两个不同的内网 IPv4 地址，不要带端口。", "Enter two different private IPv4 addresses without ports."), true);
                Box(Pair.IsPrivate(pc) ? "Phone" : "PC").Focus();
                return;
            }
            bool mixed = Pair.Mixed(pc, mobile);
            if (mixed && MessageBox.Show(View, T("你填了两种地址。只有两端已配置跨网段路由时才能互通。仍要使用当前地址吗？",
                "The addresses use different network ranges. Have you configured a route between them?"),
                View.Title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            if (previous != null && MessageBox.Show(View, T("新配对会分配新身份和密码。已有角色请继续用上次的目录。仍要新建吗？",
                "A new pair gets new identities and a new password. Keep using the previous folder for existing characters. Create a new pair?"),
                View.Title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            running = new CancellationTokenSource();
            Btn("Make").Content = T("取消", "Cancel");
            Btn("Make").IsDefault = false;
            ((FrameworkElement)View.FindName("Setup")).IsEnabled = false;
            Btn("Language").IsEnabled = Btn("Recent").IsEnabled = false;
            pair = new Pair { Phone = mobile, Pc = pc, AllowMixedNetwork = mixed,
                Mod = mod, GameExe = game, Root = root,
                Output = Path.Combine(root, "Pair-" + DateTime.Now.ToString("yyyyMMdd-HHmmss")),
                Expansions = Flag("Dlc").IsChecked == true, Online = Flag("Online").IsChecked == true,
                English = en, Cancel = running.Token,
                Progress = msg => View.Dispatcher.Invoke(new Action(() => Info(msg, false))) };
            string error = null;
            try { await Task.Run(() => pair.Create()); done = true; previous = null; }
            catch (OperationCanceledException) { error = T("已取消。", "Cancelled."); }
            catch (Exception ex) { error = ex.Message; }
            finally
            {
                running.Dispose(); running = null;
                ((FrameworkElement)View.FindName("Setup")).IsEnabled = true;
                Btn("Language").IsEnabled = Btn("Recent").IsEnabled = true;
                Btn("Make").IsDefault = true;
                Render();
                if (error != null) Info(error, true);
            }
        }
    }
}
