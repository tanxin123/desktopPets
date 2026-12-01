using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Threading;

namespace Spider;

public partial class App : Application
{
    readonly AppSettings _settings = AppSettings.Load();

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    MainWindow? MainWin() =>
        (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow as MainWindow;

    // ───────── 多只宠物：主窗口之外，每只额外的宠物各开一个透明窗口 ─────────
    readonly Dictionary<string, MainWindow> _extras = new();

    IEnumerable<MainWindow> Wins()
    {
        var m = MainWin();
        if (m != null) yield return m;
        foreach (var w in _extras.Values) yield return w;
    }

    // 把当前配置应用到一个宠物窗口（退出快捷键只对主窗口有意义，这里不设）
    void Configure(MainWindow w, string pet)
    {
        w.SetPet(pet);
        w.SetSize(_settings.Size);
        w.SetSpeed(_settings.Speed);
        w.SetMonitor(_settings.Monitor);
        w.SetFeeding(_settings.FeedingEnabled);
        w.SetAutoHide(_settings.AutoHideFullscreen);
        w.SetFollow(_settings.FollowMouse);
        w.SetPlay(_settings.PlayMode);
        w.SetCpuReact(_settings.CpuReact);
        w.SetSkin(_settings.Skin);
    }

    // 让额外宠物窗口与配置里的 ExtraPets 一致：多的关掉，缺的新开
    void SyncExtras()
    {
        foreach (var k in _extras.Keys.ToList())
            if (!_settings.ExtraPets.Contains(k)) { _extras[k].Close(); _extras.Remove(k); }
        foreach (var p in _settings.ExtraPets)
        {
            if (_extras.ContainsKey(p)) continue;
            var w = new MainWindow { IsPrimary = false };
            Configure(w, p);
            w.Show();
            _extras[p] = w;
        }
    }

    void OnToggleExtra(object? sender, EventArgs e)
    {
        string k = KeyOf(sender);
        if (!_settings.ExtraPets.Remove(k))
        {
            if (_settings.ExtraPets.Count >= 4)
            {
                Notice("同时出现的宠物", "最多同时再多出现 4 只，请先取消一只。");
                Commit();
                return;
            }
            _settings.ExtraPets.Add(k);
        }
        SyncExtras();
        Commit();
    }

    // 取菜单项 CommandParameter 里冒号后面的键值，例如 "size:small" -> "small"
    static string KeyOf(object? sender)
    {
        var p = (sender as NativeMenuItem)?.CommandParameter as string ?? "";
        int i = p.IndexOf(':');
        return i < 0 ? p : p[(i + 1)..];
    }

    // 保存配置并刷新菜单勾选
    void Commit()
    {
        _settings.Save();
        RefreshMenu();
    }

    // ───────── 选宠物 ─────────
    void OnPickSpider(object? sender, EventArgs e) => PickPet("spider");
    void OnPickRoach(object? sender, EventArgs e) => PickPet("roach");
    void OnPickBeetle(object? sender, EventArgs e) => PickPet("beetle");
    void OnPickAnt(object? sender, EventArgs e) => PickPet("ant");
    void OnPickCentipede(object? sender, EventArgs e) => PickPet("centipede");
    void OnPickLadybug(object? sender, EventArgs e) => PickPet("ladybug");
    void OnPickCricket(object? sender, EventArgs e) => PickPet("cricket");
    void OnPickCustom(object? sender, EventArgs e) => PickPet("custom");

    void PickPet(string pet)
    {
        MainWin()?.SetPet(pet);
        _settings.Pet = pet;
        UpdateTrayIcon();
        Commit();
    }

    // 托盘图标跟着宠物走；图标文件缺失就保持原样
    void UpdateTrayIcon()
    {
        try
        {
            var tray = TrayIcon.GetIcons(this)?.FirstOrDefault();
            if (tray == null) return;
            using var s = AssetLoader.Open(new Uri($"avares://DesktopPet/Assets/{_settings.Pet}.png"));
            tray.Icon = new WindowIcon(s);
        }
        catch { }
    }

    // ───────── 大小 / 速度 / 活动范围 / 退出快捷键 ─────────
    void OnPickSize(object? sender, EventArgs e)
    {
        _settings.Size = KeyOf(sender) switch { "small" => "small", "large" => "large", _ => "medium" };
        foreach (var w in Wins()) w.SetSize(_settings.Size);
        Commit();
    }

    void OnPickSpeed(object? sender, EventArgs e)
    {
        _settings.Speed = KeyOf(sender) switch { "slow" => "slow", "fast" => "fast", _ => "normal" };
        foreach (var w in Wins()) w.SetSpeed(_settings.Speed);
        Commit();
    }

    void OnPickMonitor(object? sender, EventArgs e)
    {
        _settings.Monitor = int.TryParse(KeyOf(sender), out int n) && n >= 0 ? n : 0;
        foreach (var w in Wins()) w.SetMonitor(_settings.Monitor);
        Commit();
    }

    void OnPickHotkey(object? sender, EventArgs e)
    {
        string h = KeyOf(sender);
        if (h.Length == 0) return;
        _settings.ExitHotkey = h;
        MainWin()?.SetHotkey(h);
        Commit();
    }

    // ───────── 开关 ─────────
    void OnToggleFeeding(object? sender, EventArgs e)
    {
        // 以配置为准取反，不依赖菜单项自身的勾选状态
        _settings.FeedingEnabled = !_settings.FeedingEnabled;
        foreach (var w in Wins()) w.SetFeeding(_settings.FeedingEnabled);
        Commit();
    }

    void OnToggleFollow(object? sender, EventArgs e)
    {
        _settings.FollowMouse = !_settings.FollowMouse;
        foreach (var w in Wins()) w.SetFollow(_settings.FollowMouse);
        Commit();
    }

    void OnTogglePlay(object? sender, EventArgs e)
    {
        _settings.PlayMode = !_settings.PlayMode;
        foreach (var w in Wins()) w.SetPlay(_settings.PlayMode);
        Commit();
    }

    void OnToggleAutoStart(object? sender, EventArgs e)
    {
        bool want = !_settings.AutoStart;
        if (AutoStart.Set(want)) _settings.AutoStart = want;   // 注册计划任务失败就保持原状态，菜单勾选会弹回去
        Commit();
    }

    void OnToggleAutoHide(object? sender, EventArgs e)
    {
        _settings.AutoHideFullscreen = !_settings.AutoHideFullscreen;
        foreach (var w in Wins()) w.SetAutoHide(_settings.AutoHideFullscreen);
        Commit();
    }

    // 当前实际的显示器数量；窗口还没打开时按 1 块算
    int MonitorCount() => Math.Max(1, MainWin()?.Screens?.All.Count ?? 1);

    // 按当前配置刷新托盘菜单的勾选状态（子菜单递归处理）
    void RefreshMenu()
    {
        var menu = TrayIcon.GetIcons(this)?.FirstOrDefault()?.Menu;
        if (menu == null) return;
        RebuildMonitorMenu(menu);
        Apply(menu);
    }

    // “活动范围”子菜单：所有显示器 + 每块实际存在的显示器。数量没变就不动，变了才重建
    void RebuildMonitorMenu(NativeMenu root)
    {
        foreach (var parent in root.Items.OfType<NativeMenuItem>())
        {
            var sub = parent.Menu;
            if (sub == null) continue;
            var first = sub.Items.OfType<NativeMenuItem>().FirstOrDefault();
            if (first?.CommandParameter as string != "mon:0") continue;
            int want = MonitorCount() + 1;
            if (sub.Items.Count == want) return;
            sub.Items.Clear();
            void Add(string header, int n)
            {
                var mi = new NativeMenuItem { Header = header, CommandParameter = $"mon:{n}", ToggleType = NativeMenuItemToggleType.Radio };
                mi.Click += OnPickMonitor;
                sub.Items.Add(mi);
            }
            Add("所有显示器", 0);
            for (int i = 1; i < want; i++) Add($"显示器 {i}", i);
            return;
        }
    }

    readonly Dictionary<NativeMenuItem, string> _menuZh = new();

    void OnPickSkin(object? sender, EventArgs e)
    {
        _settings.Skin = KeyOf(sender);
        foreach (var w in Wins()) w.SetSkin(_settings.Skin);
        Commit();
    }

    void OnPickLang(object? sender, EventArgs e)
    {
        _settings.Language = KeyOf(sender) == "en" ? "en" : "zh";
        Loc.En = _settings.Language == "en";
        Commit();   // 保存并刷新菜单，菜单文字立刻切换
    }

    void Apply(NativeMenu menu)
    {
        foreach (var item in menu.Items.OfType<NativeMenuItem>())
        {
            // 菜单项的中文原文只记一次，之后每次刷新都按当前语言重新翻译
            if (item.Header is string hs)
            {
                if (!_menuZh.TryGetValue(item, out var orig)) _menuZh[item] = orig = hs;
                item.Header = Loc.T(orig);
            }
            // 按 CommandParameter 的键值匹配，不依赖显示的中文标题
            switch (item.CommandParameter as string)
            {
                case "pet:spider": item.IsChecked = _settings.Pet == "spider"; break;
                case "pet:roach": item.IsChecked = _settings.Pet == "roach"; break;
                case "pet:beetle": item.IsChecked = _settings.Pet == "beetle"; break;
                case "pet:ant": item.IsChecked = _settings.Pet == "ant"; break;
                case "pet:centipede": item.IsChecked = _settings.Pet == "centipede"; break;
                case "pet:ladybug": item.IsChecked = _settings.Pet == "ladybug"; break;
                case "pet:cricket": item.IsChecked = _settings.Pet == "cricket"; break;
                case "pet:custom": item.IsChecked = _settings.Pet == "custom"; break;
                case "size:small": item.IsChecked = _settings.Size == "small"; break;
                case "size:medium": item.IsChecked = _settings.Size == "medium"; break;
                case "size:large": item.IsChecked = _settings.Size == "large"; break;
                case "speed:slow": item.IsChecked = _settings.Speed == "slow"; break;
                case "speed:normal": item.IsChecked = _settings.Speed == "normal"; break;
                case "speed:fast": item.IsChecked = _settings.Speed == "fast"; break;
                case string k when k.StartsWith("mon:"):
                    item.IsChecked = int.TryParse(k[4..], out int mi) && _settings.Monitor == mi;
                    break;
                case "opt:feeding": item.IsChecked = _settings.FeedingEnabled; break;
                case "opt:hide": item.IsChecked = _settings.AutoHideFullscreen; break;
                case "opt:follow": item.IsChecked = _settings.FollowMouse; break;
                case "opt:play": item.IsChecked = _settings.PlayMode; break;
                case "opt:autostart": item.IsChecked = _settings.AutoStart; break;
                case "opt:autoupdate": item.IsChecked = _settings.AutoCheckUpdate; break;
                case "opt:sound": item.IsChecked = _settings.SoundEnabled; break;
                case "opt:cpu": item.IsChecked = _settings.CpuReact; break;
                case string k when k.StartsWith("skin:"):
                    item.IsChecked = k[5..] == _settings.Skin;
                    break;
                case "lang:zh": item.IsChecked = _settings.Language == "zh"; break;
                case "lang:en": item.IsChecked = _settings.Language == "en"; break;
                case string k when k.StartsWith("extra:"):
                    item.IsChecked = _settings.ExtraPets.Contains(k[6..]);
                    break;
                case string k when k.StartsWith("hk:"):
                    item.IsChecked = string.Equals(k[3..], _settings.ExitHotkey, StringComparison.OrdinalIgnoreCase);
                    break;
            }
            if (item.Menu != null) Apply(item.Menu);
        }
    }

    // ───────── 检查更新 ─────────
    void OnToggleAutoUpdate(object? sender, EventArgs e)
    {
        _settings.AutoCheckUpdate = !_settings.AutoCheckUpdate;
        Commit();
    }

    async void OnCheckUpdate(object? sender, EventArgs e) => await CheckUpdate(true);

    async Task DelayedCheck()
    {
        await Task.Delay(8000);   // 启动后稍等一会儿再查，不拖慢启动
        await CheckUpdate(false);
    }

    static void Notice(string title, string msg) => new NoticeWindow(title, msg, ("确定", null)).Show();

    // manual = true：用户手动点的，无论结果如何都给反馈；false：启动时自动查，只在有新版本且没被忽略时才提示
    async Task CheckUpdate(bool manual)
    {
        var r = await UpdateChecker.CheckAsync();   // await 之后回到 UI 线程，可以直接开窗口
        if (r == null)
        {
            if (manual) Notice("检查更新", "无法连接到 GitHub，请检查网络后再试。");
            return;
        }
        var (latest, tag, url) = r.Value;
        var cur = UpdateChecker.Current;
        if (latest <= cur)
        {
            if (manual) Notice("检查更新", Loc.F("已是最新版本（v{0}）。", $"{cur.Major}.{cur.Minor}.{cur.Build}"));
            return;
        }
        if (!manual && _settings.IgnoredVersion == tag) return;
        new NoticeWindow("发现新版本", Loc.F("桌面宠物有新版本 {0}，当前是 v{1}。", tag, $"{cur.Major}.{cur.Minor}.{cur.Build}"),
            ("立即更新", () => _ = SelfUpdate(tag)),
            ("前往下载", () => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true })),
            ("忽略此版本", () => { _settings.IgnoredVersion = tag; _settings.Save(); }),
            ("稍后", null)).Show();
    }

    // 下载新版本 exe，成功后让用户确认重启；失败就提示去网页下载
    async Task SelfUpdate(string tag)
    {
        if (!UpdateChecker.CanSelfUpdate) { Notice("立即更新", "当前运行的文件不是 DesktopPet.exe，不支持应用内更新，请点“前往下载”。"); return; }
        Notice("立即更新", "正在后台下载新版本，完成后会再提示你。");
        string? file = await UpdateChecker.DownloadAsync(tag);
        if (file == null) { Notice("立即更新", "下载失败或文件校验未通过，请点“前往下载”从网页更新。"); return; }
        new NoticeWindow("立即更新", "新版本已下载。点“重启并更新”后程序会退出，替换文件并自动重新启动。",
            ("重启并更新", () => RestartWithUpdate(file)),
            ("稍后", null)).Show();
    }

    // 启动一个隐藏的批处理：等本进程退出 → 用新文件覆盖旧 exe（失败重试）→ 重新启动 → 删除自己；本进程随后退出
    void RestartWithUpdate(string newFile)
    {
        try
        {
            string target = Environment.ProcessPath!;
            string bat = Path.Combine(Path.GetTempPath(), "desktoppet_update.bat");
            string script =
                "@echo off\r\n" +
                "set n=0\r\n" +
                ":wait\r\n" +
                $"tasklist /FI \"PID eq {Environment.ProcessId}\" 2>nul | find \"{Environment.ProcessId}\" >nul && (ping -n 2 127.0.0.1 >nul & goto wait)\r\n" +
                ":move\r\n" +
                $"move /Y \"{newFile}\" \"{target}\" >nul 2>&1 && goto start\r\n" +
                "set /a n+=1\r\n" +
                "if %n% GEQ 15 exit /b 1\r\n" +
                "ping -n 2 127.0.0.1 >nul\r\n" +
                "goto move\r\n" +
                ":start\r\n" +
                $"start \"\" \"{target}\"\r\n" +
                "del \"%~f0\"\r\n";
            File.WriteAllText(bat, script, System.Text.Encoding.Default);
            Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"{bat}\"") { CreateNoWindow = true, UseShellExecute = false });
            (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
        }
        catch (Exception ex) { Notice("立即更新", Loc.T("启动更新失败：") + ex.Message); }
    }

    void OnToggleSound(object? sender, EventArgs e)
    {
        _settings.SoundEnabled = !_settings.SoundEnabled;
        SoundFx.Enabled = _settings.SoundEnabled;
        Commit();
    }

    void OnToggleCpu(object? sender, EventArgs e)
    {
        _settings.CpuReact = !_settings.CpuReact;
        foreach (var w in Wins()) w.SetCpuReact(_settings.CpuReact);
        Commit();
    }

    // ───────── 定时提醒 ─────────
    CancellationTokenSource? _remindCts;

    // 菜单标题形如“25 分钟后提醒”，取空格前的数字作为分钟数；重新设置会取消上一个提醒
    async void OnPickRemind(object? sender, EventArgs e)
    {
        if (!int.TryParse(KeyOf(sender), out int min) || min <= 0) return;
        _remindCts?.Cancel();
        var cts = _remindCts = new CancellationTokenSource();
        Notice("定时提醒", Loc.F("已设置，{0} 分钟后提醒你。", min));
        try { await Task.Delay(TimeSpan.FromMinutes(min), cts.Token); }
        catch (TaskCanceledException) { return; }
        if (_remindCts == cts) _remindCts = null;
        MainWin()?.GoToCursor();
        new NoticeWindow("定时提醒", Loc.F("{0} 分钟到了。", min), ("知道了", null)).Show();
    }

    void OnCancelRemind(object? sender, EventArgs e)
    {
        bool had = _remindCts != null;
        _remindCts?.Cancel();
        _remindCts = null;
        Notice("定时提醒", had ? "已取消提醒。" : "当前没有待提醒的事项。");
    }

    // ───────── 配置导入 / 导出 ─────────
    static string DataDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopPet");
    static string BackupPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "桌面宠物配置备份.zip");
    static readonly string[] BackupFiles = { "settings.json", "custom.json", "custom.png" };

    // 把配置文件和自定义宠物的图片打成桌面上的 zip；已有同名备份会被覆盖
    void OnExportConfig(object? sender, EventArgs e)
    {
        try
        {
            _settings.Save();
            if (File.Exists(BackupPath)) File.Delete(BackupPath);
            int n = 0;
            using (var zip = ZipFile.Open(BackupPath, ZipArchiveMode.Create))
                foreach (var f in BackupFiles)
                {
                    string p = Path.Combine(DataDir, f);
                    if (!File.Exists(p)) continue;
                    zip.CreateEntryFromFile(p, f);
                    n++;
                }
            Notice("导出配置", Loc.F("已导出 {0} 个文件到桌面：桌面宠物配置备份.zip", n));
        }
        catch (Exception ex) { Notice("导出配置", Loc.T("导出失败：") + ex.Message); }
    }

    // 从桌面的备份 zip 恢复，只认白名单里的三个文件名；导入后退出，由用户重新启动
    void OnImportConfig(object? sender, EventArgs e)
    {
        if (!File.Exists(BackupPath)) { Notice("导入配置", "桌面上没有找到“桌面宠物配置备份.zip”。"); return; }
        try
        {
            int n = 0;
            Directory.CreateDirectory(DataDir);
            using (var zip = ZipFile.OpenRead(BackupPath))
                foreach (var f in BackupFiles)
                {
                    var entry = zip.GetEntry(f);
                    if (entry == null) continue;
                    entry.ExtractToFile(Path.Combine(DataDir, f), true);
                    n++;
                }
            if (n == 0) { Notice("导入配置", "备份里没有可用的配置文件。"); return; }
            new NoticeWindow("导入配置", Loc.F("已导入 {0} 个文件。程序现在退出，请重新启动让配置生效。", n),
                ("退出", () => (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown())).Show();
        }
        catch (Exception ex) { Notice("导入配置", Loc.T("导入失败：") + ex.Message); }
    }

    // ───────── 设置窗口 ─────────
    SettingsWindow? _settingsWin;

    void OnOpenSettings(object? sender, EventArgs e)
    {
        if (_settingsWin != null) { _settingsWin.Activate(); return; }   // 已经打开就只置前，不重复开
        _settingsWin = new SettingsWindow(_settings, OnSettingChanged, MonitorCount());
        _settingsWin.Closed += (_, _) => _settingsWin = null;
        _settingsWin.Show();
    }

    // 设置窗口已经改好了 _settings，这里只负责应用到宠物，再保存并刷新托盘菜单勾选
    void OnSettingChanged(string key)
    {
        var w = MainWin();
        switch (key)
        {
            case "pet": w?.SetPet(_settings.Pet); UpdateTrayIcon(); break;
            case "size": foreach (var x in Wins()) x.SetSize(_settings.Size); break;
            case "speed": foreach (var x in Wins()) x.SetSpeed(_settings.Speed); break;
            case "monitor": foreach (var x in Wins()) x.SetMonitor(_settings.Monitor); break;
            case "hotkey":
                if (w != null && !w.SetHotkey(_settings.ExitHotkey))
                {
                    _settings.ExitHotkey = "Ctrl+Shift+Q";
                    Notice("退出快捷键", "格式不对，已恢复为 Ctrl+Shift+Q。格式例如 Ctrl+Alt+Q、Ctrl+Shift+F12：至少一个修饰键（Ctrl / Shift / Alt）加一个字母键或 F1~F12。");
                }
                break;
            case "feeding": foreach (var x in Wins()) x.SetFeeding(_settings.FeedingEnabled); break;
            case "hide": foreach (var x in Wins()) x.SetAutoHide(_settings.AutoHideFullscreen); break;
            case "follow": foreach (var x in Wins()) x.SetFollow(_settings.FollowMouse); break;
            case "play": foreach (var x in Wins()) x.SetPlay(_settings.PlayMode); break;
            case "sound": SoundFx.Enabled = _settings.SoundEnabled; break;
            case "cpu": foreach (var x in Wins()) x.SetCpuReact(_settings.CpuReact); break;
            case "skin": foreach (var x in Wins()) x.SetSkin(_settings.Skin); break;
            case "autostart":
                if (!AutoStart.Set(_settings.AutoStart)) _settings.AutoStart = AutoStart.Exists();   // 注册失败就以系统里的实际状态为准
                break;
        }
        Commit();
    }

    void OnExitClick(object? sender, EventArgs e)
    {
        (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var win = new MainWindow();
            win.SetPet(_settings.Pet);                       // 恢复上次选择的宠物
            win.SetSize(_settings.Size);
            win.SetSpeed(_settings.Speed);
            win.SetMonitor(_settings.Monitor);
            win.SetHotkey(_settings.ExitHotkey);
            win.SetFeeding(_settings.FeedingEnabled);
            win.SetAutoHide(_settings.AutoHideFullscreen);
            win.SetFollow(_settings.FollowMouse);
            win.SetPlay(_settings.PlayMode);
            SoundFx.Enabled = _settings.SoundEnabled;
            win.SetCpuReact(_settings.CpuReact);
            win.SetSkin(_settings.Skin);
            Loc.En = _settings.Language == "en";
            _settings.AutoStart = AutoStart.Exists();        // 开机自启以系统里计划任务的实际状态为准
            desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;   // 主窗口关闭就整体退出，不等额外宠物窗口
            desktop.MainWindow = win;
            // 窗口打开后才能拿到显示器列表：刷新一次菜单，并在显示器插拔时再刷新
            win.Opened += (_, _) =>
            {
                if (win.Screens != null) win.Screens.Changed += (_, _) => RefreshMenu();
                RefreshMenu();
            };
            UpdateTrayIcon();
            RefreshMenu();
            if (_settings.AutoCheckUpdate) _ = DelayedCheck();
        }

        base.OnFrameworkInitializationCompleted();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime)
            Dispatcher.UIThread.Post(SyncExtras);   // 主窗口显示之后再开额外宠物的窗口
    }
}
