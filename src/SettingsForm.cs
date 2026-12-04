using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WonderZones
{
    public class SettingsForm : Form
    {
        private readonly Settings settings;
        private readonly Action onSaved;
        private readonly List<Settings.Layout> layouts = new List<Settings.Layout>();
        private string active;

        private ListBox list;
        private TextBox nameBox, zonesBox;
        private NumericUpDown opacityBox;
        private Button colorButton;
        private Color color;
        private bool loading;
        private ComboBox langBox;

        public SettingsForm(Settings s, Action saved)
        {
            settings = s;
            onSaved = saved;
            color = s.ZoneColor;
            active = s.Active;
            foreach (Settings.Layout l in s.Layouts)
                layouts.Add(new Settings.Layout { Name = l.Name, Zones = new List<double>(l.Zones) });

            Text = Strings.T("form_title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(460, 290);

            Label l0 = new Label { Text = Strings.T("lbl_layouts"), Left = 12, Top = 10, Width = 150 };
            list = new ListBox { Left = 12, Top = 30, Width = 150, Height = 150 };
            Button add = new Button { Text = Strings.T("btn_new"), Left = 12, Top = 186, Width = 70 };
            Button del = new Button { Text = Strings.T("btn_delete"), Left = 92, Top = 186, Width = 70 };

            Label l1 = new Label { Text = Strings.T("lbl_name"), Left = 180, Top = 34, Width = 270 };
            nameBox = new TextBox { Left = 180, Top = 54, Width = 268 };
            Label l2 = new Label { Text = Strings.T("lbl_zones"), Left = 180, Top = 88, Width = 270 };
            zonesBox = new TextBox { Left = 180, Top = 108, Width = 268 };
            Label l3 = new Label { Text = Strings.T("lbl_opacity"), Left = 180, Top = 146, Width = 130 };
            opacityBox = new NumericUpDown { Left = 316, Top = 142, Width = 60, Minimum = 5, Maximum = 90, Value = s.Opacity };
            Label l4 = new Label { Text = Strings.T("lbl_color"), Left = 180, Top = 180, Width = 130 };
            colorButton = new Button { Left = 316, Top = 175, Width = 60, BackColor = color };
            colorButton.Click += delegate
            {
                using (ColorDialog d = new ColorDialog { Color = color })
                    if (d.ShowDialog(this) == DialogResult.OK) { color = d.Color; colorButton.BackColor = color; }
            };

            Label l5 = new Label { Text = Strings.T("lbl_language"), Left = 180, Top = 214, Width = 130 };
            langBox = new ComboBox { Left = 316, Top = 210, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            langBox.Items.Add("English");
            langBox.Items.Add("Deutsch");
            langBox.SelectedIndex = (s.Language == "de") ? 1 : 0;

            Button ok = new Button { Text = Strings.T("btn_save"), Left = 272, Top = 250, Width = 85 };
            Button cancel = new Button { Text = Strings.T("btn_cancel"), Left = 363, Top = 250, Width = 85, DialogResult = DialogResult.Cancel };
            ok.Click += OnSave;
            cancel.Click += delegate { Close(); }; // nicht-modal: DialogResult schließt nicht
            AcceptButton = ok;
            CancelButton = cancel;

            Controls.AddRange(new Control[] { l0, list, add, del, l1, nameBox, l2, zonesBox, l3, opacityBox, l4, colorButton, l5, langBox, ok, cancel });

            RefreshList();
            list.SelectedIndexChanged += delegate { LoadSelected(); };
            nameBox.TextChanged += delegate { if (!loading) CommitNameLive(); };
            zonesBox.Leave += delegate { CommitZones(false); };
            add.Click += delegate
            {
                if (!CommitZones(true)) return;
                string n = Strings.T("new_layout", layouts.Count + 1);
                layouts.Add(new Settings.Layout { Name = n, Zones = new List<double> { 50, 50 } });
                RefreshList();
                list.SelectedIndex = layouts.Count - 1;
            };
            del.Click += delegate
            {
                if (layouts.Count <= 1 || list.SelectedIndex < 0) return;
                Settings.Layout l = layouts[list.SelectedIndex];
                layouts.Remove(l);
                if (active == l.Name) active = layouts[0].Name;
                RefreshList();
            };
        }

        private Settings.Layout Selected
        {
            get { return list.SelectedIndex >= 0 ? layouts[list.SelectedIndex] : null; }
        }

        private void RefreshList()
        {
            loading = true;
            int idx = list.SelectedIndex;
            list.Items.Clear();
            foreach (Settings.Layout l in layouts) list.Items.Add(l.Name);
            if (idx < 0 || idx >= layouts.Count) idx = Math.Max(0, layouts.FindIndex(delegate (Settings.Layout l) { return l.Name == active; }));
            list.SelectedIndex = idx;
            loading = false;
            LoadSelected();
        }

        private void LoadSelected()
        {
            Settings.Layout l = Selected;
            if (l == null) return;
            loading = true;
            nameBox.Text = l.Name;
            zonesBox.Text = Settings.ZonesText(l.Zones);
            loading = false;
        }

        private void CommitNameLive()
        {
            Settings.Layout l = Selected;
            if (l == null) return;
            string n = nameBox.Text.Trim();
            if (n.Length == 0 || n.Contains("=")) return;
            if (active == l.Name) active = n;
            l.Name = n;
            int idx = list.SelectedIndex;
            loading = true;
            list.Items[idx] = n;
            loading = false;
        }

        private bool CommitZones(bool showError)
        {
            Settings.Layout l = Selected;
            if (l == null) return true;
            try { l.Zones = Settings.ParseZones(zonesBox.Text); return true; }
            catch (FormatException ex)
            {
                MessageBox.Show(this, ex.Message, Strings.T("err_title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void OnSave(object sender, EventArgs e)
        {
            if (!CommitZones(true)) return;
            HashSet<string> names = new HashSet<string>();
            foreach (Settings.Layout l in layouts)
                if (!names.Add(l.Name))
                {
                    MessageBox.Show(this, Strings.T("err_unique", l.Name), Strings.T("err_title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            settings.Language = (langBox.SelectedIndex == 1) ? "de" : "en";
            Strings.Lang = settings.Language;
            settings.Layouts = layouts;
            settings.Active = active;
            settings.Opacity = (int)opacityBox.Value;
            settings.ZoneColor = color;
            string error = settings.Save();
            onSaved();
            if (error != null)
            {
                MessageBox.Show(this, error, "WonderZones", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Fenster offen lassen, damit erneut gespeichert werden kann
            }
            Close();
        }
    }
}
