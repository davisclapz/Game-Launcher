CREATE DATABASE IF NOT EXISTS gamelauncher;
USE gamelauncher;

CREATE TABLE spiel (
  id   INT AUTO_INCREMENT PRIMARY KEY,
  name VARCHAR(100) NOT NULL,
  pfad VARCHAR(255) NOT NULL
);

INSERT INTO spiel (name, pfad) VALUES
  ('Warzone',  'C:\\Spiele\\Warzone.exe'),
  ('Fortnite', 'C:\\Spiele\\fn.exe'),
  ('FIFA18',  'C:\\Spiele\\Fifa.exe'),
  ('NinjaStorm4', 'C:\\Spiele\\Nsm.exe');