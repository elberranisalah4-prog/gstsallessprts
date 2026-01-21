# Guide : Ouvrir le projet dans Visual Studio

## Méthode 1 : Ouvrir directement le fichier .csproj

1. **Ouvrir Visual Studio 2022** (ou version supérieure)

2. **Cliquer sur "Ouvrir un projet ou une solution"** sur l'écran d'accueil
   - Ou aller dans **Fichier > Ouvrir > Projet/Solution**

3. **Naviguer vers le dossier du projet**
   - Aller dans le dossier `GestionSalleSport.API`
   - Sélectionner le fichier `GestionSalleSport.API.csproj`
   - Cliquer sur **Ouvrir**

4. **Attendre la restauration des packages**
   - Visual Studio va automatiquement restaurer les packages NuGet
   - Cela peut prendre quelques minutes la première fois

## Méthode 2 : Ouvrir depuis l'Explorateur de fichiers

1. **Naviguer vers le dossier du projet** dans l'Explorateur Windows

2. **Double-cliquer sur le fichier** `GestionSalleSport.API.csproj`
   - Cela ouvrira automatiquement le projet dans Visual Studio

## Méthode 3 : Ouvrir depuis la ligne de commande

1. **Ouvrir PowerShell ou Invite de commandes**

2. **Naviguer vers le dossier du projet**
   ```powershell
   cd chemin\vers\GestionSalleSport.API
   ```

3. **Ouvrir avec Visual Studio**
   ```powershell
   start GestionSalleSport.API.csproj
   ```

## Configuration initiale

### 1. Vérifier la restauration des packages

Une fois le projet ouvert :
- Visual Studio devrait automatiquement restaurer les packages NuGet
- Si ce n'est pas le cas, cliquer droit sur le projet dans l'Explorateur de solutions
- Sélectionner **Restaurer les packages NuGet**

### 2. Configurer la base de données MySQL

1. **Ouvrir `appsettings.json`** dans l'Explorateur de solutions

2. **Modifier la chaîne de connexion** :
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=GestionSalleSport;User=root;Password=VOTRE_MOT_DE_PASSE;CharSet=utf8mb4;"
   }
   ```
   Remplacez `VOTRE_MOT_DE_PASSE` par votre mot de passe MySQL

### 3. Vérifier que MySQL est démarré

- Assurez-vous que le service MySQL est en cours d'exécution
- Vous pouvez vérifier dans les Services Windows ou via XAMPP/WAMP

## Lancer l'application

### Option 1 : Depuis Visual Studio

1. **Appuyer sur F5** ou cliquer sur le bouton **Exécuter** (flèche verte)
   - L'application va se compiler et démarrer
   - Un navigateur s'ouvrira automatiquement sur Swagger

2. **Ou utiliser Ctrl+F5** pour lancer sans débogage

### Option 2 : Depuis le terminal intégré

1. **Ouvrir le Terminal** dans Visual Studio (Affichage > Terminal)

2. **Exécuter la commande** :
   ```bash
   dotnet run
   ```

## Accéder à l'application

Une fois l'application lancée :

- **Swagger UI** : `https://localhost:7000/swagger` (ou le port affiché dans la console)
- **API** : `https://localhost:7000/api`

## Interface web

Pour utiliser l'interface web :

1. **Ouvrir le fichier** `wwwroot/index.html` dans un navigateur
2. **Modifier l'URL de l'API** dans le fichier HTML si nécessaire :
   - Chercher la ligne : `const API_URL = 'https://localhost:7000/api';`
   - Ajuster le port si différent

## Dépannage

### Erreur : "Impossible de restaurer les packages"
- Vérifier la connexion Internet
- Vérifier que NuGet est configuré correctement
- Essayer : Outils > Gestionnaire de packages NuGet > Paramètres > Sources de packages

### Erreur : "MySQL non trouvé"
- Vérifier que MySQL est installé et démarré
- Vérifier la chaîne de connexion dans `appsettings.json`
- Vérifier que le port 3306 n'est pas bloqué

### Erreur : "Port déjà utilisé"
- Changer le port dans `Properties/launchSettings.json`
- Ou arrêter l'autre application qui utilise le port

### L'application ne démarre pas
- Vérifier les logs dans la fenêtre Sortie de Visual Studio
- Vérifier que tous les packages NuGet sont installés
- Essayer de nettoyer et reconstruire : Générer > Nettoyer la solution, puis Générer > Régénérer la solution

## Structure du projet dans Visual Studio

Une fois ouvert, vous devriez voir :

```
GestionSalleSport.API
├── Controllers/
│   ├── AuthController.cs
│   ├── ClientsController.cs
│   ├── ReservationsController.cs
│   └── ...
├── Models/
│   ├── Client.cs
│   ├── Reservation.cs
│   └── ...
├── Data/
│   └── ApplicationDbContext.cs
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── Program.cs
└── GestionSalleSport.API.csproj
```

## Astuces Visual Studio

- **IntelliSense** : Appuyer sur Ctrl+Espace pour l'auto-complétion
- **Recherche rapide** : Ctrl+Q pour rechercher des commandes
- **Explorateur de solutions** : Ctrl+Alt+L
- **Fenêtre Sortie** : Affichage > Sortie (pour voir les logs)
- **Gestionnaire de packages NuGet** : Clic droit sur le projet > Gérer les packages NuGet

