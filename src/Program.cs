using System;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WonderZones
{
    internal static class Program
    {
        public static readonly string PipeName = "WonderZones_Pipe_" + Environment.UserName;

        [STAThread]
        private static void Main(string[] args)
        {
            if (args.Length == 2 && args[0] == "--make-icon")
            {
                IconFactory.WriteIco(args[1]); // wird von build.ps1 genutzt
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Settings preload = Settings.Load(); // setzt die Sprache

            string arg = args.Length > 0 ? string.Join(" ", args) : null;
            if (arg != null && (arg == "--help" || arg == "-h" || arg == "-?" || arg == "/?"))
            {
                MessageBox.Show(Strings.T("help_text"), Strings.T("help_title"));
                return;
            }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, "WonderZones_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    // Läuft schon: Argument an die laufende Instanz weiterreichen.
                    if (arg != null) SendToRunningInstance(arg, preload);
                    return;
                }
                Application.Run(new TrayContext(arg));
            }
        }

        private static void SendToRunningInstance(string arg, Settings s)
        {
            try
            {
                using (NamedPipeClientStream c = new NamedPipeClientStream(".", PipeName, PipeDirection.Out))
                {
                    c.Connect(2000);
                    byte[] data = Encoding.UTF8.GetBytes(arg);
                    c.Write(data, 0, data.Length);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "WonderZones");
            }
        }
    }

    internal class TrayContext : ApplicationContext
    {
        private readonly Settings settings = Settings.Load();
        private readonly ZoneEngine engine;
        private readonly NotifyIcon tray;
        private readonly ToolStripMenuItem pauseItem;
        private readonly ToolStripMenuItem layoutMenu;
        private readonly ToolStripMenuItem settingsItem;
        private readonly ToolStripMenuItem exitItem;
        private readonly Control ui; // für Aufrufe aus dem Pipe-Thread in den UI-Thread
        private static readonly string Title = "WonderZones " + Version();
        private SettingsForm openForm;

        private static string Version()
        {
            System.Version v = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            return v.Major + "." + v.Minor + "." + v.Build;
        }

        public TrayContext(string startArg)
        {
            ui = new Control();
            IntPtr unused = ui.Handle; // Handle im UI-Thread erzeugen
            engine = new ZoneEngine(settings);

            pauseItem = new ToolStripMenuItem();
            pauseItem.Click += delegate { engine.Enabled = !engine.Enabled; ApplyLanguage(); };

            layoutMenu = new ToolStripMenuItem();
            settingsItem = new ToolStripMenuItem();
            settingsItem.Click += delegate { ShowSettings(); };
            exitItem = new ToolStripMenuItem();
            exitItem.Click += delegate { ExitThread(); };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(layoutMenu);
            menu.Opening += delegate { FillLayoutItems(layoutMenu.DropDownItems); };
            menu.Items.Add(settingsItem);
            menu.Items.Add(pauseItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(exitItem);

            tray = new NotifyIcon
            {
                Icon = IconFactory.CreateIcon(SystemInformation.SmallIconSize.Width),
                ContextMenuStrip = menu,
                Visible = true
            };
            // Linksklick zeigt nur die Preset-Auswahl, Rechtsklick das volle Menü (macht das NotifyIcon selbst).
            ContextMenuStrip presetMenu = new ContextMenuStrip();
            presetMenu.Closed += delegate { tray.ContextMenuStrip = menu; };
            tray.MouseUp += delegate (object s, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left) return;
                FillLayoutItems(presetMenu.Items);
                tray.ContextMenuStrip = presetMenu;
                System.Reflection.MethodInfo mi = typeof(NotifyIcon).GetMethod("ShowContextMenu",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (mi != null) mi.Invoke(tray, null);
            };
            ApplyLanguage();

            if (startArg != null) HandleArgument(startArg);
            StartPipeServer();
        }

        private void ApplyLanguage()
        {
            layoutMenu.Text = Strings.T("menu_layout");
            settingsItem.Text = Strings.T("menu_settings");
            exitItem.Text = Strings.T("menu_exit");
            pauseItem.Text = Strings.T(engine.Enabled ? "menu_pause" : "menu_resume");
            tray.Text = Title + " (" + Strings.T(engine.Enabled ? "tip_active" : "tip_paused") + ")";
        }

        private void HandleArgument(string arg)
        {
            string error = settings.ApplyArgument(arg);
#if DEBUGLOG
            System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "wz-debug.log"), arg + " -> " + (error ?? "ok") + " | " + Settings.ZonesText(settings.Zones) + Environment.NewLine);
#endif
            if (error != null)
                tray.ShowBalloonTip(4000, Title, error, ToolTipIcon.Warning);
        }

        // Lauscht auf Aufrufe weiterer Instanzen (Kommandozeilen-Argument).
        private void StartPipeServer()
        {
            Thread t = new Thread(delegate ()
            {
                while (true)
                {
                    try
                    {
                        using (NamedPipeServerStream server = new NamedPipeServerStream(Program.PipeName, PipeDirection.In, 1))
                        {
                            server.WaitForConnection();
                            string arg;
                            using (StreamReader r = new StreamReader(server, Encoding.UTF8))
                                arg = r.ReadToEnd();
                            if (arg.Length > 0) ui.BeginInvoke((MethodInvoker)delegate { HandleArgument(arg); });
                        }
                    }
                    catch { Thread.Sleep(500); }
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void FillLayoutItems(ToolStripItemCollection items)
        {
            items.Clear();
            if (settings.TempZones != null)
            {
                ToolStripMenuItem custom = new ToolStripMenuItem(Strings.T("menu_custom") + "  (" + Settings.ZonesText(settings.TempZones) + ")");
                custom.Checked = true;
                items.Add(custom);
                items.Add(new ToolStripSeparator());
            }
            foreach (Settings.Layout l in settings.Layouts)
            {
                string name = l.Name;
                ToolStripMenuItem item = new ToolStripMenuItem(name + "  (" + Settings.ZonesText(l.Zones) + ")");
                item.Checked = settings.TempZones == null && settings.ActiveLayout.Name == name;
                item.Click += delegate { settings.Active = name; settings.TempZones = null; ShowSaveError(settings.Save()); };
                items.Add(item);
            }
        }

        private void ShowSaveError(string error)
        {
            if (error != null) tray.ShowBalloonTip(4000, Title, error, ToolTipIcon.Warning);
        }

        private void ShowSettings()
        {
            if (openForm != null && !openForm.IsDisposed) { openForm.Activate(); return; }
            openForm = new SettingsForm(settings, ApplyLanguage);
            openForm.Show();
        }

        protected override void ExitThreadCore()
        {
            tray.Visible = false;
            tray.Dispose();
            engine.Dispose();
            base.ExitThreadCore();
        }
    }
}
