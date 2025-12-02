# Structure du Projet EcoTrack

```
EcoTrack/
│
├── 📁 Models/                          # Modèles de données
│   ├── User.cs                         # Utilisateur
│   ├── Activity.cs                     # Activité écologique
│   ├── Badge.cs                        # Badge et UserBadge
│   ├── Challenge.cs                    # Défi et UserChallenge
│   └── Recommendation.cs               # Recommandation et UserRecommendation
│
├── 📁 ViewModels/                      # Logique de présentation (MVVM)
│   ├── LoginViewModel.cs               # Connexion
│   ├── RegisterViewModel.cs            # Inscription
│   ├── DashboardViewModel.cs           # Tableau de bord
│   ├── AddActivityViewModel.cs         # Ajout d'activité
│   └── BadgesViewModel.cs              # Gestion des badges
│
├── 📁 Views/                           # Interfaces utilisateur (XAML)
│   ├── LoginPage.xaml                  # Page de connexion
│   ├── LoginPage.xaml.cs               # Code-behind
│   ├── RegisterPage.xaml               # Page d'inscription
│   ├── RegisterPage.xaml.cs
│   ├── DashboardPage.xaml              # Tableau de bord principal
│   ├── DashboardPage.xaml.cs
│   ├── AddActivityPage.xaml            # Ajout d'activité
│   ├── AddActivityPage.xaml.cs
│   ├── BadgesPage.xaml                 # Gestion des badges
│   └── BadgesPage.xaml.cs
│
├── 📁 Services/                        # Logique métier
│   ├── AuthService.cs                  # Authentification
│   ├── DatabaseService.cs              # Initialisation DB
│   ├── ActivityService.cs              # Gestion des activités
│   ├── CarbonCalculationService.cs     # Calcul empreinte carbone
│   ├── GamificationService.cs          # Badges, XP, niveaux
│   └── RecommendationService.cs        # Recommandations personnalisées
│
├── 📁 Data/                            # Accès aux données
│   └── EcoTrackContext.cs              # Context Entity Framework
│
├── 📁 Platforms/                       # Code spécifique aux plateformes
│   ├── 📁 Android/
│   │   ├── MainActivity.cs
│   │   ├── MainApplication.cs
│   │   └── AndroidManifest.xml
│   └── 📁 iOS/
│       ├── AppDelegate.cs
│       └── Program.cs
│
├── 📁 Resources/                       # Ressources
│   ├── 📁 Styles/
│   │   ├── Colors.xaml                 # Couleurs
│   │   └── Styles.xaml                 # Styles globaux
│   ├── 📁 Fonts/                       # Polices personnalisées
│   ├── 📁 Images/                      # Images et icônes
│   └── 📁 AppIcon/                     # Icône de l'app
│
├── App.xaml                            # Application principale (XAML)
├── App.xaml.cs                         # Application principale (C#)
├── AppShell.xaml                       # Navigation Shell
├── AppShell.xaml.cs
├── MauiProgram.cs                      # Configuration et DI
├── Converters.cs                       # Convertisseurs XAML
├── GlobalUsings.cs                     # Usings globaux
│
├── EcoTrack.csproj                     # Fichier projet
├── README.md                           # Documentation
└── GETTING_STARTED.md                  # Guide de démarrage

```

## 📋 Description des Composants

### Models (Modèles de données)
Définissent la structure des données persistées en base de données SQLite.
- **User**: Informations utilisateur, niveau, XP, streak
- **Activity**: Activités écologiques enregistrées
- **Badge**: Badges disponibles et débloqués par utilisateurs
- **Challenge**: Défis hebdomadaires et progression
- **Recommendation**: Conseils personnalisés

### ViewModels (Logique de présentation)
Implémentent le pattern MVVM avec CommunityToolkit.Mvvm.
- **ObservableObject**: Notification des changements de propriétés
- **RelayCommand**: Commandes bindables depuis le XAML
- Logique métier entre les vues et les services

### Views (Interfaces utilisateur)
Pages XAML avec databinding vers les ViewModels.
- **Layouts**: VerticalStackLayout, Grid, CollectionView
- **Controls**: Entry, Button, Frame, Label
- **Binding**: Two-way binding avec les ViewModels

### Services (Logique métier)
Services injectés via Dependency Injection.
- **Singleton**: AuthService, CarbonCalculationService
- **Transient**: ActivityService, GamificationService
- Séparation claire des responsabilités

### Data (Accès données)
- **EcoTrackContext**: DbContext Entity Framework Core
- **SQLite**: Base de données locale embarquée
- **Relations**: Configuration des relations entre entités
- **Seeding**: Données initiales (badges, recommandations)

### Platforms (Code natif)
Code spécifique Android et iOS.
- **MainActivity/AppDelegate**: Points d'entrée natifs
- **Permissions**: Gestion des autorisations
- **APIs natives**: Accès fonctionnalités plateforme

## 🔄 Flux de Données

```
User Action (View)
    ↓
Command (ViewModel)
    ↓
Service (Business Logic)
    ↓
DbContext (Data Access)
    ↓
SQLite Database
    ↓
Observable Property (ViewModel)
    ↓
UI Update (View via Binding)
```

## 🎨 Conventions de Nommage

### Fichiers
- **Views**: `*Page.xaml` / `*Page.xaml.cs`
- **ViewModels**: `*ViewModel.cs`
- **Services**: `*Service.cs`
- **Models**: Nom de l'entité (ex: `User.cs`)

### Classes
- **ViewModels**: Suffixe `ViewModel`
- **Services**: Suffixe `Service`
- **Models**: Nom simple de l'entité

### Propriétés
- **Public**: PascalCase
- **Private**: _camelCase avec underscore
- **Observable**: [ObservableProperty] génère automatiquement

### Méthodes
- **Public**: PascalCase
- **Private**: camelCase
- **Async**: Suffixe `Async`
- **Commands**: Suffixe `Command` (généré auto)

## 📦 Packages NuGet Utilisés

| Package | Version | Usage |
|---------|---------|-------|
| Microsoft.Maui.Controls | 8.0.3 | Framework MAUI |
| Microsoft.EntityFrameworkCore.Sqlite | 8.0.0 | ORM + SQLite |
| CommunityToolkit.Mvvm | 8.2.2 | MVVM helpers |
| CommunityToolkit.Maui | 7.0.0 | UI controls |
| Newtonsoft.Json | 13.0.3 | Sérialisation JSON |
| Plugin.LocalNotification | 10.1.8 | Notifications |
| Microcharts.Maui | 1.0.0 | Graphiques |

## 🔧 Configuration de l'Injection de Dépendances

```csharp
// MauiProgram.cs
builder.Services.AddDbContext<EcoTrackContext>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddTransient<ActivityService>();
builder.Services.AddTransient<LoginViewModel>();
builder.Services.AddTransient<LoginPage>();
```

## 🗄️ Schéma de Base de Données

```
Users
├── Id (PK)
├── Email
├── PasswordHash
├── FullName
├── Level
├── ExperiencePoints
├── CurrentStreak
└── DailyGoal

Activities
├── Id (PK)
├── UserId (FK → Users)
├── Category (enum)
├── Type (enum)
├── Value
├── CarbonFootprint
└── CreatedAt

Badges
├── Id (PK)
├── Name
├── Description
├── IconName
└── XpReward

UserBadges
├── Id (PK)
├── UserId (FK → Users)
├── BadgeId (FK → Badges)
└── UnlockedAt

Challenges
├── Id (PK)
├── Title
├── Category
├── TargetValue
├── StartDate
└── EndDate

UserChallenges
├── Id (PK)
├── UserId (FK → Users)
├── ChallengeId (FK → Challenges)
├── CurrentProgress
└── IsCompleted
```

## 🚀 Points d'Extension Futurs

### Fonctionnalités à Ajouter
1. **Synchronisation Cloud**: API REST + backend
2. **Notifications Push**: Firebase Cloud Messaging
3. **Mode Hors Ligne**: Queue de synchronisation
4. **Export PDF**: Rapports détaillés
5. **Graphiques Avancés**: Charts interactifs
6. **Réseau Social**: Partage, classements
7. **Multilingue**: Localisation (français, anglais)
8. **Thèmes**: Mode sombre/clair

### Architecture à Implémenter
1. **Repository Pattern**: Abstraction de l'accès données
2. **Unit of Work**: Gestion transactionnelle
3. **CQRS**: Séparation lecture/écriture
4. **Mediator Pattern**: Découplage des services
5. **Event Sourcing**: Historique complet des actions
