# Game-Launcher

Universal Game-Launcher ist eine Windows-Anwendung (C#, Windows Forms, .NET 8), die installierte Spiele in einer MySQL-Datenbank verwaltet und startet.

## User Stories

### 1. Bibliothek anzeigen
Als Spieler möchte ich alle meine Spiele in einer Liste sehen.
- Die Spiele werden beim Start aus der Datenbank geladen.
- Die Anzahl der Spiele wird angezeigt.
- Ist die Datenbank nicht erreichbar, erscheint eine Fehlermeldung.

### 2. Spiel hinzufügen
Als Spieler möchte ich ein installiertes Spiel aufnehmen.
- Titel und eine vorhandene .exe-Datei sind Pflicht.
- Dasselbe Programm kann nicht doppelt aufgenommen werden.
- Das neue Spiel erscheint sofort in der Liste.

### 3. Spiel entfernen
Als Spieler möchte ich ein Spiel aus der Bibliothek entfernen.
- Vor dem Entfernen wird nachgefragt.
- Ohne Auswahl erscheint ein Hinweis.
- Das installierte Spiel selbst bleibt erhalten.

### 4. Spiel starten
Als Spieler möchte ich ein Spiel aus dem Launcher starten.
- "Spielen" startet das ausgewählte Programm.
- Fehlt die Datei, erscheint eine Meldung.
- "Zuletzt gespielt" wird aktualisiert.

### 5. Details ansehen
Als Spieler möchte ich die Details eines Spiels sehen.
- Titel, Installationsdatum, zuletzt gespielt, Pfad, Kategorie, Publisher und USK werden angezeigt.
- Wurde das Spiel noch nie gestartet, steht dort "noch nie".
- Ohne Auswahl ist die Anzeige leer.

### 6. Favoriten
Als Spieler möchte ich Spiele als Favorit markieren.
- Der Favorit lässt sich setzen und wieder entfernen.
- Favoriten sind gelb, haben einen Stern und stehen oben.
- Die Markierung bleibt nach einem Neustart erhalten.

### 7. Sortieren
Als Spieler möchte ich meine Spiele sortieren.
- Nach Titel, Installationsdatum, zuletzt gespielt, Kategorie, Publisher oder USK.
- Auf- und absteigend ist möglich.
- Favoriten bleiben oben.

### 8. Suchen
Als Spieler möchte ich ein Spiel über den Titel finden.
- Die Liste filtert während der Eingabe, Groß- und Kleinschreibung ist egal.
- Titel, die mit dem Suchtext anfangen, stehen vor den anderen (Favoriten bleiben oben).
- Ein leeres Suchfeld zeigt alle Spiele.

## Setup
1. Visual Studio 2022 (oder .NET 8 SDK) und XAMPP installieren.
2. MySQL in XAMPP starten.
3. `DatenbankSkript.sql` in phpMyAdmin importieren (legt die Tabelle `spiel` neu an).
4. Zugang: `localhost`, Benutzer `root`, ohne Passwort.
5. `GameLauncher.sln` öffnen und mit F5 starten.

## Teamaufteilung
| Person | Aufgaben |
|---|---|
| Melanie | Details, Favorit, Suche, README, UML-Klassendiagramm |
| Davis | Laden aus der Datenbank, Entfernen, Starten |
| Tanoshii | Datenbankzugriff, Sortieren, Hinzufügen |

[UML-Klassendiagramm](UML-Klassendiagramm.md)