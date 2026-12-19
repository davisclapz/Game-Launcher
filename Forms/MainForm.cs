using GameLauncher.Models;
using MySql.Data.MySqlClient;

namespace GameLauncher.Forms
{
    public partial class MainForm : Form
    {
        private readonly SpielDatenbank datenbank = new SpielDatenbank();
        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            BestandAnzeigen();
        }
        // Lädt die Spiele aus der DB neu und zeigt sie an.
        // Nach jeder Änderung (hinzufügen, entfernen, Favorit) aufrufen.
        private void BestandAnzeigen()
        {
            // alte Einträge entfernen, damit nur verwaltete Spiele angezeigt werden
            SpieleListView.Items.Clear();
            try
            {
                // Reihenfolge kommt aus der DB: Favoriten zuerst, dann alphabetisch
                foreach (Spiel spiel in datenbank.AlleSpieleLaden())
                {
                    string anzeige = spiel.Favorit ? "★ " + spiel.Name : spiel.Name;
                    ListViewItem item = new ListViewItem(anzeige);
                    item.Tag = spiel;
                    SpieleListView.Items.Add(item);
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Die Datenbank ist nicht erreichbar. Läuft MySQL?\n\n" + ex.Message,
                    "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
    }
}
