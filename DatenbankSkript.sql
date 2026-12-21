CREATE DATABASE IF NOT EXISTS gamelauncher;
USE gamelauncher;

-- Achtung: löscht die alte Tabelle samt Daten und legt sie neu an
DROP TABLE IF EXISTS spiel;

CREATE TABLE spiel (
  id                 INT AUTO_INCREMENT PRIMARY KEY,
  name               VARCHAR(100) NOT NULL,
  pfad               VARCHAR(255) NOT NULL,
  installationsdatum DATE         NOT NULL,
  zuletzt_gespielt   DATETIME     NULL,
  kategorie          VARCHAR(50)  NOT NULL DEFAULT '',
  publisher          VARCHAR(100) NOT NULL DEFAULT '',
  usk                INT          NOT NULL DEFAULT 0,
  favorit            BOOLEAN      NOT NULL DEFAULT FALSE,
  -- jedes Programm nur einmal in der Bibliothek
  UNIQUE (pfad)
);

-- Testdaten: Programme, die es auf jedem Windows-PC gibt, damit "Spiel starten" testbar ist
INSERT INTO spiel (name, pfad, installationsdatum, zuletzt_gespielt, kategorie, publisher, usk, favorit) VALUES
  ('Editor',       'C:\\Windows\\System32\\notepad.exe', '2024-03-12', '2026-12-18 20:15:00', 'Tool',     'Microsoft', 0,  FALSE),
  ('Paint',        'C:\\Windows\\System32\\mspaint.exe', '2025-01-05', NULL,                  'Kreativ',  'Microsoft', 0,  TRUE),
  ('Rechner',      'C:\\Windows\\System32\\calc.exe',    '2023-11-30', '2026-12-01 17:40:00', 'Tool',     'Microsoft', 0,  FALSE),
  ('Eingabeaufforderung', 'C:\\Windows\\System32\\cmd.exe', '2022-08-19', NULL,               'Shooter',  'Microsoft', 18, FALSE);
