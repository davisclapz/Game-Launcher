using GameLauncher.Models;

namespace GameLauncher.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            BestandAnzeigen();
        }

        // liefert alle verwalteten Spiele
        private List<Spiel> SpieleLaden()
        {
            List<Spiel> spiele = new List<Spiel>();
            spiele.Add(new Spiel { Id = 1, Name = "BiG D Mansion 2", Pfad = @"C:\Spiele\BDM\bdm.exe" });
            spiele.Add(new Spiel { Id = 2, Name = "Roblox", Pfad = @"C:\Spiele\Robloxx\rob.exe" });
            spiele.Add(new Spiel { Id = 3, Name = "Fortnite", Pfad = @"C:\Spiele\Fortnitee\fn.exe" });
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
