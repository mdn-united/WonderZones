using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace WonderZones
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            if (args.Length == 2 && args[0] == "--make-icon")
            {
                IconFactory.WriteIco(args[1]); // wird von build.ps1 genutzt
                return;
            }
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "WonderZones_SingleInstance", out createdNew))
            {
                if (!createdNew) return;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayContext());
            }
        }
    }

    internal class TrayContext : ApplicationContext
    {
        private readonly Settings settings = Settings.Load();
        private readonly ZoneEngine engine;
        private readonly NotifyIcon tray;
        private readonly ToolStripMenuItem pauseItem;
        private static readonly string Title = "WonderZones " + Version();
        private SettingsForm openForm;

        private static string Version()
        {
            System.Version v = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            return v.Major + "." + v.Minor + "." + v.Build;
        }
        private readonly ToolStripMenuItem layoutMenu;

        public TrayContext()
        {
            engine = new ZoneEngine(settings);

            pauseItem = new ToolStripMenuItem("Pausieren");
            pauseItem.Click += delegate
            {
                engine.Enabled = !engine.Enabled;
                pauseItem.Text = engine.Enabled ? "Pausieren" : "Fortsetzen";
                tray.Text = Title + (engine.Enabled ? " (aktiv)" : " (pausiert)");
            };

            ContextMenuStrip menu = new ContextMenuStrip();
            layoutMenu = new ToolStripMenuItem("Layout");
            menu.Items.Add(layoutMenu);
            menu.Opening += delegate { RebuildLayoutMenu(); };
            menu.Items.Add("Einstellungen…", null, delegate { ShowSettings(); });
            menu.Items.Add(pauseItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Beenden", null, delegate { ExitThread(); });

            tray = new NotifyIcon
            {
                Icon = IconFactory.CreateIcon(SystemInformation.SmallIconSize.Width),
                Text = Title + " (aktiv)",
                ContextMenuStrip = menu,
                Visible = true
            };
            tray.DoubleClick += delegate { ShowSettings(); };
        }

        private void RebuildLayoutMenu()
        {
            layoutMenu.DropDownItems.Clear();
            foreach (Settings.Layout l in settings.Layouts)
            {
                string name = l.Name;
                ToolStripMenuItem item = new ToolStripMenuItem(name + "  (" + Settings.ZonesText(l.Zones) + ")");
                item.Checked = (settings.ActiveLayout.Name == name);
                item.Click += delegate { settings.Active = name; settings.Save(); };
                layoutMenu.DropDownItems.Add(item);
            }
        }

        private void ShowSettings()
        {
            if (openForm != null && !openForm.IsDisposed) { openForm.Activate(); return; }
            openForm = new SettingsForm(settings, delegate { });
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
