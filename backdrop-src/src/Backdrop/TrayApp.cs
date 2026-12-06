using System.Diagnostics;
using System.Drawing;
using System.Runtime;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Backdrop;

sealed class TrayApp : ApplicationContext
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string RunValue = "Backdrop";

    readonly Settings _settings = Settings.Load();
    readonly Backdrop[] _engines;
    readonly NotifyIcon _tray;
    readonly System.Windows.Forms.Timer _timer = new() { Interval = 500 };
    readonly ToolStripMenuItem _claudeItem = new("Claude");
    readonly ToolStripMenuItem _codexItem = new("Codex");
    readonly ToolStripMenuItem _t3Item = new("T3 Code");
    readonly ToolStripMenuItem _geminiItem = new("Gemini");
    readonly ToolStripMenuItem _antigravityItem = new("Antigravity");
    readonly ToolStripMenuItem _deepSeekItem = new("DeepSeek Harness");
    readonly ToolStripMenuItem _pause = new("Pause all");
    readonly ToolStripMenuItem _animate = new("Animate GIFs");
    readonly ToolStripMenuItem _sidebar = new("Wallpaper behind sidebar");
    readonly ToolStripMenuItem _rendererAuto = new("Automatic (GPU)");
    readonly ToolStripMenuItem _rendererCpu = new("CPU (compatibility)");
    readonly ToolStripMenuItem _startup = new("Start with Windows");
    readonly ToolStripMenuItem _fitCover = new("Cover");
    readonly ToolStripMenuItem _fitFill = new("Stretch");
    readonly List<(ToolStripMenuItem item, double value)> _washItems = new();
    readonly List<(ToolStripMenuItem item, double value)> _blurItems = new();
    readonly List<(ToolStripMenuItem item, double value)> _calmItems = new();
    bool _promptedForBackground;

    public TrayApp()
    {
        _engines =
        [
            new Backdrop(TargetApp.Claude, _settings),
            new Backdrop(TargetApp.Codex, _settings),
            new Backdrop(TargetApp.T3Code, _settings),
            new Backdrop(TargetApp.Gemini, _settings),
            new Backdrop(TargetApp.Antigravity, _settings),
            new Backdrop(TargetApp.DeepSeekHarness, _settings),
        ];

        var menu = new ContextMenuStrip();
        menu.Items.Add(new ToolStripMenuItem("Backdrop (Claude + Codex + Gemini + Antigravity + DeepSeek + T3)") { Enabled = false, Font = new Font(menu.Font, FontStyle.Bold) });

        _claudeItem.Click += (_, _) => Apply(s => s.EnableClaude = !s.EnableClaude);
        _codexItem.Click += (_, _) => Apply(s => s.EnableCodex = !s.EnableCodex);
        _t3Item.Click += (_, _) => Apply(s => s.EnableT3Code = !s.EnableT3Code);
        _geminiItem.Click += (_, _) => Apply(s => s.EnableGemini = !s.EnableGemini);
        _antigravityItem.Click += (_, _) => Apply(s => s.EnableAntigravity = !s.EnableAntigravity);
        _deepSeekItem.Click += (_, _) => Apply(s => s.EnableDeepSeekHarness = !s.EnableDeepSeekHarness);
        menu.Items.Add(_claudeItem);
        menu.Items.Add(_codexItem);
        menu.Items.Add(_geminiItem);
        menu.Items.Add(_antigravityItem);
        menu.Items.Add(_deepSeekItem);
        menu.Items.Add(_t3Item);

        menu.Items.Add(new ToolStripSeparator());
        var backgrounds = new ToolStripMenuItem("Background");
        backgrounds.DropDownItems.Add("Claude...", null, (_, _) => ChooseBackgroundFor(TargetApp.Claude));
        backgrounds.DropDownItems.Add("Codex...", null, (_, _) => ChooseBackgroundFor(TargetApp.Codex));
        backgrounds.DropDownItems.Add("Gemini...", null, (_, _) => ChooseBackgroundFor(TargetApp.Gemini));
        backgrounds.DropDownItems.Add("Antigravity...", null, (_, _) => ChooseBackgroundFor(TargetApp.Antigravity));
        backgrounds.DropDownItems.Add("DeepSeek Harness...", null, (_, _) => ChooseBackgroundFor(TargetApp.DeepSeekHarness));
        backgrounds.DropDownItems.Add("T3 Code...", null, (_, _) => ChooseBackgroundFor(TargetApp.T3Code));
        backgrounds.DropDownItems.Add(new ToolStripSeparator());
        backgrounds.DropDownItems.Add("Shared (fallback)...", null, (_, _) => ChooseBackground());
        backgrounds.DropDownItems.Add("Clear per-app wallpapers", null, (_, _) => Apply(s =>
        {
            s.BackgroundPathClaude = "";
            s.BackgroundPathCodex = "";
            s.BackgroundPathGemini = "";
            s.BackgroundPathAntigravity = "";
            s.BackgroundPathDeepSeekHarness = "";
            s.BackgroundPathT3Code = "";
        }));
        menu.Items.Add(backgrounds);

        var wash = new ToolStripMenuItem("Readability wash");
        foreach (var (label, v) in new[] { ("None", 0.0), ("Light", 0.35), ("Medium", 0.55), ("Strong", 0.75), ("Very strong", 0.88) })
        {
            var item = new ToolStripMenuItem(label);
            item.Click += (_, _) => Apply(s => s.Wash = v);
            wash.DropDownItems.Add(item);
            _washItems.Add((item, v));
        }
        menu.Items.Add(wash);

        var blur = new ToolStripMenuItem("Blur");
        foreach (var (label, v) in new[] { ("Off", 0.0), ("Soft", 8.0), ("Medium", 19.0), ("Heavy", 40.0) })
        {
            var item = new ToolStripMenuItem(label);
            item.Click += (_, _) => Apply(s => s.BlurPx = v);
            blur.DropDownItems.Add(item);
            _blurItems.Add((item, v));
        }
        menu.Items.Add(blur);

        var calm = new ToolStripMenuItem("Calm behind content");
        foreach (var (label, v) in new[] { ("Off", 0.0), ("Light", 0.5), ("Medium", 0.75), ("Strong", 0.9) })
        {
            var item = new ToolStripMenuItem(label);
            item.Click += (_, _) => Apply(s => s.Calm = v);
            calm.DropDownItems.Add(item);
            _calmItems.Add((item, v));
        }
        menu.Items.Add(calm);

        var fit = new ToolStripMenuItem("Fit");
        _fitCover.Click += (_, _) => Apply(s => s.Fit = "cover");
        _fitFill.Click += (_, _) => Apply(s => s.Fit = "fill");
        fit.DropDownItems.Add(_fitCover);
        fit.DropDownItems.Add(_fitFill);
        menu.Items.Add(fit);

        _animate.Click += (_, _) => Apply(s => s.Animate = !s.Animate);
        menu.Items.Add(_animate);
        _sidebar.Click += (_, _) => Apply(s => s.BlendSidebar = !s.BlendSidebar);
        menu.Items.Add(_sidebar);
        var renderer = new ToolStripMenuItem("Renderer");
        _rendererAuto.Click += (_, _) => Apply(s => s.Renderer = "auto");
        _rendererCpu.Click += (_, _) => Apply(s => s.Renderer = "cpu");
        renderer.DropDownItems.Add(_rendererAuto);
        renderer.DropDownItems.Add(_rendererCpu);
        menu.Items.Add(renderer);
        menu.Items.Add(new ToolStripSeparator());
        _pause.Click += (_, _) => Apply(s => s.Enabled = !s.Enabled);
        menu.Items.Add(_pause);
        _startup.Click += (_, _) => ToggleStartup();
        menu.Items.Add(_startup);
        menu.Items.Add("Open settings folder", null, (_, _) => Process.Start("explorer.exe", Settings.Dir));
        menu.Items.Add("Open log", null, (_, _) => OpenLog());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => ExitThread());

        _tray = new NotifyIcon { Icon = MakeIcon(), Text = "Backdrop", ContextMenuStrip = menu, Visible = true };
        _tray.DoubleClick += (_, _) => ChooseBackground();

        RefreshChecks();
        _timer.Tick += (_, _) => OnTick();
        _timer.Start();
    }

    void OnTick()
    {
        _claudeItem.Text = $"Claude: {_engines[0].Status}";
        _codexItem.Text = $"Codex: {_engines[1].Status}";
        _t3Item.Text = $"T3 Code: {_engines[2].Status}";
        _geminiItem.Text = $"Gemini: {_engines[3].Status}";
        _antigravityItem.Text = $"Antigravity: {_engines[4].Status}";
        _deepSeekItem.Text = $"DeepSeek Harness: {_engines[5].Status}";

        int active = _engines.Count(e => e.Status.StartsWith("Attached", StringComparison.Ordinal));
        string tip = $"Backdrop ({active}/{_engines.Length} active)";
        _tray.Text = tip.Length > 63 ? tip[..63] : tip;

        UpdateIdleBudget(active == 0);

        if (!_promptedForBackground && !HasAnyBackground())
        {
            _promptedForBackground = true;
            ChooseBackground();
        }
    }

    long _idleSince = -1;
    long _lastTrim;

    // With nothing attached the tray timer slows down and, once the idle state has settled,
    // the working set is handed back to Windows. The engines already poll less often and
    // release their wallpaper and capture resources, so an idle Backdrop costs almost nothing.
    void UpdateIdleBudget(bool idle)
    {
        long now = Environment.TickCount64;
        if (!idle)
        {
            _idleSince = -1;
            if (_timer.Interval != 500) _timer.Interval = 500;
            return;
        }
        if (_idleSince < 0) _idleSince = now;
        if (_timer.Interval != 2000) _timer.Interval = 2000;
        if (now - _idleSince >= 20_000 && now - _lastTrim >= 300_000)
        {
            _lastTrim = now;
            TrimIdleMemory();
        }
    }

    static void TrimIdleMemory()
    {
        try
        {
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
            using var p = Process.GetCurrentProcess();
            long before = p.WorkingSet64;
            SetProcessWorkingSetSize(p.Handle, new IntPtr(-1), new IntPtr(-1));
            p.Refresh();
            Backdrop.Log($"idle: no app attached, trimmed working set {before / 1048576} MB -> {p.WorkingSet64 / 1048576} MB");        }
        catch { }
    }

    [DllImport("kernel32.dll")]
    static extern bool SetProcessWorkingSetSize(IntPtr process, IntPtr min, IntPtr max);

    bool HasAnyBackground() =>
        new[] { _settings.BackgroundPath, _settings.BackgroundPathClaude, _settings.BackgroundPathCodex, _settings.BackgroundPathGemini, _settings.BackgroundPathAntigravity, _settings.BackgroundPathDeepSeekHarness, _settings.BackgroundPathT3Code }
            .Any(p => !string.IsNullOrEmpty(p) && File.Exists(p));

    void ChooseBackgroundFor(TargetApp app)
    {
        string current = _settings.BackgroundPathFor(app);
        using var dlg = new OpenFileDialog
        {
            Title = $"Choose a background for {AppLocator.DisplayName(app)}",
            Filter = "Images and GIFs|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|All files|*.*",
        };
        if (File.Exists(current)) dlg.InitialDirectory = Path.GetDirectoryName(current);
        if (dlg.ShowDialog() != DialogResult.OK) return;
        string chosen = dlg.FileName;
        Apply(s =>
        {
            switch (app)
            {
                case TargetApp.Claude: s.BackgroundPathClaude = chosen; break;
                case TargetApp.Codex: s.BackgroundPathCodex = chosen; break;
                case TargetApp.Gemini: s.BackgroundPathGemini = chosen; break;
                case TargetApp.Antigravity: s.BackgroundPathAntigravity = chosen; break;
                case TargetApp.DeepSeekHarness: s.BackgroundPathDeepSeekHarness = chosen; break;
                case TargetApp.T3Code: s.BackgroundPathT3Code = chosen; break;
            }
        });
    }

    void ChooseBackground()
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Choose a background for every enabled app",
            Filter = "Images and GIFs|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|All files|*.*",
        };
        if (File.Exists(_settings.BackgroundPath)) dlg.InitialDirectory = Path.GetDirectoryName(_settings.BackgroundPath);
        if (dlg.ShowDialog() == DialogResult.OK) Apply(s => s.BackgroundPath = dlg.FileName);
    }

    void Apply(Action<Settings> change)
    {
        change(_settings);
        _settings.Save();
        foreach (var e in _engines) e.UpdateSettings(_settings);
        RefreshChecks();
    }

    void RefreshChecks()
    {
        _claudeItem.Checked = _settings.EnableClaude;
        _codexItem.Checked = _settings.EnableCodex;
        _t3Item.Checked = _settings.EnableT3Code;
        _geminiItem.Checked = _settings.EnableGemini;
        _antigravityItem.Checked = _settings.EnableAntigravity;
        _deepSeekItem.Checked = _settings.EnableDeepSeekHarness;
        foreach (var (item, v) in _washItems) item.Checked = Math.Abs(_settings.Wash - v) < 0.01;
        foreach (var (item, v) in _blurItems) item.Checked = Math.Abs(_settings.BlurPx - v) < 0.5;
        foreach (var (item, v) in _calmItems) item.Checked = Math.Abs(_settings.Calm - v) < 0.01;
        _fitCover.Checked = _settings.Fit != "fill";
        _fitFill.Checked = _settings.Fit == "fill";
        _animate.Checked = _settings.Animate;
        _sidebar.Checked = _settings.BlendSidebar;
        _rendererAuto.Checked = _settings.Renderer != "cpu";
        _rendererCpu.Checked = _settings.Renderer == "cpu";
        _pause.Text = _settings.Enabled ? "Pause all" : "Resume all";
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        _startup.Checked = key?.GetValue(RunValue) != null;
    }

    static void OpenLog()
    {
        string path = Path.Combine(Settings.Dir, "log.txt");
        if (File.Exists(path)) Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    void ToggleStartup()
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (key.GetValue(RunValue) != null) key.DeleteValue(RunValue);
        else key.SetValue(RunValue, $"\"{Environment.ProcessPath}\"");
        RefreshChecks();
    }

    static Icon MakeIcon()
    {
        using var stream = typeof(TrayApp).Assembly.GetManifestResourceStream("Backdrop.ico");
        return new Icon(stream, SystemInformation.SmallIconSize);
    }

    protected override void ExitThreadCore()
    {
        _timer.Stop();
        _tray.Visible = false;
        _tray.Dispose();
        foreach (var e in _engines) e.Dispose();
        base.ExitThreadCore();
    }
}