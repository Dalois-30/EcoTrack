# EcoTrack - Application Mobile

Application mobile de suivi d'empreinte écologique développée avec .NET MAUI.

## 🌿 Description

EcoTrack est une application mobile qui permet aux utilisateurs de suivre leur empreinte carbone quotidienne en enregistrant leurs activités dans 4 catégories principales :
- 🚗 Transport
- 🍽️ Alimentation
- ⚡ Énergie
- ♻️ Déchets

## ✨ Fonctionnalités

### Authentification
- Inscription avec email et mot de passe
- Connexion sécurisée
- Récupération de mot de passe
- Session persistante

### Suivi des Activités
- Enregistrement d'activités dans 4 catégories
- Calcul automatique de l'empreinte carbone
- Historique complet des activités
- Modification et suppression possible

### Tableau de Bord
- Vue d'ensemble de l'empreinte quotidienne
- Statistiques hebdomadaires et mensuelles
- Graphiques interactifs
- Comparaison avec les objectifs
- Équivalences concrètes (arbres à planter, etc.)

### Gamification
- Système de badges (25 badges au total)
- Système de niveaux (10 niveaux)
- Points d'expérience (XP)
- Défis hebdomadaires
- Système de streak (jours consécutifs)

### Recommandations
- Conseils personnalisés basés sur les activités
- Calcul de l'impact potentiel
- Suivi des recommandations appliquées

## 🛠️ Technologies

- **.NET MAUI 8.0** - Framework multiplateforme
- **C# 12** - Langage de programmation
- **SQLite** - Base de données locale
- **Entity Framework Core** - ORM
- **CommunityToolkit.Mvvm** - Architecture MVVM
- **CommunityToolkit.Maui** - Composants UI additionnels

## 📱 Plateformes Supportées

- **Android** : Version 7.0 (API 24) et supérieur
- **iOS** : Version 12.0 et supérieur

## 🚀 Installation

### Prérequis
- .NET 8.0 SDK
- Visual Studio 2022 (v17.8+) ou Visual Studio Code avec extension C# Dev Kit
- Workload .NET MAUI installé

### Installation du Workload MAUI
```bash
dotnet workload install maui
```

### Cloner et Compiler
```bash
# Cloner le repository
git clone <repository-url>
cd EcoTrack

# Restaurer les packages
dotnet restore

# Compiler le projet
dotnet build

# Lancer sur Android
dotnet build -t:Run -f net8.0-android

# Lancer sur iOS (Mac uniquement)
dotnet build -t:Run -f net8.0-ios
```

## 📦 Packages NuGet

- Microsoft.Maui.Controls (8.0.3)
- Microsoft.EntityFrameworkCore.Sqlite (8.0.0)
- CommunityToolkit.Mvvm (8.2.2)
- CommunityToolkit.Maui (7.0.0)
- Newtonsoft.Json (13.0.3)
- Plugin.LocalNotification (10.1.8)
- Microcharts.Maui (1.0.0)

## 🏗️ Architecture

L'application suit l'architecture MVVM (Model-View-ViewModel) :

```
EcoTrack/
├── Models/              # Modèles de données
│   ├── User.cs
│   ├── Activity.cs
│   ├── Badge.cs
│   ├── Challenge.cs
│   └── Recommendation.cs
├── ViewModels/          # Logique de présentation
│   ├── LoginViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── AddActivityViewModel.cs
│   └── BadgesViewModel.cs
├── Views/               # Interfaces utilisateur (XAML)
│   ├── LoginPage.xaml
│   ├── DashboardPage.xaml
│   ├── AddActivityPage.xaml
│   └── BadgesPage.xaml
├── Services/            # Logique métier
│   ├── AuthService.cs
│   ├── ActivityService.cs
│   ├── CarbonCalculationService.cs
│   ├── GamificationService.cs
│   └── RecommendationService.cs
├── Data/                # Accès aux données
│   └── EcoTrackContext.cs
└── Resources/           # Ressources (images, styles)
```

## 🎨 Design

### Couleurs Principales
- **Vert forêt** (#2E7D32) - Couleur principale
- **Vert clair** (#4CAF50) - Accentuation positive
- **Orange** (#FF9800) - Avertissement
- **Rouge** (#F44336) - Alerte

### Police
- **Roboto** - Police principale pour tout le contenu

## 📊 Calcul de l'Empreinte Carbone

### Facteurs d'Émission

#### Transport (kg CO2/km)
- Voiture essence : 0.25
- Voiture diesel : 0.23
- Voiture électrique : 0.05
- Bus : 0.10
- Vélo/Marche : 0.00

#### Alimentation (kg CO2/repas)
- Viande rouge : 7.0
- Volaille : 2.0
- Poisson : 3.0
- Végétarien : 0.5
- Vegan : 0.3

#### Énergie (kg CO2/kWh)
- Réseau Cameroun : 0.4
- Groupe électrogène : 0.8
- Solaire : 0.05

## 🔒 Sécurité

- Mots de passe hashés avec SHA256
- Session sécurisée avec SecureStorage
- Base de données locale chiffrée (SQLite)
- Validation des entrées utilisateur
- Protection contre les injections SQL

## 📱 Captures d'Écran

(À ajouter après le déploiement)

## 🤝 Contribution

Les contributions sont les bienvenues ! Pour contribuer :

1. Fork le projet
2. Créez une branche (`git checkout -b feature/AmazingFeature`)
3. Committez vos changements (`git commit -m 'Add AmazingFeature'`)
4. Push vers la branche (`git push origin feature/AmazingFeature`)
5. Ouvrez une Pull Request

## 📄 Licence

Ce projet est sous licence MIT. Voir le fichier `LICENSE` pour plus de détails.

## 👥 Auteurs

- **Équipe EcoTrack** - Développement initial

## 🙏 Remerciements

- Données d'émission basées sur les standards GIEC et ADEME
- Icônes Material Design
- Communauté .NET MAUI

## 📞 Support

Pour toute question ou problème :
- Email : support@ecotrack.com
- Issues : [GitHub Issues](repository-url/issues)

## 🗺️ Roadmap

### Version 1.0 (Actuelle)
- ✅ Authentification complète
- ✅ Suivi des activités
- ✅ Calcul d'empreinte carbone
- ✅ Système de gamification
- ✅ Recommandations personnalisées

### Version 2.0 (À venir)
- ⏳ Fonctionnalités sociales
- ⏳ Intégration objets connectés
- ⏳ Marketplace écoresponsable
- ⏳ Support multi-langues

### Version 3.0 (Future)
- 🔮 Intelligence artificielle avancée
- 🔮 Analyse comparative
- 🔮 Export de rapports PDF
- 🔮 Compensation carbone
