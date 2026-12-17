-- =============================================================
-- Script SQL de préparation (donné dans l'énoncé du TP)
-- =============================================================

-- Création de la base de données (à exécuter sous postgres)
CREATE DATABASE dbact;

-- Se connecter à dbact, puis exécuter :
CREATE SCHEMA IF NOT EXISTS act;

CREATE TABLE act.activite (
    id SERIAL PRIMARY KEY,
    nomcat VARCHAR(60) NOT NULL,
    datedeb DATE NOT NULL,
    datefin DATE NOT NULL
);

-- Jeu de données d'essai
INSERT INTO act.activite (nomcat, datedeb, datefin) VALUES
('Développement Logiciel', '2026-01-10', '2026-03-15'),
('Administration Réseau', '2026-02-01', '2026-04-30'),
('Sécurité Informatique', '2026-05-05', '2026-06-20');
