using System.Runtime.Versioning;

namespace BPP.Windows;

/// <summary>A large, resizable read-only log window with "Kopiuj do schowka", "Zapisz do pliku…" and an optional diagnostics button.</summary>
[SupportedOSPlatform("windows")]
public sealed class LogViewerForm : Form
{
    private readonly Font _font = new(FontFamily.GenericMonospace, 9f);

    public LogViewerForm(string title, string text, Icon? icon, Action<LogViewerForm>? sendDiagnostics,
        string saveBaseName = "BPP-log")
    {
        Text = title;
        if (icon != null) Icon = icon;
        StartPosition = FormStartPosition.CenterScreen;
        // Suspended until everything is built: WinForms scales to the screen's DPI as soon as the mode is set, and
        // whatever is sized after that would stay at 96 DPI.
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(960, 640);
        MinimumSize = new Size(420, 260);

        var box = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            WordWrap = false,
            ScrollBars = ScrollBars.Both,
            Dock = DockStyle.Fill,
            Font = _font,
            MaxLength = 0,
            Text = text,
        };
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Padding = new Padding(6),
        };
        var close = new Button { Text = "Zamknij", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        close.Click += (_, _) => Close();
        var copy = new Button { Text = "Kopiuj do schowka", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        copy.Click += (_, _) => CopyToClipboard(this, box.Text);
        var save = new Button { Text = "Zapisz do pliku…", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        save.Click += (_, _) => LogFile.SaveAs(this, box.Text, saveBaseName);
        buttons.Controls.Add(close);
        buttons.Controls.Add(copy);
        buttons.Controls.Add(save);
        if (sendDiagnostics != null)
        {
            var send = new Button { Text = "Wyślij diagnostykę do IPLweb…", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
            send.Click += (_, _) => sendDiagnostics(this);
            buttons.Controls.Add(send);
        }

        Controls.Add(box);
        Controls.Add(buttons);
        ResumeLayout(performLayout: true);
        Shown += (_, _) =>
        {
            box.SelectionStart = box.TextLength;
            box.ScrollToCaret();
        };
    }

    public static void CopyToClipboard(IWin32Window owner, string text)
    {
        if (text.Length == 0) return;
        try { Clipboard.SetText(text); }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(owner, "Schowek jest zajęty przez inny program. Spróbuj ponownie.", "BPP",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _font.Dispose();
        base.Dispose(disposing);
    }
}
