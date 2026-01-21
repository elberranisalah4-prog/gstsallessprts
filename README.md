# Gestion Salle de Sport - Application .NET

Application complète de gestion de salle de sport développée avec ASP.NET Core, incluant la gestion des clients, réservations, paiements, plannings, coachs, tarifs et messages.

## Fonctionnalités

### Pour les Administrateurs
- ✅ Gérer les inscriptions des clients
- ✅ Gérer les plannings
- ✅ Gérer les tarifs et abonnements
- ✅ Gérer les paiements
- ✅ Gérer les coachs
- ✅ Gérer les réservations des clients
- ✅ Gérer les horaires de travail du personnel
- ✅ Authentification

### Pour les Clients
- ✅ S'inscrire
- ✅ Consulter les plannings
- ✅ Consulter la liste des coachs
- ✅ Envoyer des messages
- ✅ Accéder aux paiements
- ✅ Réserver une séance
- ✅ Consulter son profil
- ✅ Authentification

### Pour le Personnel
- ✅ Visualiser son profil
- ✅ Consulter les horaires de travail
- ✅ Envoyer des messages à l'administrateur
- ✅ Authentification

## Technologies utilisées

- **.NET 8.0** - Framework principal
- **ASP.NET Core Web API** - API REST
- **Entity Framework Core** - ORM pour la base de données
- **MySQL** - Base de données
- **phpMyAdmin** - Interface d'administration MySQL
- **Swagger** - Documentation de l'API

## Installation et démarrage

### Prérequis
- .NET 8.0 SDK ou supérieur
- MySQL Server (version 8.0 ou supérieure)
- phpMyAdmin (optionnel, pour la gestion de la base de données)
- Visual Studio 2022 ou Visual Studio Code

### Configuration MySQL

1. **Installer MySQL**
   - Télécharger MySQL depuis [mysql.com](https://dev.mysql.com/downloads/mysql/)
   - Installer MySQL Server
   - Noter le mot de passe root (ou créer un utilisateur spécifique)

2. **Installer phpMyAdmin (optionnel mais recommandé)**
   - Installer XAMPP, WAMP, ou MAMP qui inclut phpMyAdmin
   - Ou installer phpMyAdmin séparément
   - Accéder à phpMyAdmin via `http://localhost/phpmyadmin`

3. **Créer la base de données**
   
   **Option 1 : Via phpMyAdmin**
   - Ouvrir phpMyAdmin
   - Cliquer sur "Nouvelle base de données"
   - Nom : `GestionSalleSport`
   - Interclassement : `utf8mb4_unicode_ci`
   - Cliquer sur "Créer"

   **Option 2 : Via ligne de commande MySQL**
   ```sql
   CREATE DATABASE GestionSalleSport CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   ```

4. **Configurer la chaîne de connexion**
   
   Modifier `appsettings.json` avec vos paramètres MySQL :
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=GestionSalleSport;User=root;Password=VOTRE_MOT_DE_PASSE;CharSet=utf8mb4;"
   }
   ```

### Ouvrir le projet dans Visual Studio

**Méthode rapide :**
1. Ouvrir Visual Studio 2022
2. Fichier > Ouvrir > Projet/Solution
3. Sélectionner `GestionSalleSport.API.csproj`
4. Attendre la restauration automatique des packages

📖 **Guide détaillé** : Voir [GUIDE_VISUAL_STUDIO.md](GUIDE_VISUAL_STUDIO.md)

### Étapes d'installation

1. **Restaurer les packages NuGet**
   ```bash
   cd GestionSalleSport.API
   dotnet restore
   ```
   
   Ou dans Visual Studio : Clic droit sur le projet > Restaurer les packages NuGet

2. **Lancer l'application**
   ```bash
   dotnet run
   ```
   
   Ou dans Visual Studio : Appuyer sur **F5** ou cliquer sur le bouton Exécuter
   
   La base de données sera créée automatiquement avec toutes les tables au premier démarrage.

3. **Accéder à l'API**
   - API: `https://localhost:7000` (ou le port configuré)
   - Swagger UI: `https://localhost:7000/swagger`

4. **Accéder à l'interface web**
   - Ouvrir le fichier `wwwroot/index.html` dans un navigateur
   - Modifier l'URL de l'API dans le fichier HTML si nécessaire (variable `API_URL`)

5. **Vérifier la base de données dans phpMyAdmin**
   - Ouvrir phpMyAdmin
   - Sélectionner la base de données `GestionSalleSport`
   - Vous devriez voir toutes les tables créées automatiquement

## Utilisation de l'API

### Authentification

**Connexion:**
```http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "admin@example.com",
  "motDePasse": "password123"
}
```

**Inscription (Client):**
```http
POST /api/Auth/register
Content-Type: application/json

{
  "nom": "Dupont",
  "prenom": "Jean",
  "email": "jean.dupont@example.com",
  "telephone": "0123456789",
  "motDePasse": "password123"
}
```

## Notes importantes

⚠️ **Sécurité**: Cette application utilise une authentification basique. Pour un environnement de production, il est fortement recommandé d'utiliser JWT et le hashage des mots de passe.

