-- Script SQL pour ajouter la colonne EstValide à la table Clients
-- Exécutez ce script dans phpMyAdmin ou MySQL

USE GestionSalleSport;

-- Ajouter la colonne EstValide si elle n'existe pas
ALTER TABLE Clients 
ADD COLUMN EstValide BOOLEAN NOT NULL DEFAULT FALSE 
AFTER DateInscription;

-- Vérifier que la colonne a été ajoutée
DESCRIBE Clients;

