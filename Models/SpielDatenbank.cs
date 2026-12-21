using System.Data;
using MySql.Data.MySqlClient;

namespace GameLauncher.Models
{
    // Alle Zugriffe auf die Datenbank an einer Stelle.
    // Die Form ruft nur diese Methoden auf und schreibt selbst kein SQL.
    public class SpielDatenbank
    {
        private readonly string connectionString = "server=localhost;user id=root;password=;database=gamelauncher";
        // Liest alle Spiele, Favoriten zuerst, sonst alphabetisch
        public List<Spiel> AlleSpieleLaden()
        {
            List<Spiel> spiele = new List<Spiel>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand("SELECT * FROM spiel ORDER BY favorit DESC, name;", connection);
                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                DataTable tabelle = new DataTable();
                adapter.Fill(tabelle);
                // aus jeder Zeile ein Spiel-Objekt machen
                foreach (DataRow zeile in tabelle.Rows)
                {
                    Spiel spiel = new Spiel();
                    spiel.Id = Convert.ToInt32(zeile["id"]);
                    spiel.Name = zeile["name"].ToString() ?? "";
                    spiel.Pfad = zeile["pfad"].ToString() ?? "";
                    spiel.Installationsdatum = Convert.ToDateTime(zeile["installationsdatum"]);
                    // DBNull heißt: noch nie gespielt
                    spiel.ZuletztGespielt = zeile["zuletzt_gespielt"] == DBNull.Value ? null : Convert.ToDateTime(zeile["zuletzt_gespielt"]);
                    spiel.Kategorie = zeile["kategorie"].ToString() ?? "";
                    spiel.Publisher = zeile["publisher"].ToString() ?? "";
                    spiel.Usk = Convert.ToInt32(zeile["usk"]);
                    spiel.Favorit = Convert.ToBoolean(zeile["favorit"]);
                    spiele.Add(spiel);
                }
            }
            return spiele;
        }
        public void SpielHinzufuegen(Spiel spiel)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand(
                    "INSERT INTO spiel (name, pfad, installationsdatum, kategorie, publisher, usk, favorit) " +
                    "VALUES (@name, @pfad, @datum, @kategorie, @publisher, @usk, @favorit);", connection);
                command.Parameters.AddWithValue("@name", spiel.Name);
                command.Parameters.AddWithValue("@pfad", spiel.Pfad);
                command.Parameters.AddWithValue("@datum", spiel.Installationsdatum);
                command.Parameters.AddWithValue("@kategorie", spiel.Kategorie);
                command.Parameters.AddWithValue("@publisher", spiel.Publisher);
                command.Parameters.AddWithValue("@usk", spiel.Usk);
                command.Parameters.AddWithValue("@favorit", spiel.Favorit);
                command.ExecuteNonQuery();
            }
        }
        // Prüft, ob dieses Programm schon in der Bibliothek ist
        public bool PfadVorhanden(string pfad)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM spiel WHERE pfad = @pfad;", connection);
                command.Parameters.AddWithValue("@pfad", pfad);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }
        public void SpielEntfernen(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand("DELETE FROM spiel WHERE id = @id;", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }
        public void FavoritSetzen(int id, bool favorit)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand("UPDATE spiel SET favorit = @favorit WHERE id = @id;", connection);
                command.Parameters.AddWithValue("@favorit", favorit);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }
        // Beim Starten aufrufen, damit "Zuletzt gespielt" stimmt
        public void ZuletztGespieltSetzen(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand("UPDATE spiel SET zuletzt_gespielt = NOW() WHERE id = @id;", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
