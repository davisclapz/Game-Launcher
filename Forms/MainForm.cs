using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using GameLauncher.Models;
using MySql.Data.MySqlClient;

namespace GameLauncher.Forms
{
    public partial class MainForm : Form
    {
        private readonly SpielDatenbank datenbank = new SpielDatenbank();
        // Zuletzt aus der DB geladene Spiele. Suchen und Sortieren arbeiten auf dieser Liste, ohne die DB neu zu fragen.
        private List<Spiel> geladeneSpiele = new List<Spiel>();
        public MainForm()
        {
            InitializeComponent();
            DetailsErstellen();
            FavoritErstellen();
            SucheErstellen();
            SortierenComboBox.Items.AddRange(SpielSortierung.Kriterien);
            SortierenComboBox.SelectedItem = SpielSortierung.Titel;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            BestandAnzeigen();
        }
        // Lädt die Spiele aus der DB neu und zeigt sie an.
        // Nach jeder Änderung (hinzufügen, entfernen, Favorit, starten) aufrufen.
        private void BestandAnzeigen()
        {
            try
            {
                geladeneSpiele = datenbank.AlleSpieleLaden();
            }
            catch (MySqlException ex)
            {
                geladeneSpiele = new List<Spiel>();
                MessageBox.Show("Die Datenbank ist nicht erreichbar. Läuft MySQL?\n\n" + ex.Message,
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // z.B. ein ungültiges Datum in der Tabelle
                geladeneSpiele = new List<Spiel>();
                MessageBox.Show("Die Spiele konnten nicht gelesen werden.\n\n" + ex.Message,
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ListeAnzeigen();
        }
        // Füllt die ListView aus geladeneSpiele: erst Suche, dann Sortierung.
        // Die Auswahl bleibt erhalten, solange das Spiel noch angezeigt wird.
        private void ListeAnzeigen()
        {
            int? ausgewaehlteId = AusgewaehltesSpiel()?.Id;
            IEnumerable<Spiel> spiele = geladeneSpiele;
            // hier kommt die Suche hin (User Story 8): nur Spiele mit dem Suchtext im Titel behalten

            string suche = SuchTextBox.Text.Trim();
            if (suche != "")
            {
                spiele = spiele.Where(s => s.Name.Contains(suche, StringComparison.CurrentCultureIgnoreCase));
            }

            string kriterium = SortierenComboBox.SelectedItem as string ?? SpielSortierung.Titel;
            spiele = SpielSortierung.Sortieren(spiele, kriterium, AbsteigendCheckBox.Checked);

            // Suche: Titel, die mit dem Suchtext anfangen, zuerst (Favoriten bleiben oben)
            if (suche != "")
            {
                spiele = spiele.OrderByDescending(s => s.Favorit)
                    .ThenByDescending(s => s.Name.StartsWith(suche, StringComparison.CurrentCultureIgnoreCase));
            }

            SpieleListView.BeginUpdate();
            SpieleListView.Items.Clear();
            foreach (Spiel spiel in spiele)
            {
                // erste Spalte: Stern bei Favoriten, zweite Spalte: Titel
                ListViewItem item = new ListViewItem(spiel.Favorit ? "★" : "");
                item.SubItems.Add(spiel.Name);
                item.Tag = spiel;
                if (spiel.Favorit)
                {
                    item.ForeColor = Farben.Favorit;
                }
                SpieleListView.Items.Add(item);
                if (spiel.Id == ausgewaehlteId)
                {
                    item.Selected = true;
                    item.EnsureVisible();
                }
            }
            SpieleListView.EndUpdate();
            AnzahlLabel.Text = SpieleListView.Items.Count == 1 ? "1 Spiel" : SpieleListView.Items.Count + " Spiele";
            AuswahlAnzeigen();
        }
        // Liefert das in der Liste ausgewählte Spiel, oder null wenn keins ausgewählt ist
        private Spiel? AusgewaehltesSpiel()
        {
            if (SpieleListView.SelectedItems.Count == 0)
            {
                return null;
            }
            return SpieleListView.SelectedItems[0].Tag as Spiel;
        }
        // Wird bei jeder Änderung der Auswahl und nach jedem Neuladen aufgerufen.
        // Hier wird alles aktualisiert, was vom ausgewählten Spiel abhängt (Details, Favorit-Knopf).
        private void AuswahlAnzeigen()
        {
            // Details des ausgewählten Spiels anzeigen
            Spiel? spiel = AusgewaehltesSpiel();
            if (spiel == null)
            {
                // ohne Auswahl bleibt das Feld leer, ohne Hinweis
                DetailsTextBox.Text = "";
                return;
            }
            DetailsTextBox.Lines = new[]
            {
                "Titel: " + spiel.Name, "",
                "Installiert am: " + spiel.Installationsdatum.ToString("dd.MM.yyyy"), "",
                // null bedeutet: noch nie gespielt
                "Zuletzt gespielt: " + (spiel.ZuletztGespielt?.ToString("dd.MM.yyyy HH:mm") ?? "noch nie"), "",
                "Pfad: " + spiel.Pfad, "",
                "Kategorie: " + spiel.Kategorie, "",
                "Publisher: " + spiel.Publisher, "",
                "USK: " + spiel.Usk
            };
        }

        // Detail-Panel
        private readonly Panel DetailsPanel = new Panel();
        private readonly TextBox DetailsTextBox = new TextBox();

        private void DetailsErstellen()
        {
            // Liste verkleinern und rechts ein Panel für die Details erstellen
            int X(int wert) => (int)(wert * ClientSize.Width / 900f);
            int Y(int wert) => (int)(wert * ClientSize.Height / 560f);

            SpieleListView.Width = X(560);

            DetailsPanel.SetBounds(X(584), Y(95), X(304), Y(400));
            DetailsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            DetailsPanel.BackColor = Farben.Flaeche;

            DetailsTextBox.Dock = DockStyle.Fill;
            DetailsTextBox.Multiline = true;
            DetailsTextBox.ReadOnly = true;
            DetailsTextBox.ScrollBars = ScrollBars.Vertical;
            DetailsTextBox.BorderStyle = BorderStyle.None;
            DetailsTextBox.BackColor = Farben.Flaeche;
            DetailsTextBox.ForeColor = Farben.Text;

            DetailsPanel.Controls.Add(DetailsTextBox);
            Controls.Add(DetailsPanel);
        }

        //Favorit
        private readonly Button FavoritButton = new Button();

        private void FavoritErstellen()
        {
            // Maße aus der Aufgabe auf den Bildschirm umrechnen
            int X(int wert) => (int)(wert * ClientSize.Width / 900f);

            // rechts neben "Entfernen", damit sich die Knöpfe nicht überdecken
            FavoritButton.SetBounds(EntfernenButton.Right + X(12), SpielenButton.Top, X(160), SpielenButton.Height);
            FavoritButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            FavoritButton.Text = "★  Favorit";
            FavoritButton.FlatStyle = FlatStyle.Flat;
            FavoritButton.FlatAppearance.BorderSize = 0;
            FavoritButton.BackColor = Farben.Knopf;
            FavoritButton.ForeColor = Color.White;
            FavoritButton.Click += FavoritButton_Click;
            Controls.Add(FavoritButton);
        }

        //Suche
        private readonly TextBox SuchTextBox = new TextBox();

        private void SucheErstellen()
        {
            // Suchfeld oben links erstellen
            int X(int wert) => (int)(wert * ClientSize.Width / 900f);
            int Y(int wert) => (int)(wert * ClientSize.Height / 560f);

            SuchTextBox.SetBounds(X(12), Y(55), X(300), Y(28));
            SuchTextBox.PlaceholderText = "Spiel suchen...";
            SuchTextBox.TextChanged += SuchTextBox_TextChanged;
            Controls.Add(SuchTextBox);
        }

        private void SuchTextBox_TextChanged(object? sender, EventArgs e)
        {
            // bei jeder Eingabe die Liste neu filtern
            ListeAnzeigen();
        }

        private void FavoritButton_Click(object? sender, EventArgs e)
        {
            Spiel? spiel = AusgewaehltesSpiel();
            if (spiel == null)
            {
                MessageBox.Show("Bitte zuerst ein Spiel auswählen.");
                return;
            }
            // Favorit umschalten und neu laden
            datenbank.FavoritSetzen(spiel.Id, !spiel.Favorit);
            BestandAnzeigen();
        }


        private void SpieleListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            AuswahlAnzeigen();
        }
        // Titelspalte füllt immer die ganze Breite der Liste
        private void SpieleListView_Resize(object sender, EventArgs e)
        {
            TitelSpalte.Width = Math.Max(100, SpieleListView.ClientSize.Width - FavoritSpalte.Width);
        }
        private void SortierenComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListeAnzeigen();
        }
        private void AbsteigendCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            ListeAnzeigen();
        }
        // User Story 2: ein installiertes Spiel aufnehmen
        private void HinzufuegenButton_Click(object sender, EventArgs e)
        {
            using (SpielHinzufuegenForm dialog = new SpielHinzufuegenForm())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK || dialog.NeuesSpiel == null)
                {
                    return;
                }
                Spiel neu = dialog.NeuesSpiel;
                try
                {
                    // dasselbe Programm nicht doppelt aufnehmen
                    if (datenbank.PfadVorhanden(neu.Pfad))
                    {
                        MessageBox.Show("Dieses Spiel ist schon in der Bibliothek.", "Hinweis",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    datenbank.SpielHinzufuegen(neu);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Das Spiel konnte nicht gespeichert werden.\n\n" + ex.Message,
                        "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                BestandAnzeigen();
            }
        }
        
        private void EntfernenButton_Click(object sender, EventArgs e)
        {
            Spiel? spiel = AusgewaehltesSpiel(); //Spiel kann null sein, wenn keins gewählt wurde
            if (spiel == null)
            {
                MessageBox.Show("Bitte zuerst ein Spiel auswählen.");
                return;
            }

            DialogResult antwort = MessageBox.Show("Soll " + spiel.Name + " entfernt werden?", "Spiel entfernen", MessageBoxButtons.YesNo);
            if (antwort == DialogResult.Yes)
            {
                datenbank.SpielEntfernen(spiel.Id);
                BestandAnzeigen();
            }
        }
        // das ausgewählte Spiel starten
        private void SpielenButton_Click(object sender, EventArgs e)
        {
            Spiel? spiel = AusgewaehltesSpiel();
            if (spiel == null)
            {
                MessageBox.Show("Bitte zuerst ein Spiel auswählen.");
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(spiel.Pfad) { UseShellExecute = true });
            }
            catch (Win32Exception)
            {
                MessageBox.Show("Das Spiel wurde nicht gefunden:\n" + spiel.Pfad);
                return;
            }

            datenbank.ZuletztGespieltSetzen(spiel.Id);
            BestandAnzeigen();
        }
    }
}
