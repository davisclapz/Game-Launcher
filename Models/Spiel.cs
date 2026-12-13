namespace GameLauncher.Models
{
    // Modellklasse: ein verwaltetes Spiel
    public class Spiel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Pfad { get; set; } = "";
    }
}
