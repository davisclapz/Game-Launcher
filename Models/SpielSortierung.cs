namespace GameLauncher.Models
{
    // Sortiert die geladenen Spiele nach einem Detail (User Story 7).
    // Sortiert wird in C# und nicht per SQL, damit kein Spaltenname in ein SQL-Statement geschrieben werden muss.
    public static class SpielSortierung
    {
        public const string Titel = "Titel";
        public const string Installationsdatum = "Installationsdatum";
        public const string ZuletztGespielt = "Zuletzt gespielt";
        public const string Kategorie = "Kategorie";
        public const string Publisher = "Publisher";
        public const string Usk = "USK-Einstufung";
        // Reihenfolge, in der die Kriterien in der ComboBox stehen
        public static readonly string[] Kriterien = { Titel, Installationsdatum, ZuletztGespielt, Kategorie, Publisher, Usk };
        // Favoriten bleiben immer oben (User Story 6), sortiert wird innerhalb der Favoriten und innerhalb der übrigen Spiele
        public static List<Spiel> Sortieren(IEnumerable<Spiel> spiele, string kriterium, bool absteigend)
        {
            List<Spiel> sortiert;
            switch (kriterium)
            {
                case Installationsdatum:
                    sortiert = absteigend ? spiele.OrderByDescending(s => s.Installationsdatum).ToList() : spiele.OrderBy(s => s.Installationsdatum).ToList();
                    break;
                case ZuletztGespielt:
                    // noch nie gespielt (null) gilt als ältester Wert
                    sortiert = absteigend ? spiele.OrderByDescending(s => s.ZuletztGespielt).ToList() : spiele.OrderBy(s => s.ZuletztGespielt).ToList();
                    break;
                case Kategorie:
                    sortiert = absteigend ? spiele.OrderByDescending(s => s.Kategorie).ToList() : spiele.OrderBy(s => s.Kategorie).ToList();
                    break;
                case Publisher:
                    sortiert = absteigend ? spiele.OrderByDescending(s => s.Publisher).ToList() : spiele.OrderBy(s => s.Publisher).ToList();
                    break;
                case Usk:
                    sortiert = absteigend ? spiele.OrderByDescending(s => s.Usk).ToList() : spiele.OrderBy(s => s.Usk).ToList();
                    break;
                default:
                    sortiert = absteigend ? spiele.OrderByDescending(s => s.Name).ToList() : spiele.OrderBy(s => s.Name).ToList();
                    break;
            }
            // OrderBy ist stabil: die Reihenfolge von oben bleibt innerhalb der Favoriten und der übrigen Spiele erhalten
            return sortiert.OrderByDescending(s => s.Favorit).ToList();
        }
    }
}
