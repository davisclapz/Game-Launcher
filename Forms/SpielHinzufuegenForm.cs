using GameLauncher.Models;

namespace GameLauncher.Forms
{
    // Dialog zum Aufnehmen eines installierten Spiels (User Story 2).
    // Schreibt selbst nicht in die DB, das macht die MainForm mit NeuesSpiel.
    public partial class SpielHinzufuegenForm : Form
    {
        private static readonly string[] Kategorien = { "Action", "Abenteuer", "Rennspiel", "Rollenspiel", "Shooter", "Simulation", "Sport", "Strategie", "Kreativ", "Tool" };
        private static readonly int[] UskStufen = { 0, 6, 12, 16, 18 };
        // Nach "Hinzufügen" das ausgefüllte Spiel, sonst null
        public Spiel? NeuesSpiel { get; private set; }
        public SpielHinzufuegenForm()
        {
            InitializeComponent();
            KategorieComboBox.Items.AddRange(Kategorien);
            foreach (int stufe in UskStufen)
            {
                UskComboBox.Items.Add(stufe);
            }
            UskComboBox.SelectedIndex = 0;
            InstallationsdatumPicker.Value = DateTime.Today;
            InstallationsdatumPicker.MaxDate = DateTime.Today;
        }
        private void DurchsuchenButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Spiel auswählen";
                dialog.Filter = "Programme|*.exe";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                PfadTextBox.Text = dialog.FileName;
                // ohne eigenen Titel den Dateinamen vorschlagen
                if (NameTextBox.Text.Trim() == "")
                {
                    NameTextBox.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
                }
            }
        }
        private void HinzufuegenButton_Click(object sender, EventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string pfad = PfadTextBox.Text.Trim().Trim('"');
            if (name == "")
            {
                FehlerZeigen("Bitte einen Titel eingeben.", NameTextBox);
                return;
            }
            // nur installierte Spiele: die Datei muss es wirklich geben und ein Programm sein
            if (!File.Exists(pfad))
            {
                FehlerZeigen("Unter diesem Pfad gibt es keine Datei. Nur installierte Spiele können hinzugefügt werden.", PfadTextBox);
                return;
            }
            if (!string.Equals(Path.GetExtension(pfad), ".exe", StringComparison.OrdinalIgnoreCase))
            {
                FehlerZeigen("Bitte eine Programmdatei (.exe) auswählen.", PfadTextBox);
                return;
            }
            Spiel spiel = new Spiel();
            spiel.Name = name;
            spiel.Pfad = Path.GetFullPath(pfad);
            spiel.Installationsdatum = InstallationsdatumPicker.Value.Date;
            spiel.Kategorie = KategorieComboBox.Text.Trim();
            spiel.Publisher = PublisherTextBox.Text.Trim();
            spiel.Usk = Convert.ToInt32(UskComboBox.SelectedItem);
            spiel.Favorit = false;
            NeuesSpiel = spiel;
            DialogResult = DialogResult.OK;
            Close();
        }
        private void FehlerZeigen(string text, Control feld)
        {
            MessageBox.Show(text, "Eingabe prüfen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            feld.Focus();
        }
    }
}
