namespace GameLauncher.Models
{
    // Modellklasse: ein verwaltetes Spiel, entspricht einer Zeile der Tabelle "spiel"
    public class Spiel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Pfad { get; set; } = "";
        public DateTime Installationsdatum { get; set; }
        public DateTime? ZuletztGespielt { get; set; } // null = noch nie gespielt
        public string Kategorie { get; set; } = "";
        public string Publisher { get; set; } = "";
        public int Usk { get; set; }
        public bool Favorit { get; set; }
    }
}
