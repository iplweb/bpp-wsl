using System.Diagnostics;
using System.Text;
using BPP.Core;
using BPP.Setup.Pages;
using BPP.Windows;

namespace BPP.Setup;

/// <summary>The wizard window: BPP and IPLweb logos on top, one page below. Decisions live in InstallerPlan, steps in InstallerFlow.</summary>
internal sealed class SetupForm : Form
{
    public const string BppUrl = "https://localhost:8443/";
    private const string ProjectUrl = "https://bpp.iplweb.pl/";
    /// <summary>Window title and message box caption; carries the version, so a screenshot says which build it is.</summary>
    private static readonly string Caption = "Instalator BPP " + InstallerFlow.Version;
    private readonly AppArgs _args;
    private readonly Icon _icon;
    private readonly Image _logo;
    private readonly Image _iplwebLogo;
    private readonly Panel _content;
    private readonly ProgressPage _progress;
    private readonly object _logLock = new();
    private readonly StringBuilder _log = new();
    private InstallerFlow? _flow;
    private bool _closeWhenFinished;
    private bool _forceClose;
    private int _baseHeight;

    public SetupForm(AppArgs args)
    {
        _args = args;
        var asm = typeof(SetupForm).Assembly;
        using (var s = asm.GetManifestResourceStream("BPP.Setup.bpp.ico")
                       ?? throw new InvalidOperationException("Brak zasobu bpp.ico."))
            _icon = new Icon(s);
        _logo = LoadImage(asm, "logo.png");
        _iplwebLogo = LoadImage(asm, "logo-iplweb.png");

        Text = Caption;
        Icon = _icon;
        // Suspended until everything is built: WinForms scales to the screen's DPI as soon as the mode is set, and
        // whatever is sized after that would stay at 96 DPI.
        SuspendLayout();
        // Layout is in 96-DPI units; the pages scale themselves (see Page.Complete).
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(608, 500); // 80 terminal columns + page padding
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        _content = new Panel { Dock = DockStyle.Fill };
        Controls.Add(_content);
        Controls.Add(BuildHeader());
        ResumeLayout(performLayout: true);

        _progress = new ProgressPage(RequestCancel, SaveLog, heightChanged: FitProgressHeight);
        Shown += OnShown;
    }

    private static Image LoadImage(System.Reflection.Assembly asm, string name)
    {
        using var s = asm.GetManifestResourceStream("BPP.Setup." + name)
                      ?? throw new InvalidOperationException($"Brak zasobu {name}.");
        using var img = Image.FromStream(s);
        return new Bitmap(img); // Image.FromStream needs its stream alive; the copy does not
    }

    private static string LoadText(System.Reflection.Assembly asm, string name)
    {
        using var s = asm.GetManifestResourceStream("BPP.Setup." + name)
                      ?? throw new InvalidOperationException($"Brak zasobu {name}.");
        using var r = new StreamReader(s);
        return r.ReadToEnd();
    }

    /// <summary>BPP logo on the left, IPLweb on the right, the project page link below; all open bpp.iplweb.pl.</summary>
    private Control BuildHeader()
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 124,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(20, 12, 20, 0),
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        header.Controls.Add(LogoLink(_logo, "Bibliografia Publikacji Pracowników", new Padding(0)), 0, 0);
        // the IPLweb mark is wider and lower: padded so it reads as the smaller, secondary logo
        header.Controls.Add(LogoLink(_iplwebLogo, "IPLweb", new Padding(18, 18, 0, 18)), 1, 0);

        var link = new LinkLabel
        {
            Text = ProjectUrl,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        link.LinkClicked += (_, _) => OpenUrl(ProjectUrl);
        header.Controls.Add(link, 0, 1);
        header.SetColumnSpan(link, 2);
        return header;
    }

    private PictureBox LogoLink(Image image, string name, Padding padding)
    {
        var box = new PictureBox
        {
            Image = image,
            SizeMode = PictureBoxSizeMode.Zoom,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = padding,
            Cursor = Cursors.Hand,
            AccessibleName = name,
            AccessibleRole = AccessibleRole.Link,
        };
        box.Click += (_, _) => OpenUrl(ProjectUrl);
        return box;
    }

    private void OnShown(object? sender, EventArgs e)
    {
        var exe = Environment.ProcessPath;
        if (exe == null)
        {
            ShowError("Nie można zainstalować BPP", new[] { "Nie można ustalić ścieżki programu instalatora." },
                canRetry: false);
            return;
        }

        _flow = new InstallerFlow(this, exe, _args);
        // after the restart nothing starts by itself: the user first reads what is about to happen
        if (_args.Resume)
        {
            ShowPage(new ResumePage(Install, Close));
            BringToFrontAfterSignIn();
        }
        else ShowPage(new WelcomePage(InstallWith, LoadText(typeof(SetupForm).Assembly, "LICENSE-BPP.txt"),
            InstallerFlow.Version, InstallerFlow.ImageTag));
    }

    /// <summary>
    /// Windows does not let a program it starts at sign-in take the foreground, so the window would wait behind
    /// others. Topmost needs no foreground right; it ends when the user clicks "OK" (see <see cref="Install"/>),
    /// so the console and administrator windows of the next steps are not covered.
    /// </summary>
    private void BringToFrontAfterSignIn()
    {
        WindowState = FormWindowState.Normal;
        TopMost = true;
        Activate();
    }

    private void Install()
    {
        TopMost = false;
        RunFlow(f => f.RunAsync());
    }

    /// <summary>"Zainstaluj" on the welcome page.</summary>
    private void InstallWith(bool autostart)
    {
        if (_flow != null) _flow.Autostart = autostart;
        Install();
    }

    private void Retry() => RunFlow(f => f.RetryAsync());

    private void StopBpp() => RunFlow(f => f.StopBppAsync());

    private void InstallAnyway()
    {
        if (MessageBox.Show(this,
                "Ten komputer nie spełnia zalecanych wymagań BPP. Instalacja może się nie udać, a BPP może działać " +
                "wolno albo zatrzymać się, gdy zabraknie pamięci lub miejsca na dysku.\n\nZainstalować mimo to?",
                Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            == DialogResult.Yes)
            RunFlow(f => f.InstallAnywayAsync());
    }

    /// <summary>The flow never throws (it shows the Error page); closes the window if that was requested meanwhile.</summary>
    private async void RunFlow(Func<InstallerFlow, Task> run)
    {
        if (_flow == null || _flow.IsRunning || DiagnosticsSender.IsBusy) return;
        await run(_flow);
        if (_closeWhenFinished) Close();
    }

    // ---- called by InstallerFlow (UI thread, except AppendLog) ----------------------------------------

    public void ShowProgress() => ShowPage(_progress);

    public void SetStatus(string text, double? fraction) => _progress.SetStatus(text, fraction);

    public void SetOverall(double fraction) => _progress.SetOverall(fraction);

    /// <summary>The stage (index into <see cref="InstallStages.Names"/>) highlighted in the list on the progress page.</summary>
    public void SetStage(int index) => _progress.SetStage(index);

    /// <summary>Thread-safe: WslClient raises LogLine from its stdout and stderr pumps concurrently.</summary>
    public void AppendLog(string line)
    {
        var stamped = $"{DateTime.Now:HH:mm:ss} {line}";
        lock (_logLock) _log.AppendLine(stamped);
        if (IsDisposed || !IsHandleCreated) return;
        try { BeginInvoke(() => _progress.AppendLog(stamped)); }
        catch (InvalidOperationException) { /* handle destroyed while closing */ }
    }

    /// <param name="canStopBpp">Offer "Zatrzymaj BPP" (port 8443 held by a running BPP distro).</param>
    /// <param name="canInstallAnyway">Offer "Zainstaluj mimo to" (only too little RAM / disk).</param>
    /// <param name="showLogLinks">False when nothing ran yet (the requirements check), so there is no log to offer.</param>
    public void ShowError(string title, IReadOnlyList<string> problems, bool canRetry, bool canStopBpp = false,
        bool canInstallAnyway = false, bool showLogLinks = true)
    {
        var extra = canStopBpp ? new ErrorAction("Zatrzymaj BPP", StopBpp)
            : canInstallAnyway ? new ErrorAction("Zainstaluj mimo to", InstallAnyway)
            : null;
        ShowPage(new ErrorPage(title, problems, ShowLogs, SaveLog, () => SendDiagnostics(this), canRetry ? Retry : null, Close,
            extra, showLogLinks));
    }

    private string LogText()
    {
        lock (_logLock) return _log.ToString();
    }

    private const string LogFileBaseName = "BPP-instalator-log";

    private void SaveLog() => LogFile.SaveAs(this, LogText(), LogFileBaseName);

    private void ShowLogs()
    {
        var viewer = new LogViewerForm("Instalator BPP — logi", LogText(), _icon, SendDiagnostics, LogFileBaseName);
        viewer.FormClosed += (_, _) => viewer.Dispose();
        viewer.Show(this);
    }

    private async void SendDiagnostics(IWin32Window owner)
    {
        if (_flow == null || _flow.IsRunning) return;
        await DiagnosticsSender.SendAsync(owner, () => _flow.CreateDiagnosticsZipAsync(LogText()));
    }

    public void ShowDone(bool lanEnabled, bool certificateTrusted)
    {
        // the tray starts now, not when this window closes: the icon is there while the user reads the page
        LaunchTray();
        ShowPage(new DonePage(lanEnabled, certificateTrusted, OpenBpp, Close));
    }

    public void ShowRestart() => ShowPage(new RestartPage(RestartComputer, Close));

    /// <summary>
    /// Says what is about to happen and waits for "OK" — shown right before a step that makes Windows open a
    /// window of its own (UAC prompt, console), so that window never comes as a surprise.
    /// </summary>
    public void Announce(string title, string text)
        => MessageBox.Show(this, title + "\n\n" + text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public bool AskReinstall()
        => MessageBox.Show(this, "BPP jest już zainstalowane.\n\nZainstalować ponownie? Dane testowe zostaną usunięte.",
               Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
           == DialogResult.Yes;

    // ---- pages / window -------------------------------------------------------------------------------

    /// <summary>Replaces the current page; the progress page is kept (its log survives a retry).</summary>
    private void ShowPage(Page page)
    {
        page.Complete();
        var old = _content.Controls.Cast<Control>().ToList();
        _content.Controls.Clear();
        _content.Controls.Add(page);
        FitHeight(page, keepCentre: true);
        foreach (var c in old)
            if (!ReferenceEquals(c, _progress) && !ReferenceEquals(c, page)) c.Dispose();
    }

    /// <summary>
    /// Every page gets the base height plus what it asks for (the progress page: its terminal, once shown), or more
    /// when its text needs it, within the screen (a page that does not fit scrolls). With <paramref name="keepCentre"/> (a change of page) the window grows and shrinks
    /// around its middle: it opens centred on the screen at the base height, and a taller first page would
    /// otherwise push only its bottom edge down. Without it (the terminal switch) the top edge stays put, so
    /// the switch does not move from under the mouse.
    /// </summary>
    private void FitHeight(Page page, bool keepCentre)
    {
        if (_baseHeight == 0) _baseHeight = Height;
        var area = Screen.FromControl(this).WorkingArea;
        var middle = Top + Height / 2;
        var aroundPage = Height - _content.Height; // title bar, borders and the logos
        var wanted = Math.Max(_baseHeight + LogicalToDeviceUnits(page.ExtraHeight), aroundPage + page.PreferredHeight);
        Height = Math.Min(wanted, area.Height);
        if (keepCentre) Top = middle - Height / 2;
        if (Bottom > area.Bottom) Top = area.Bottom - Height;
        if (Top < area.Top) Top = area.Top;
        page.ArrangeRows();
    }

    /// <summary>The screen or its working area changed (other resolution, undocked laptop): the buttons must stay on it.</summary>
    protected override void WndProc(ref Message m)
    {
        const int wmSettingChange = 0x001A, wmDisplayChange = 0x007E, spiSetWorkArea = 0x002F;
        base.WndProc(ref m);
        if (m.Msg != wmDisplayChange && (m.Msg != wmSettingChange || m.WParam != spiSetWorkArea)) return;
        BeginInvoke(() =>
        {
            if (WindowState == FormWindowState.Normal && _content.Controls.OfType<Page>().FirstOrDefault() is { } page)
                FitHeight(page, keepCentre: true);
        });
    }

    private void FitProgressHeight() => FitHeight(_progress, keepCentre: false);

    /// <summary>"Anuluj" behaves like closing the window (see <see cref="OnFormClosing"/>).</summary>
    private void RequestCancel() => Close();

    private bool ConfirmCancel()
        => MessageBox.Show(this, "Przerwać instalację BPP?\n\nMożesz ją dokończyć później, uruchamiając instalator ponownie.",
               Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>
    /// The user can always close the window. During init a confirmed close first cancels it (the flow then stops
    /// the distro, so nothing keeps holding 8443) and closes when that ends; a second close does not wait. Any
    /// other step is abandoned at once: a rerun of Setup picks up whatever it left (a partial distro is offered
    /// for reinstall, a running DISM or wsl --update finishes in its own console window).
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_forceClose && _flow is { IsRunning: true } && e.CloseReason != CloseReason.WindowsShutDown)
        {
            e.Cancel = true;
            if (_closeWhenFinished) ForceClose(); // already stopping after a cancel: the user does not want to wait
            else if (ConfirmCancel())
            {
                if (_flow.InitRunning)
                {
                    _closeWhenFinished = true;
                    _flow.CancelInit();
                    SetStatus("Przerywanie — zatrzymywanie BPP… (zamknij okno ponownie, aby nie czekać)", null);
                }
                else ForceClose();
            }
        }
        base.OnFormClosing(e);
    }

    private void ForceClose()
    {
        _forceClose = true;
        BeginInvoke(Close);
    }

    private void OpenBpp() => OpenUrl(BppUrl);

    private void OpenUrl(string url)
    {
        try
        {
            using var _ = Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            MessageBox.Show(this, $"Nie udało się otworzyć przeglądarki. Otwórz ręcznie adres {url}", Caption,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void LaunchTray()
    {
        try
        {
            using var _ = Process.Start(new ProcessStartInfo(AppPaths.TrayExe)
            {
                UseShellExecute = false,
                WorkingDirectory = AppPaths.ProgramDir,
            });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            MessageBox.Show("Nie udało się uruchomić BPP. Uruchom je z Menu Start (skrót „BPP”).", Caption,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void RestartComputer()
    {
        try
        {
            using var _ = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "shutdown.exe"))
            {
                Arguments = "/r /t 0",
                UseShellExecute = false,
                CreateNoWindow = true,
            });
            Close();
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            MessageBox.Show(this, "Nie udało się uruchomić ponownie komputera. Zrób to z menu Start.", Caption,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _progress.Dispose(); // may be detached from _content
            _logo.Dispose();
            _iplwebLogo.Dispose();
            _icon.Dispose();
        }
        base.Dispose(disposing);
    }
}
