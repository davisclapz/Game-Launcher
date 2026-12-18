using GameLauncher.Models;
using System.Data;
using MySql.Data.MySqlClient;

namespace GameLauncher.Forms
{
    public partial class MainForm : Form
    {
        private string connectionString = "server=localhost;user id=root;password=;database=gamelauncher";
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            BestandAnzeigen();
        }

        private List<Spiel> SpieleLaden()
        {
            List<Spiel> spiele = new List<Spiel>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                MySqlCommand command = new MySqlCommand("SELECT * FROM spiel ORDER BY name;", connection);
                MySqlDataAdapter adapter = new MySqlDataAdapter(command);

                DataTable tabelle = new DataTable();
                adapter.Fill(tabelle);

                // aus jeder zeile ein spiel-Objekt machen
                foreach (DataRow zeile in tabelle.Rows)
                {
                    Spiel spiel = new Spiel();
                    spiel.Id = Convert.ToInt32(zeile["id"]);
                    spiel.Name = zeile["name"].ToString();
                    spiel.Pfad = zeile["pfad"].ToString();
                    spiele.Add(spiel);
                }
            }

            return spiele;
        }


        private void BestandAnzeigen()
        {
            // alte Einträge entfernen damit nur verwaltete Spiele angezeigt werden
            SpieleListView.Items.Clear();

            foreach (Spiel spiel in SpieleLaden().OrderBy(s => s.Name))
            {
                ListViewItem item = new ListViewItem(spiel.Name);
                item.Tag = spiel;
                SpieleListView.Items.Add(item);
            }
        }
    }
}
