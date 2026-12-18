

# Gestion de bibliothèque

## Présentation du projet

Ce projet est une application de gestion de bibliothèque développée avec .NET MAUI et Entity Framework Core.

L'application permet de gérer les auteurs, les livres, les catégories et les éditeurs à partir d'une interface graphique.

## Fonctionnalités

- Ajouter, afficher, modifier et supprimer des auteurs.
- Gérer les livres.
- Gérer les catégories et les éditeurs.
- Effectuer une recherche multicritère des livres.
- Vérifier les champs obligatoires et les doublons.
- Confirmer la suppression d'un auteur.
- Trier les auteurs par ordre alphabétique.

## Technologies utilisées

- C#
- .NET MAUI
- XAML
- Entity Framework Core
- SQL Server LocalDB
- Visual Studio 2026
- Git et GitHub

## Installation

1. Installer Visual Studio avec la charge de travail .NET MAUI.
2. Installer SQL Server LocalDB.
3. Cloner le dépôt :

   git clone https://github.com/oussamabsl/examen_3.git

4. Ouvrir le fichier examen_3.slnx dans Visual Studio.
5. Restaurer les packages NuGet.
6. Ouvrir la console du gestionnaire de packages.
7. Exécuter la commande Update-Database.

## Exécution

1. Sélectionner Windows Machine.
2. Compiler le projet.
3. Appuyer sur F5 pour démarrer l'application.

## Base de données

La base de données est gérée avec Entity Framework Core
et l'approche Code First.

Les principales entités sont :

- Auteur
- Livre
- Categorie
- Editeur
- LivreCategorie
- FicheDetail

## Travail collaboratif

Chaque membre travaille sur une branche personnelle,
effectue ses commits et crée une Pull Request pour
intégrer ses modifications dans la branche principale.

## Objectif pédagogique

Ce projet permet de mettre en pratique le développement
d'applications, la gestion de bases de données et le
travail collaboratif avec Git et GitHub.
