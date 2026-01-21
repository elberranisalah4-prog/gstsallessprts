# Instructions MySQL et phpMyAdmin

## Installation de MySQL

### Windows
1. Télécharger MySQL Installer depuis [mysql.com](https://dev.mysql.com/downloads/installer/)
2. Choisir "MySQL Server" et "MySQL Workbench" (optionnel)
3. Pendant l'installation, noter le mot de passe root
4. Vérifier que le service MySQL est démarré dans les Services Windows

### Linux (Ubuntu/Debian)
```bash
sudo apt update
sudo apt install mysql-server
sudo mysql_secure_installation
```

### macOS
```bash
brew install mysql
brew services start mysql
```

## Installation de phpMyAdmin

### Avec XAMPP (Windows/Mac/Linux)
1. Télécharger XAMPP depuis [apachefriends.org](https://www.apachefriends.org/)
2. Installer XAMPP
3. Démarrer Apache et MySQL depuis le panneau de contrôle XAMPP
4. Accéder à phpMyAdmin : `http://localhost/phpmyadmin`

### Avec WAMP (Windows uniquement)
1. Télécharger WAMP depuis [wampserver.com](https://www.wampserver.com/)
2. Installer WAMP
3. Démarrer WAMP
4. Accéder à phpMyAdmin : `http://localhost/phpmyadmin`

### Installation manuelle
```bash
# Ubuntu/Debian
sudo apt install phpmyadmin

# macOS
brew install phpmyadmin
```

## Configuration de la base de données

### 1. Créer la base de données via phpMyAdmin

1. Ouvrir phpMyAdmin (`http://localhost/phpmyadmin`)
2. Cliquer sur "Nouvelle base de données" dans le menu de gauche
3. Entrer le nom : `GestionSalleSport`
4. Choisir l'interclassement : `utf8mb4_unicode_ci`
5. Cliquer sur "Créer"

### 2. Créer la base de données via ligne de commande

```bash
mysql -u root -p
```

Puis dans MySQL :
```sql
CREATE DATABASE GestionSalleSport CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
EXIT;
```

### 3. Configurer la chaîne de connexion

Éditer `appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=GestionSalleSport;User=root;Password=VOTRE_MOT_DE_PASSE;CharSet=utf8mb4;"
  }
}
```

**Important :** Remplacez `VOTRE_MOT_DE_PASSE` par votre mot de passe MySQL root.

### 4. Créer un utilisateur dédié (recommandé pour la production)

```sql
CREATE USER 'gestion_sport'@'localhost' IDENTIFIED BY 'mot_de_passe_securise';
GRANT ALL PRIVILEGES ON GestionSalleSport.* TO 'gestion_sport'@'localhost';
FLUSH PRIVILEGES;
```

Puis utiliser cette chaîne de connexion :
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=GestionSalleSport;User=gestion_sport;Password=mot_de_passe_securise;CharSet=utf8mb4;"
```

## Vérification

1. Lancer l'application .NET :
   ```bash
   dotnet run
   ```

2. L'application créera automatiquement toutes les tables au premier démarrage.

3. Vérifier dans phpMyAdmin :
   - Ouvrir phpMyAdmin
   - Sélectionner la base `GestionSalleSport`
   - Vous devriez voir les tables suivantes :
     - `Clients`
     - `Reservations`
     - `Paiements`
     - `Administrateurs`
     - `Personnels`
     - `Plannings`
     - `Coachs`
     - `Tarifs`
     - `Abonnements`
     - `Messages`
     - `HorairesTravail`

## Dépannage

### Erreur de connexion
- Vérifier que MySQL est démarré
- Vérifier le mot de passe dans `appsettings.json`
- Vérifier que le port 3306 n'est pas bloqué par le firewall

### Erreur de charset
- S'assurer que la base de données utilise `utf8mb4`
- Vérifier la chaîne de connexion inclut `CharSet=utf8mb4`

### Tables non créées
- Vérifier les logs de l'application
- Vérifier les permissions de l'utilisateur MySQL
- Essayer de créer manuellement une table pour tester la connexion

