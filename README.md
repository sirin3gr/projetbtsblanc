# GSB Ordonnance

Application de bureau (C# WinForms) pour gérer les **patients** et leurs **ordonnances** au sein du laboratoire GSB. Projet de 1re année de BTS SIO option SLAM.

> 🎬 **Vidéo de démonstration** (environ 8 minutes) : [https://youtu.be/ZSoyX_AigUk](https://youtu.be/ZSoyX_AigUk)

## Ce que fait l'application

- **Connexion** à l'application.
- **Patients** : liste, recherche par nom, filtre par allergie, création, modification (double-clic) et suppression avec confirmation. La suppression est refusée si le patient a des ordonnances.
- **Fiche patient** : identité, âge, allergies et historique des ordonnances avec le médecin prescripteur.
- **Ordonnances** : choix du médecin, ajout de médicaments avec dosage, unité et durée du traitement, retrait d'une ligne, enregistrement atomique (tout ou rien).
- **Sécurité médicale** : une alerte bloque l'ajout d'un médicament dont une molécule correspond à une allergie du patient.
- **Gestion des ordonnances** : consultation des lignes de prescription (posologie, durée) et suppression d'une ordonnance.

## Technologies

| Élément | Choix |
|---|---|
| Langage / interface | C# (.NET 10), Windows Forms |
| Base de données | MySQL 8 dans Docker, phpMyAdmin pour la consulter |
| Accès aux données | MySql.Data (ADO.NET), requêtes paramétrées |
| Architecture | Models, Views, Controllers et DataAccess (DAO) |

## Lancer le projet

Prérequis : Docker Desktop, Visual Studio avec la charge de travail « Développement .NET Desktop ».

1. **Démarrer la base** depuis le dossier qui contient `docker-compose.yml` :
   ```
   cd projetbtsblanc
   docker compose up -d
   ```
   Au premier lancement, MySQL met 20 à 30 secondes à créer la base à partir de `01-init.sql`.
2. **Ouvrir** `projetbtsblanc.slnx` dans Visual Studio (restaurer les packages NuGet si demandé), puis appuyer sur **F5**.
3. **Se connecter** avec `admin` / `admin` (compte de démonstration).

Pour éteindre : `docker compose stop`. Éviter `docker compose down -v`, qui supprime les données.

phpMyAdmin : http://localhost:8080 (`gsb` / `gsbpass`, base `gsb_ordonnances`).

## Base de données

9 tables : `PATIENT`, `MEDECIN`, `MEDICAMENT`, `ALLERGIE`, `MOLECULE`, `ORDONNANCE`, `CONTENIR` (lignes de prescription), `ETRE_ALLERGIQUE` et `CONTENIR_MOLECULE`. Le script `01-init.sql` crée la structure et un jeu de test (patients Marie DUPONT et Jean LEROY, deux médecins, deux médicaments, une ordonnance).

## Structure du projet

```
projetbtsblanc/
├── Models/        classes métier (Patient, Medecin, Medicament, Molecule, Ordonnance…)
├── Views/         fenêtres Windows Forms
├── Controllers/   lien entre les fenêtres et la base
├── DataAccess/    requêtes SQL (DAO) et connexion
├── 01-init.sql    création et jeu de test de la base
└── docker-compose.yml
```

## Sécurité et qualité

- Toutes les requêtes utilisant une saisie sont **paramétrées** (protection contre l'injection SQL).
- L'enregistrement d'une ordonnance utilise une **transaction** (validation ou annulation complète).
- Clés étrangères : on ne supprime pas un patient ou un médecin qui a des ordonnances.
- Le n° de sécurité sociale est contrôlé (13 chiffres) et unique.

## Limites connues

- La connexion `admin` / `admin` est un compte de démonstration codé en dur : une version finale utiliserait les médecins de la base avec un mot de passe haché (bcrypt).

## Auteure

Sirine Grich, BTS SIO option SLAM.
