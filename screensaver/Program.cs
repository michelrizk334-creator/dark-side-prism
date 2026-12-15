using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace DarkSidePrism
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string mode = args.Length == 0 ? "/c" : args[0].ToLowerInvariant().Replace('-', '/');
            if (mode.StartsWith("/p"))
            {
                string value = mode.Contains(":") ? mode.Split(':')[1] : args.Skip(1).FirstOrDefault();
                long handle;
                if (long.TryParse(value, out handle) && Native.IsWindow(new IntPtr(handle)))
                    Application.Run(new SaverForm(new IntPtr(handle), Rectangle.Empty));
                return;
            }
            if (!mode.StartsWith("/s"))
            {
                MessageBox.Show("Dark Side Prism\n\nThe animation and its rolling source code are built into this screensaver.\nSet the idle delay and password protection in Windows Screen Saver Settings.", "Dark Side Prism");
                return;
            }
            using (var session = new SaverSession())
                Application.Run(session);
        }
    }

    static class Native
    {
        [StructLayout(LayoutKind.Sequential)]
        internal struct RECT { internal int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)]
        struct LASTINPUTINFO { public uint cbSize, dwTime; }
        [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] internal static extern bool GetClientRect(IntPtr hWnd, out RECT rect);
        [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LASTINPUTINFO info);
        internal static uint LastInput()
        {
            var info = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO)) };
            return GetLastInputInfo(ref info) ? info.dwTime : 0;
        }
    }

    sealed class SaverSession : ApplicationContext
    {
        readonly SaverForm[] windows;
        readonly Timer timer = new Timer { Interval = 75 };
        readonly uint initialInput;
        bool closing;
        public SaverSession()
        {
            initialInput = Native.LastInput();
            windows = Screen.AllScreens.Select(s => new SaverForm(IntPtr.Zero, s.Bounds)).ToArray();
            foreach (var window in windows)
            {
                window.FormClosed += (s, e) => Stop();
                window.Show();
            }
            Cursor.Hide();
            timer.Tick += (s, e) => { if (Native.LastInput() != initialInput) Stop(); };
            timer.Start();
        }
        void Stop()
        {
            if (closing) return;
            closing = true;
            timer.Stop();
            foreach (var window in windows) if (!window.IsDisposed) window.Close();
            Cursor.Show();
            ExitThread();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) { timer.Dispose(); foreach (var window in windows) window.Dispose(); }
            base.Dispose(disposing);
        }
    }

    sealed class SaverForm : Form
    {
        readonly IntPtr parent;
        readonly WebView2 browser = new WebView2 { Dock = DockStyle.Fill };
        Timer previewTimer;
        public SaverForm(IntPtr parent, Rectangle bounds)
        {
            this.parent = parent;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.Black;
            ShowInTaskbar = false;
            if (parent == IntPtr.Zero)
            {
                Bounds = bounds;
                TopMost = true;
            }
            else
            {
                ResizePreview();
                previewTimer = new Timer { Interval = 250 };
                previewTimer.Tick += (s,e) => { if (!Native.IsWindow(parent)) Close(); else ResizePreview(); };
                previewTimer.Start();
            }
            Controls.Add(browser);
            Shown += async (s,e) =>
            {
                try
                {
                    string data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DarkSidePrism", "WebView2");
                    var environment = await CoreWebView2Environment.CreateAsync(null, data);
                    if (IsDisposed) return;
                    await browser.EnsureCoreWebView2Async(environment);
                    if (IsDisposed) return;
                    var core = browser.CoreWebView2;
                    core.Settings.AreDefaultContextMenusEnabled = false;
                    core.Settings.AreDevToolsEnabled = false;
                    core.Settings.AreBrowserAcceleratorKeysEnabled = false;
                    core.Settings.IsStatusBarEnabled = false;
                    core.Settings.IsZoomControlEnabled = false;
                    core.NewWindowRequested += (sender, ev) => ev.Handled = true;
                    core.PermissionRequested += (sender, ev) => ev.State = CoreWebView2PermissionState.Deny;
                    core.NavigationStarting += (sender, ev) => { if (ev.Uri != "about:blank") ev.Cancel = true; };
                    core.NavigateToString(Artwork());
                }
                catch (Exception)
                {
                    if (IsDisposed) return;
                    browser.Visible = false;
                    var label = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.LightGray, Text = "DARK SIDE PRISM\nMicrosoft Edge WebView2 Runtime is required.\nMove the mouse or press a key to exit." };
                    Controls.Add(label);
                    label.BringToFront();
                }
            };
        }
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                if (parent != IntPtr.Zero)
                {
                    cp.Parent = parent;
                    cp.Style = (cp.Style & ~unchecked((int)0x80000000)) | 0x40000000;
                }
                return cp;
            }
        }
        void ResizePreview()
        {
            Native.RECT r;
            if (Native.GetClientRect(parent, out r))
                SetBounds(0, 0, Math.Max(1,r.Right-r.Left), Math.Max(1,r.Bottom-r.Top));
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && previewTimer != null) previewTimer.Dispose();
            base.Dispose(disposing);
        }
        static string Artwork()
        {
            string html;
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("PrismArtwork.html"))
            using (var reader = new StreamReader(stream))
                html = reader.ReadToEnd();
            html = Regex.Replace(html, @"<link\b[^>]*>", "", RegexOptions.IgnoreCase);
            html = html.Replace("</head>", @"<style>
html,body,main{margin:0!important;height:100%!important;overflow:hidden!important;background:#030507}
main{display:flex;flex-direction:column}
#stage{flex:1 1 68%;height:auto!important;min-height:0!important}
#code-section{flex:1 1 32%;width:100%;min-height:0;max-width:none!important;padding:0!important;display:flex;flex-direction:column}
#code-frame{flex:1;min-height:0;border:none;border-radius:0;background:transparent;display:flex;flex-direction:column}
#code-scroll{flex:1;height:auto!important;min-height:0;max-height:none!important}
#code-header,#code-note,#code-bar,#source-jump,#full{display:none!important}
#mark{opacity:.55}
#code-scroll:hover #credits-track{animation-play-state:running}
@media(prefers-reduced-motion:reduce){#code-scroll.paused #credits-track{animation-play-state:paused}}
</style></head>");
            return html;
        }
    }
}
