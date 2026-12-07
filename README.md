# P7CreateRestApi

API REST développée avec ASP.NET Core dans le cadre du Projet 7 du parcours Développeur Back-end .NET. La base de données SQL Server est créée avec l'approche Code-First d'Entity Framework Core, et l'accès à l'API est sécurisé par une authentification JWT basée sur Microsoft Identity.

## Table des matières

* Fonctionnalités
* Prérequis
* Installation
* Configuration de la base de données
* Lancement
* Authentification et autorisation
* Tests
* Structure du projet
* Technologies utilisées
* Auteur

### Fonctionnalités
Création de la base de données et des tables à partir des entités (Entity Framework Core, Code-First)
Endpoints REST pour [décrire les ressources gérées : ex. Bids, Trades, Users...]
Authentification par jeton JWT
Gestion des utilisateurs et des rôles avec Microsoft Identity
Tests automatisés dans un projet dédié
### Prérequis
Visual Studio 2022 (ou version ultérieure) avec la charge de travail ASP.NET et développement web
.NET SDK [version utilisée par le projet, ex. 8.0]
SQL Server Developer ou Express 2019
SQL Server Management Studio (SSMS)

Des versions antérieures de SQL Server devraient fonctionner, mais n'ont pas été testées. Le projet est prévu pour SQL Server (pas pour un autre type de base de données).

### Installation
Clone le dépôt :
bash
git clone https://github.com/Bleetzbolt/P7CreateRestApi.git
Ouvre la solution P7CreateRestApi.sln dans Visual Studio.
Restaure les packages NuGet (automatique à l'ouverture, ou clic droit sur la solution → Restaurer les packages NuGet).
Configuration de la base de données

Dans le projet P7CreateRestApi, ouvre le fichier appsettings.json et adapte la chaîne de connexion à ton serveur SQL local :

json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=NOM_DE_TA_BASE;Trusted_Connection=True;MultipleActiveResultSets=true"
}
SQL Server avec instance par défaut : Server=.
SQL Server Express : Server=.\\SQLEXPRESS

En cas de problème de connexion, vérifie d'abord que tu peux te connecter depuis SSMS avec l'authentification Windows.

Crée ensuite la base de données et les tables avec les migrations :

powershell
Dans la Console du Gestionnaire de package (Outils → Gestionnaire de package NuGet)
Update-Database

Si le projet ne contient pas encore de migration, crée-en une d'abord avec Add-Migration InitialCreate.

### Lancement
Clic droit sur le projet P7CreateRestApi → Définir comme projet de démarrage.
Lance l'application avec F5 (avec débogage) ou Ctrl + F5 (sans débogage).
[Si Swagger est activé : ouvre https://localhost:[port]/swagger pour tester les endpoints.]

### Authentification et autorisation

L'API utilise des jetons JWT et Microsoft Identity.

[Crée un utilisateur via l'endpoint d'inscription : POST /...]
[Connecte-toi via POST /... pour obtenir un jeton.]
Ajoute le jeton dans l'en-tête de tes requêtes :
Authorization: Bearer <ton_jeton>

[Précise les rôles existants (ex. Admin, User) et les endpoints qui leur sont réservés.]

### Tests

Les tests se trouvent dans le projet P7CreateRestApi.test. Pour les lancer :

Dans Visual Studio : Test → Explorateur de tests → Exécuter tous les tests
Ou en ligne de commande :
bash
dotnet test
Structure du projet
P7CreateRestApi/

├── P7CreateRestApi.sln

├── P7CreateRestApi/   -Projet API (contrôleurs, entités, configuration)

│   └── appsettings.json

├── P7CreateRestApi.test/      -Projet de tests

├── .gitignore

└── README.md

### Technologies utilisées
* C# / ASP.NET Core
* Entity Framework Core (Code-First)
* SQL Server
* Microsoft Identity
* JWT (JSON Web Token)

### Auteur
Bleetzbolt – @Bleetzbolt 
(Rédigé avec l'aide de Claude.)
