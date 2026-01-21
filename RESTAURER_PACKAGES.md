# Comment restaurer les packages NuGet

Si Visual Studio n'a pas restauré automatiquement les packages, suivez ces étapes :

## Méthode 1 : Dans Visual Studio (Recommandé)

1. **Clic droit sur le projet** `GestionSalleSport.API` dans l'Explorateur de solutions
2. Sélectionner **"Restaurer les packages NuGet"**
3. Attendre que la restauration se termine (barre de progression en bas)

## Méthode 2 : Via le Gestionnaire de packages NuGet

1. **Clic droit sur le projet** dans l'Explorateur de solutions
2. Sélectionner **"Gérer les packages NuGet..."**
3. Aller dans l'onglet **"Installé"**
4. Vérifier que les packages suivants sont présents :
   - Microsoft.EntityFrameworkCore (8.0.0)
   - Pomelo.EntityFrameworkCore.MySql (8.0.0)
   - Microsoft.EntityFrameworkCore.Tools (8.0.0)
   - Swashbuckle.AspNetCore (6.5.0)

Si des packages manquent, les installer depuis l'onglet **"Parcourir"**

## Méthode 3 : Via la ligne de commande

1. Ouvrir le **Terminal** dans Visual Studio (Affichage > Terminal)
2. Naviguer vers le dossier du projet :
   ```powershell
   cd GestionSalleSport.API
   ```
3. Exécuter :
   ```powershell
   dotnet restore
   ```

## Méthode 4 : Nettoyer et restaurer

Si la restauration échoue :

1. **Nettoyer la solution** : Générer > Nettoyer la solution
2. **Fermer Visual Studio**
3. **Supprimer les dossiers** :
   - `bin/`
   - `obj/`
4. **Rouvrir Visual Studio**
5. **Restaurer les packages** : Clic droit sur le projet > Restaurer les packages NuGet

## Vérification

Après la restauration, vous devriez voir :
- ✅ Aucune erreur dans la liste d'erreurs
- ✅ Les références NuGet visibles dans l'Explorateur de solutions sous "Dépendances > Packages"
- ✅ Le projet se compile sans erreur

## Erreurs courantes

### "Impossible de restaurer les packages"
- Vérifier la connexion Internet
- Vérifier les paramètres NuGet : Outils > Options > Gestionnaire de packages NuGet > Sources de packages

### "Package non trouvé"
- Vérifier que la source nuget.org est activée
- Essayer de mettre à jour les packages : Outils > Gestionnaire de packages NuGet > Gérer les packages NuGet pour la solution > Mettre à jour

