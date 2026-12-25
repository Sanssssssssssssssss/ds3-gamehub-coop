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
[assembly: System.Reflection.AssemblyVersion("0.2.0.0")]

namespace GameHubCoop
{
    public sealed class App
    {
        const string Site = "https://sanssssssssssssssss.github.io/ds3-gamehub-coop/";
        const string Nexus = "https://www.nexusmods.com/darksouls3/mods/1895?tab=files";
        readonly string root = Path.GetDirectoryName(typeof(App).Assembly.Location);
        string mod = "", game = "", previous, detected = "";
        bool en, done;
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
                    var ips = NetworkInterface.GetAllNetworkInterfaces()
                        .Where(n => n.OperationalStatus == OperationalStatus.Up)
                        .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                        .Where(u => u.Address.AddressFamily == AddressFamily.InterNetwork)
                        .Select(u => u.Address.ToString()).Where(Pair.IsPrivate).Distinct().ToList();
                    var tail = ips.Where(ip => ip.StartsWith("100.")).ToArray();
                    if (tail.Length == 1) detected = tail[0];
                    else if (ips.Count == 1) detected = ips[0];
                    Box("PC").Text = detected;
                }
                catch (NetworkInformationException) {}
                previous = Directory.GetDirectories(root, "Pair-*")
                    .Where(p => File.Exists(Path.Combine(p, "Phone.zip")) || Directory.Exists(Path.Combine(p, "Phone", "Game")))
                    .OrderByDescending(Directory.GetCreationTimeUtc).FirstOrDefault();
            }
            Box("PC").TextChanged += delegate { UpdateDetected(); };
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
            Btn("Recent").Click += delegate { if (previous != null) Open(previous); };
            Btn("PickMod").Click += delegate { Choose(true); };
            Btn("PickGame").Click += delegate { Choose(false); };
            Btn("ClearGame").Click += delegate { game = ""; Render(); };
            Btn("Make").Click += async delegate { await Run(); };
            Btn("ShowZip").Click += delegate
            {
                try { Process.Start("explorer.exe", "/select,\"" + Path.Combine(pair.Output, "Phone.zip") + "\""); }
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
                else Info(T("请拖入一个无缝联机 ZIP。", "Drop one Seamless Co-op ZIP."), true);
                e.Handled = true;
            };
            View.Closing += (sender, e) => { if (running != null) { e.Cancel = true; running.Cancel(); } };
            Render();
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
            Label("Status").Foreground = error ? new SolidColorBrush(Color.FromRgb(255, 170, 143)) :
                (Brush)View.Resources["Muted"];
        }

        void Render()
        {
            Btn("Language").Content = T("English", "简体中文");
            Btn("Help").Content = T("安装指南 ↗", "Setup guide ↗");
            Btn("Recent").Visibility = previous == null || done ? Visibility.Collapsed : Visibility.Visible;
            Btn("Recent").Content = T("打开上次配对", "Previous pair");
            Btn("Make").Content = done ? T("完成", "Done") : T("生成联机包", "Create pair");
            if (done)
            {
                ((FrameworkElement)View.FindName("Done")).Visibility = Visibility.Visible;
                ((FrameworkElement)View.FindName("Setup")).Visibility = Visibility.Collapsed;
                Label("Ready").Text = T("已生成联机包", "Your pair is ready");
                Label("Folder").Text = pair.Output;
                Label("Transfer").Text = T("手机开房   /   把 Phone.zip 发给队友。备份后解压到手机的游戏目录，在盖世游戏里选择 ds3sc_launcher.exe。", "Phone hosts   /   Share only Phone.zip. Back up the game, extract beside DarkSoulsIII.exe and select ds3sc_launcher.exe in GameHub.");
                Btn("ShowZip").Content = T("定位 Phone.zip", "Show Phone.zip");
                Label("Start").Text = String.IsNullOrEmpty(game) ?
                    T("电脑加入   /   把 PC\\Game 里的内容复制到独立游戏副本。登录 Steam，运行副本里的 ds3sc_launcher.exe。", "PC joins   /   Copy the contents of PC\\Game into a separate game copy. Sign in to Steam and run ds3sc_launcher.exe there.") :
                    T("电脑加入   /   登录 Steam，打开 PC\\Game，运行 ds3sc_launcher.exe。下次继续使用这个入口。", "PC joins   /   Sign in to Steam, then run ds3sc_launcher.exe in PC\\Game. Use the same launcher next time.");
                Btn("ShowPC").Content = T("打开电脑目录", "Open PC folder");
                Info(T("请保留此目录。两端看到无缝版本号后，手机用紫色吊坠，电脑用灰色吊坠。",
                    "Keep this folder. Once both titles show the mod version, use purple on Android and grey on PC.") +
                    (!pair.Chinese && !en ? "  本包使用英文 Mod 文本。" : ""), false);
                return;
            }
            Label("ModLabel").Text = T("无缝联机  0.1.1", "Seamless Co-op  0.1.1");
            Btn("Nexus").Content = T("从 Nexus Mods 下载 ↗", "Get the mod on Nexus Mods ↗");
            Box("Archive").Text = mod == "" ? T("拖入原始 ZIP，无需解压", "Drop the original ZIP here") : Path.GetFileName(mod);
            Box("Archive").ToolTip = mod == "" ? null : mod;
            Btn("PickMod").Content = T("选择 ZIP", "Select ZIP");
            Label("GameLabel").Text = T("电脑游戏   ·   可选", "PC game   ·   Optional");
            Btn("PickGame").Content = T("选择游戏", "Select game");
            Btn("ClearGame").Content = T("清除", "Clear");
            Btn("ClearGame").Visibility = game == "" ? Visibility.Hidden : Visibility.Visible;
            Box("Game").Text = game == "" ? T("留空只生成配置和 Mod 文件", "Leave blank for mod files and settings only") : game;
            Box("Game").ToolTip = game == "" ? null : game;
            Label("GameHint").Text = T("选择 DarkSoulsIII.exe 后，在工具旁新建游戏副本，约需 25 GB。", "Select DarkSoulsIII.exe to make a separate game copy next to this tool (about 25 GB).");
            Label("PCLabel").Text = T("电脑 IPv4", "PC IPv4");
            Label("PhoneLabel").Text = T("手机 IPv4", "Phone IPv4");
            UpdateDetected();
            Label("NetworkHint").Text = T("异地用两端的 Tailscale 地址。同一局域网用各自的内网地址。", "Use both Tailscale addresses for remote play, or both LAN addresses on the same network.");
            Flag("Online").Content = T("从 GitHub 和 GitLab 补齐缺少的组件（约 20 MB）", "Get missing components from GitHub and GitLab (about 20 MB)");
            Btn("Offline").Content = T("打开离线目录", "Open parts");
            Flag("Dlc").Content = T("双方都拥有并已安装两部 DLC", "Both players own and have installed both DLCs");
            Info(previous == null ? T("生成位置为工具所在目录。手机和电脑将使用独立的联机存档。",
                "Files go next to this tool. Each player gets a separate co-op save.") :
                T("已有配对。继续之前的角色请打开上次配对。", "Existing pair found. Reuse it to keep your characters."), false);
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
            if (previous != null && MessageBox.Show(View, T("新配对会分配新身份和密码。已有角色请继续用上次的目录。仍要新建吗？",
                "A new pair gets new identities and a new password. Keep using the previous folder for existing characters. Create a new pair?"),
                View.Title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            running = new CancellationTokenSource();
            Btn("Make").Content = T("取消", "Cancel");
            Btn("Make").IsDefault = false;
            ((FrameworkElement)View.FindName("Setup")).IsEnabled = false;
            Btn("Language").IsEnabled = false;
            pair = new Pair { Phone = Box("Phone").Text.Trim(), Pc = Box("PC").Text.Trim(),
                Mod = mod, GameExe = game, Root = root,
                Output = Path.Combine(root, "Pair-" + DateTime.Now.ToString("yyyyMMdd-HHmmss")),
                Expansions = Flag("Dlc").IsChecked == true, Online = Flag("Online").IsChecked == true,
                English = en, Cancel = running.Token,
                Progress = msg => View.Dispatcher.Invoke(new Action(() => Info(msg, false))) };
            string error = null;
            try { await Task.Run(() => pair.Create()); done = true; }
            catch (OperationCanceledException) { error = T("已取消。", "Cancelled."); }
            catch (Exception ex) { error = ex.Message; }
            finally
            {
                running.Dispose(); running = null;
                ((FrameworkElement)View.FindName("Setup")).IsEnabled = true;
                Btn("Language").IsEnabled = true;
                Btn("Make").IsDefault = true;
                Render();
                if (error != null) Info(error, true);
            }
        }
    }
}
