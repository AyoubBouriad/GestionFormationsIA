# GestionFormationsIA

Projet universitaire d’examen développé avec ASP.NET Core MVC. GestionFormationsIA est une plateforme de gestion des formations avec formateur IA : catalogue public, espace apprenant, administration complète, contenus pédagogiques, quiz évalués côté serveur et conversation vocale Anam.

## Fonctionnalités

- Inscription et connexion avec ASP.NET Core Identity.
- Rôles `Administrateur`, `Formateur` et `Apprenant`; toute inscription publique reçoit le rôle Apprenant.
- Tableau de bord administrateur avec les compteurs des catégories, formateurs, formations, modules, cours, exercices, quiz, apprenants et inscriptions.
- CRUD complet des catégories, formateurs, formations, modules et contenus pédagogiques.
- Gestion des questions, réponses multiples et réponse correcte des quiz.
- Catalogue, inscription unique à une formation, pages distinctes « Mes formations » et « Mon espace », lecture des cours et exercices.
- Quiz apprenant avec résultat immédiat.
- Formateur IA vocal Anam intégré directement dans la page avec un état de repli explicite.
- Validation serveur/client, anti-CSRF et contrôle d’accès par rôle.
- Données de démonstration créées automatiquement.

## Technologies

.NET 9, ASP.NET Core MVC, C#, Entity Framework Core 9, ASP.NET Core Identity, SQL Server, Bootstrap 5, Docker et Git.

## Structure

```text
GestionFormationsIA/
├── GestionFormationsIA.sln
├── src/GestionFormationsIA.Web/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   ├── Views/
│   └── wwwroot/
├── Dockerfile
├── railway.toml
├── .dockerignore
└── .gitignore
```

## Prérequis

- SDK .NET 9
- SQL Server ou SQL Server Express
- Git
- Docker (facultatif)

## Installation locale

```powershell
git clone <url-du-depot>
cd GestionFormationsIA
dotnet restore
dotnet ef database update --project src/GestionFormationsIA.Web --startup-project src/GestionFormationsIA.Web
dotnet run --project src/GestionFormationsIA.Web
```

Par défaut, `appsettings.json` cible `Server=.\\SQLEXPRESS` avec l’authentification Windows. Pour une autre instance, créez un fichier `appsettings.Local.json` non suivi ou utilisez la variable :

```powershell
$env:ConnectionStrings__DefaultConnection="Server=localhost;Database=GestionFormationsIA;User Id=sa;Password=VOTRE_MOT_DE_PASSE;TrustServerCertificate=True"
```

Les migrations sont aussi appliquées automatiquement au démarrage.

Pour un contrôle ponctuel sans SQL Server (tests locaux uniquement), il est possible de lancer avec `UseInMemoryDatabase=true`. Ce mode ne remplace pas SQL Server et ne doit pas être utilisé en production.

## Comptes de démonstration

| Profil | Nom affiché | Email | Mot de passe | Rôle |
|---|---|---|---|---|
| Administration | Admin Test | `admin@test.local` | `Admin123!` | Administrateur |
| Apprentissage | Apprenant Test | `apprenant@test.local` | `Test123!` | Apprenant |
| Formation | Formateur Test 1 | `formateur@test.local` | `Test123!` | Formateur |

Ces comptes sont créés automatiquement sans doublon au démarrage. Ils sont uniquement destinés à la démonstration académique et doivent être remplacés avant tout usage réel.

L’administration est accessible à l’adresse `/Admin` avec le compte Administrateur. L’espace personnel de l’apprenant se trouve sur `/Learner/Space`, séparément de `/Learner/MyCourses`.

## Formateur IA Anam

La page d’un module inscrit embarque directement le composant web `anam-agent` en mode `layout="inline"`. Il remplit son conteneur pédagogique et ne crée aucun bouton flottant. Aucun secret ni clé API n’est envoyé au navigateur : l’application ne transmet que l’identifiant public de l’agent configuré.

Variables disponibles :

```text
Anam__Enabled=true
Anam__AgentId=63083fed-b308-4b77-a02e-f8f603a0dd46
```

L’Agent ID public officiel est déjà présent dans `appsettings.json`; aucune clé API n’est requise ou stockée pour le widget Embed. Pour la conversation vocale, utilisez HTTPS puis accordez l’accès au microphone dans le navigateur. Si le composant ou sa configuration est indisponible, la page conserve les informations du module et affiche un message d’erreur clair.

Pendant un test ponctuel, l’option Anam `Allow everywhere` peut être activée. Après les tests, désactivez-la et autorisez uniquement les origines exactes :

- `https://localhost:7245`
- le futur domaine HTTPS Railway de l’application

Le plan gratuit Anam est soumis aux quotas de sessions, de durée et de consommation affichés dans le compte Anam. Ces limites peuvent évoluer : consultez le tableau de bord Anam avant une démonstration et prévoyez une connexion Internet stable.

## Commandes utiles

```powershell
dotnet restore
dotnet build
dotnet ef migrations list --project src/GestionFormationsIA.Web --startup-project src/GestionFormationsIA.Web
dotnet ef database update --project src/GestionFormationsIA.Web --startup-project src/GestionFormationsIA.Web
dotnet run --project src/GestionFormationsIA.Web --launch-profile https
```

Ouvrez ensuite `https://localhost:7245`. Le navigateur doit faire confiance au certificat de développement .NET et autoriser le microphone pour démarrer la conversation Anam.

## Docker

```powershell
docker build -t gestion-formations-ia .
docker run --rm -p 8080:8080 `
  -v gestion-formations-data:/app/data `
  gestion-formations-ia
```

Le conteneur utilise automatiquement SQLite dans `/app/data` en environnement Production et lit le port dans `PORT`. Le volume conserve la base ainsi que les clés de protection des cookies d’authentification entre les redémarrages du conteneur.

## Déploiement Railway

1. Envoyez le dépôt sur GitHub puis créez un service Railway depuis ce dépôt.
2. Railway détecte `Dockerfile` via `railway.toml`.
3. Aucune variable de connexion SQL Server n’est nécessaire : l’environnement Production sélectionne automatiquement SQLite dans `/app/data`.
4. Pour conserver les données entre les redéploiements, ajoutez un volume Railway monté sur `/app/data`.
5. L’identifiant public Anam est déjà configuré. Autorisez simplement le domaine HTTPS public Railway dans le tableau de bord Anam.
6. Railway fournit `PORT`; l’application écoute automatiquement sur cette valeur.

Le mode Development local reste inchangé et continue d’utiliser SQL Server Express via `DefaultConnection`.

## Git

```powershell
git init
git add .
git commit -m "Initialisation de GestionFormationsIA"
git branch -M main
git remote add origin <url-du-depot>
git push -u origin main
```

Les dossiers `bin`, `obj`, fichiers locaux, bases, journaux et secrets sont ignorés.

## Captures d’écran à ajouter

- [ ] Page d’accueil et catalogue
- [ ] Tableau de bord administrateur
- [ ] Détail d’une formation et modules
- [ ] Quiz et résultat
- [ ] Formateur IA Anam en conversation vocale
