-- Script SQL pour créer la table Salles si elle n'existe pas
-- Exécutez ce script dans phpMyAdmin ou MySQL si vous avez une erreur de table manquante

USE GestionSalleSport;

-- Créer la table Salles
CREATE TABLE IF NOT EXISTS Salles (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nom VARCHAR(200) NOT NULL,
    Description VARCHAR(500),
    Capacite INT NOT NULL,
    TypeSalle VARCHAR(100),
    EstDisponible BOOLEAN NOT NULL DEFAULT TRUE,
    PrixParHeure DECIMAL(18, 2),
    AdministrateurId INT,
    FOREIGN KEY (AdministrateurId) REFERENCES Administrateurs(Id) ON DELETE SET NULL
);

-- Ajouter la colonne MotDePasse à la table Coachs si elle n'existe pas
ALTER TABLE Coachs 
ADD COLUMN IF NOT EXISTS MotDePasse VARCHAR(255) AFTER EstActif;

-- Ajouter la colonne SalleId à la table Reservations si elle n'existe pas
ALTER TABLE Reservations 
ADD COLUMN IF NOT EXISTS SalleId INT AFTER AdministrateurId;

-- Ajouter la clé étrangère pour SalleId si elle n'existe pas
-- Note: D'abord vérifier que la table Salles existe
-- ALTER TABLE Reservations 
-- ADD CONSTRAINT FK_Reservations_Salle 
-- FOREIGN KEY (SalleId) REFERENCES Salles(Id) ON DELETE RESTRICT;

