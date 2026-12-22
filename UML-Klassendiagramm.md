# UML-Klassendiagramm

```mermaid
classDiagram
    class Spiel {
        +int Id
        +string Name
        +string Pfad
        +DateTime Installationsdatum
        +DateTime? ZuletztGespielt
        +string Kategorie
        +string Publisher
        +int Usk
        +bool Favorit
    }
    class SpielDatenbank {
        -string connectionString
        +AlleSpieleLaden() List~Spiel~
        +SpielHinzufuegen(Spiel spiel) void
        +PfadVorhanden(string pfad) bool
        +SpielEntfernen(int id) void
        +FavoritSetzen(int id, bool favorit) void
        +ZuletztGespieltSetzen(int id) void
    }
    class SpielSortierung {
        <<static>>
        +string Titel$
        +string Installationsdatum$
        +string ZuletztGespielt$
        +string Kategorie$
        +string Publisher$
        +string Usk$
        +string[] Kriterien$
        +Sortieren(spiele, kriterium, absteigend)$ List~Spiel~
    }
    class MainForm {
        -SpielDatenbank datenbank
        -List~Spiel~ geladeneSpiele
        -BestandAnzeigen() void
        -ListeAnzeigen() void
        -AusgewaehltesSpiel() Spiel?
        -AuswahlAnzeigen() void
        -DetailsErstellen() void
        -FavoritErstellen() void
        -SucheErstellen() void
        -HinzufuegenButton_Click() void
        -EntfernenButton_Click() void
        -SpielenButton_Click() void
        -FavoritButton_Click() void
        -SuchTextBox_TextChanged() void
    }
    class SpielHinzufuegenForm {
        +Spiel? NeuesSpiel
        -DurchsuchenButton_Click() void
        -HinzufuegenButton_Click() void
        -FehlerZeigen(string text, Control feld) void
    }
    class Form

    Form <|-- MainForm
    Form <|-- SpielHinzufuegenForm
    MainForm *-- "1" SpielDatenbank
    MainForm o-- "0..*" Spiel
    MainForm ..> SpielSortierung : sortiert mit
    MainForm ..> SpielHinzufuegenForm : öffnet
    SpielDatenbank ..> Spiel : lädt und speichert
    SpielHinzufuegenForm ..> Spiel : erzeugt
```