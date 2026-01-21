# Instructions : Corriger la Base de Données

## Problème
La colonne `EstValide` n'existe pas dans la table `Clients`.

## Solution 1 : Ajouter la colonne (Recommandé si vous avez des données)

### Via phpMyAdmin :
1. Ouvrez phpMyAdmin : http://localhost/phpmyadmin
2. Sélectionnez la base de données `GestionSalleSport`
3. Cliquez sur l'onglet "SQL"
4. Exécutez cette commande :

```sql
ALTER TABLE Clients 
ADD COLUMN EstValide BOOLEAN NOT NULL DEFAULT FALSE 
AFTER DateInscription;
```

### Via ligne de commande MySQL :
```bash
mysql -u root -p GestionSalleSport
```

Puis exécutez :
```sql
ALTER TABLE Clients 
ADD COLUMN EstValide BOOLEAN NOT NULL DEFAULT FALSE 
AFTER DateInscription;
```

## Solution 2 : Recréer la base (Si vous n'avez pas de données importantes)

1. Ouvrez phpMyAdmin : http://localhost/phpmyadmin
2. Sélectionnez la base de données `GestionSalleSport`
3. Cliquez sur "Opérations" puis "Supprimer la base de données"
4. Confirmez la suppression
5. Redémarrez l'application - elle recréera automatiquement la base avec toutes les colonnes

## Vérification

Après avoir appliqué la solution, vérifiez que la colonne existe :
```sql
DESCRIBE Clients;
```

Vous devriez voir la colonne `EstValide` dans la liste.

